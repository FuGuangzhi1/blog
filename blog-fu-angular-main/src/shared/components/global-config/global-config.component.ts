import { Component, inject } from '@angular/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import {
  GlobalConfigService,
  PRIMARY_COLOR_PRESETS,
  ThemeMode,
} from 'src/shared/services/global-config.service';
import { I18nService } from 'src/shared/i18n/i18n.service';

// 新增人：fgz
// 新增时间：2026-12-04 14:20
// 新增内容：全局配置抽屉。主题模式、主题色、紧凑模式、布局偏好、语言、分页、超时与配置导入导出。
@Component({
  standalone: false,
  selector: 'app-global-config',
  templateUrl: './global-config.component.html',
  styleUrls: ['./global-config.component.scss'],
})
export class GlobalConfigComponent {
  public readonly globalConfig = inject(GlobalConfigService);
  public readonly i18n = inject(I18nService);
  private readonly message = inject(NzMessageService);

  public readonly presets = PRIMARY_COLOR_PRESETS;
  public readonly pageSizes = [10, 20, 30, 50];
  public readonly themeModes: Array<{ value: ThemeMode; icon: string; label: string }> = [
    { value: 'light', icon: 'sun', label: 'settings.themeLight' },
    { value: 'dark', icon: 'moon', label: 'settings.themeDark' },
    { value: 'system', icon: 'desktop', label: 'settings.themeSystem' },
  ];

  public get config() {
    return this.globalConfig.config();
  }

  public setThemeMode(mode: ThemeMode): void {
    this.globalConfig.update({ themeMode: mode });
  }

  public setPrimaryColor(color: string): void {
    this.globalConfig.update({ primaryColor: color });
  }

  public onColorInput(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    if (/^#[0-9a-fA-F]{6}$/.test(value)) {
      this.setPrimaryColor(value);
    }
  }

  public update(patch: Parameters<GlobalConfigService['update']>[0]): void {
    this.globalConfig.update(patch);
  }

  public close(): void {
    this.globalConfig.closeSettings();
  }

  public exportConfig(): void {
    const blob = new Blob([this.globalConfig.exportJson()], {
      type: 'application/json;charset=utf-8',
    });
    const url = URL.createObjectURL(blob);
    const anchor = document.createElement('a');
    anchor.href = url;
    anchor.download = 'global-config.json';
    anchor.click();
    URL.revokeObjectURL(url);
    this.message.success(this.i18n.t('settings.exportSuccess'));
  }

  public triggerImport(input: HTMLInputElement): void {
    input.click();
  }

  public async onImport(event: Event): Promise<void> {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    input.value = '';
    if (!file) {
      return;
    }

    const text = await file.text();
    const success = this.globalConfig.importJson(text);
    if (success) {
      this.message.success(this.i18n.t('settings.importSuccess'));
    } else {
      this.message.error(this.i18n.t('settings.importFailed'));
    }
  }

  public resetConfig(): void {
    this.globalConfig.reset();
    this.message.success(this.i18n.t('settings.resetSuccess'));
  }
}
