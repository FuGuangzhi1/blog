import { Injectable, computed, inject, signal } from '@angular/core';
import { NzConfigService } from 'ng-zorro-antd/core/config';
import { I18nService, Lang } from '../i18n/i18n.service';

// 新增人：fgz
// 新增时间：2026-12-04 14:10
// 新增内容：全局配置服务。统一管理主题模式、主题色、紧凑模式、布局偏好、语言、分页与请求超时，
//           配置持久化到 localStorage，并负责把配置应用到 document 与 Ng-Zorro。
export type ThemeMode = 'light' | 'dark' | 'system';

export interface GlobalConfig {
  /** 主题模式 */
  themeMode: ThemeMode;
  /** 主题色（十六进制） */
  primaryColor: string;
  /** 紧凑模式 */
  compact: boolean;
  /** 固定顶栏 */
  fixedHeader: boolean;
  /** 侧栏默认折叠 */
  sidebarCollapsed: boolean;
  /** 显示面包屑 */
  showBreadcrumb: boolean;
  /** 显示页签栏 */
  showTabs: boolean;
  /** 界面语言 */
  lang: Lang;
  /** 表格默认每页条数 */
  pageSize: number;
  /** 请求超时时间（秒） */
  requestTimeout: number;
}

export const DEFAULT_GLOBAL_CONFIG: GlobalConfig = {
  themeMode: 'light',
  primaryColor: '#1e88e5',
  compact: false,
  fixedHeader: true,
  sidebarCollapsed: false,
  showBreadcrumb: true,
  showTabs: true,
  lang: 'zh',
  pageSize: 10,
  requestTimeout: 60,
};

export const PRIMARY_COLOR_PRESETS = [
  '#1e88e5',
  '#1677ff',
  '#00a870',
  '#ed7b2f',
  '#d54941',
  '#7b61ff',
];

const STORAGE_KEY = 'globalConfig';
const DARK_THEME_LINK_ID = 'nz-dark-theme';

@Injectable({ providedIn: 'root' })
export class GlobalConfigService {
  private readonly nzConfigService = inject(NzConfigService);
  private readonly i18n = inject(I18nService);

  public readonly config = signal<GlobalConfig>(this.load());
  public readonly isDark = computed(() => this.resolveDark(this.config()));
  public readonly settingsVisible = signal(false);

  private readonly darkMedia = window.matchMedia('(prefers-color-scheme: dark)');

  public constructor() {
    this.darkMedia.addEventListener('change', () => this.applyTheme(this.config()));
    this.apply(this.config());
  }

  /**
   * 应用当前配置（供 APP_INITIALIZER 调用）
   */
  public init(): void {
    this.apply(this.config());
  }

  /**
   * 更新部分配置并持久化
   */
  public update(patch: Partial<GlobalConfig>): void {
    const next = this.sanitize({ ...this.config(), ...patch });
    this.config.set(next);
    window.localStorage.setItem(STORAGE_KEY, JSON.stringify(next));
    this.apply(next);
  }

  /**
   * 恢复默认配置
   */
  public reset(): void {
    this.update({ ...DEFAULT_GLOBAL_CONFIG });
  }

  /**
   * 切换语言（同时同步 i18n 与配置）
   */
  public setLang(lang: Lang): void {
    this.update({ lang });
  }

  /**
   * 导出配置 JSON
   */
  public exportJson(): string {
    return JSON.stringify(this.config(), null, 2);
  }

  /**
   * 导入配置 JSON
   */
  public importJson(json: string): boolean {
    try {
      const parsed = JSON.parse(json) as Partial<GlobalConfig>;
      this.update(parsed);
      return true;
    } catch {
      return false;
    }
  }

  public openSettings(): void {
    this.settingsVisible.set(true);
  }

  public closeSettings(): void {
    this.settingsVisible.set(false);
  }

  /**
   * 应用配置到 document 与 Ng-Zorro
   */
  private apply(config: GlobalConfig): void {
    this.nzConfigService.set('theme', { primaryColor: config.primaryColor });
    this.i18n.setLang(config.lang);

    document.documentElement.classList.toggle('compact', config.compact);
    document.documentElement.classList.toggle('fixed-header', config.fixedHeader);
    document.documentElement.dataset['primaryColor'] = config.primaryColor;

    this.applyTheme(config);
  }

  /**
   * 只应用主题（系统主题变化时调用）
   */
  private applyTheme(config: GlobalConfig): void {
    const dark = this.resolveDark(config);
    document.documentElement.dataset['theme'] = dark ? 'dark' : 'light';
    document.documentElement.style.colorScheme = dark ? 'dark' : 'light';
    this.toggleDarkThemeLink(dark);
  }

  /**
   * 解析实际是否暗色（system 跟随系统）
   */
  private resolveDark(config: GlobalConfig): boolean {
    if (config.themeMode === 'system') {
      return this.darkMedia.matches;
    }
    return config.themeMode === 'dark';
  }

  /**
   * 动态开关 Ng-Zorro 暗色样式
   */
  private toggleDarkThemeLink(enabled: boolean): void {
    let link = document.getElementById(DARK_THEME_LINK_ID) as HTMLLinkElement | null;

    // 修改人：fgz
    // 修改时间：2026-12-04 15:05
    // 修改原因：link.disabled 在样式表已加载后并不可靠，会导致亮色模式下暗色样式已生效；
    //           改为亮色时不创建/用 media=not all 停用，暗色时才加载。
    if (!enabled) {
      if (link) {
        link.media = 'not all';
      }
      return;
    }

    if (!link) {
      link = document.createElement('link');
      link.id = DARK_THEME_LINK_ID;
      link.rel = 'stylesheet';
      link.href = 'assets/theme/ng-zorro-antd.dark.min.css';
      document.head.appendChild(link);
    }
    link.disabled = false;
    link.media = 'all';
  }

  /**
   * 读取本地配置，并与 i18n 已保存的语言保持一致
   */
  private load(): GlobalConfig {
    const savedLang = window.localStorage.getItem('lang');
    const storedLang: Lang = savedLang === 'en' || savedLang === 'de' || savedLang === 'ja' ? savedLang : 'zh';
    try {
      const raw = window.localStorage.getItem(STORAGE_KEY);
      if (!raw) {
        return { ...DEFAULT_GLOBAL_CONFIG, lang: storedLang };
      }
      return this.sanitize({ ...DEFAULT_GLOBAL_CONFIG, lang: storedLang, ...JSON.parse(raw) });
    } catch {
      return { ...DEFAULT_GLOBAL_CONFIG, lang: storedLang };
    }
  }

  /**
   * 配置校验，避免导入非法值导致页面异常
   */
  private sanitize(config: GlobalConfig): GlobalConfig {
    const themeModes: ThemeMode[] = ['light', 'dark', 'system'];
    const pageSizes = [10, 20, 30, 50];
    return {
      ...config,
      themeMode: themeModes.includes(config.themeMode) ? config.themeMode : DEFAULT_GLOBAL_CONFIG.themeMode,
      primaryColor: /^#[0-9a-fA-F]{6}$/.test(config.primaryColor)
        ? config.primaryColor
        : DEFAULT_GLOBAL_CONFIG.primaryColor,
      compact: !!config.compact,
      fixedHeader: !!config.fixedHeader,
      sidebarCollapsed: !!config.sidebarCollapsed,
      showBreadcrumb: !!config.showBreadcrumb,
      showTabs: !!config.showTabs,
      // 修改人：fgz
      // 修改时间：2026-12-08 10:30
      // 修改内容：语言校验改为完整白名单 zh/en/de/ja，仅非法值回退中文；
      //           原来只放行 en，导致已保存配置时 de/ja 被重置为中文。
      lang: (['zh', 'en', 'de', 'ja'] as Lang[]).includes(config.lang)
        ? config.lang
        : DEFAULT_GLOBAL_CONFIG.lang,
      pageSize: pageSizes.includes(Number(config.pageSize))
        ? Number(config.pageSize)
        : DEFAULT_GLOBAL_CONFIG.pageSize,
      requestTimeout: Math.min(300, Math.max(5, Number(config.requestTimeout) || DEFAULT_GLOBAL_CONFIG.requestTimeout)),
    };
  }
}
