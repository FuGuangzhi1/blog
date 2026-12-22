import { getAuthToken } from 'src/shared/utils/auth';
import { Component, OnInit, inject } from '@angular/core';
import { finalize, firstValueFrom } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzUploadChangeParam, NzUploadComponent } from 'ng-zorro-antd/upload';
import { ResponseResult } from 'src/shared/utils/entities';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { ContentAdminService } from 'src/shared/services/content-admin.service';
import { GlobalConfigService } from 'src/shared/services/global-config.service';
import { resolveFileUrl } from 'src/shared/utils/url';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzInputGroupComponent, NzInputGroupWhitSuffixOrPrefixDirective, NzInputDirective, NzAutosizeDirective } from 'ng-zorro-antd/input';
import { FormsModule } from '@angular/forms';
import { NzIconDirective } from 'ng-zorro-antd/icon';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzWaveDirective } from 'ng-zorro-antd/core/wave';
import { NzTableComponent, NzTheadComponent, NzTrDirective, NzTableCellDirective, NzThMeasureDirective, NzTbodyComponent } from 'ng-zorro-antd/table';
import { NgClass, NgFor, NgIf, DatePipe } from '@angular/common';
import { NzPopconfirmDirective } from 'ng-zorro-antd/popconfirm';
import { NzModalComponent, NzModalContentDirective } from 'ng-zorro-antd/modal';
import { NzRowDirective, NzColDirective } from 'ng-zorro-antd/grid';
import { NzFormItemComponent, NzFormLabelComponent, NzFormControlComponent } from 'ng-zorro-antd/form';
import { NzSelectComponent, NzOptionComponent } from 'ng-zorro-antd/select';
import { TranslatePipe } from '../../../shared/i18n/translate.pipe';

// 新增人：fgz
// 新增时间：2026-12-04 00:05
// 新增内容：文章管理页。数据库已有 Article 表，后端补充 ArticleService 后，这里实现列表、搜索、
//           新增、编辑、删除，供后台管理博客文章。
// 修改人：fgz
// 修改时间：2026-12-21 18:20
// 修改内容：新增发布状态筛选、置顶/摘要/SEO 描述/标签/AI 写作辅助与 Markdown 导入导出。
interface ArticleRow {
  id: string;
  title?: string;
  coverImg?: string;
  heat: number;
  articleTypeID: string;
  articleTypeName?: string;
  createTime?: string;
  status?: number;
  isPinned?: boolean;
  publishTime?: string;
  tags?: Array<{ id: string; name?: string; color?: string }>;
}

interface ArticleType {
  id: string;
  name: string;
}

// 新增人：fgz
// 新增时间：2026-12-05 17:51
// 新增内容：文章详情接口的返回结构，替代 openEdit 里的 any。
interface ArticleDetail {
  title?: string;
  coverImg?: string;
  content?: string;
  status?: number;
  isPinned?: boolean;
  publishTime?: string;
  summary?: string;
  seoDescription?: string;
  tags?: Array<{ id: string; name?: string }>;
}

interface TagOption {
  id: string;
  name?: string;
}

@Component({
    selector: 'app-article',
    templateUrl: './article.component.html',
    styleUrls: ['./article.component.scss'],
    imports: [
        ɵNzTransitionPatchDirective,
        NzSpaceCompactItemDirective,
        NzInputGroupComponent,
        NzInputGroupWhitSuffixOrPrefixDirective,
        NzInputDirective,
        FormsModule,
        NzIconDirective,
        NzButtonComponent,
        NzWaveDirective,
        NzTableComponent,
        NzTheadComponent,
        NzTrDirective,
        NzTableCellDirective,
        NzThMeasureDirective,
        NzTbodyComponent,
        NgFor,
        NzPopconfirmDirective,
        NzModalComponent,
        NzModalContentDirective,
        NzRowDirective,
        NzFormItemComponent,
        NzColDirective,
        NzFormLabelComponent,
        NzFormControlComponent,
        NzSelectComponent,
        NzOptionComponent,
        NgIf,
        NzUploadComponent,
        NzAutosizeDirective,
        NgClass,
        DatePipe,
        TranslatePipe,
    ],
})
export class ArticleComponent implements OnInit {
  private readonly contentAdmin = inject(ContentAdminService);
  private readonly message = inject(NzMessageService);
  private readonly i18n = inject(I18nService);
  protected readonly globalConfig = inject(GlobalConfigService);
  // 新增人：fgz
  // 新增时间：2026-12-08 10:30
  // 新增内容：列表请求序号，只采用最新一次请求的响应，避免快速翻页时旧响应覆盖新数据。
  private loadSeq = 0;

  public loading = false;
  public saving = false;
  public coverUploading = false;
  public keyword = '';
  public statusFilter = -1;
  public articles: ArticleRow[] = [];
  public types: ArticleType[] = [];
  public tagOptions: string[] = [];
  public aiLoading: '' | 'summary' | 'seo' | 'tags' = '';
  public importing = false;
  public modalVisible = false;
  public editingId = '';
  // 修改人：fgz
  // 修改时间：2026-12-04 17:45
  // 修改内容：文章列表改为真正的服务端分页。原来固定请求 page=1&size=50 再交给表格前端分页，
  //           超过 50 篇的文章不可见，搜索也只覆盖前 50 条。
  public page = 1;
  public total = 0;
  // 修改人：fgz
  // 修改时间：2026-12-04 17:45
  // 修改内容：改为 getter，nz-upload 上传时读取最新的内存令牌，避免组件创建后 token 刷新导致上传 401。
  public get coverHeaders(): { AccessToken: string } {
    return { AccessToken: getAuthToken() };
  }
  public readonly coverAccept = 'image/png,image/jpeg,image/jpg,image/gif,image/webp';
  public form = {
    title: '',
    coverImg: '',
    content: '',
    articleTypeID: '00000000-0000-0000-0000-000000000000',
    status: 1,
    publishTime: '',
    isPinned: false,
    summary: '',
    seoDescription: '',
    tagNames: [] as string[],
  };

  public ngOnInit(): void {
    this.loadTypes();
    this.loadTags();
    this.load(1);
  }

  public load(page = this.page): void {
    // 修改人：fgz
    // 修改时间：2026-12-08 10:30
    // 修改内容：为每次列表请求分配递增序号，响应回来时只应用最新序号的数据。
    const seq = ++this.loadSeq;
    this.page = page;
    this.loading = true;
    this.contentAdmin
      .getArticleList<ArticleRow>({
        page: this.page,
        size: this.globalConfig.config().pageSize || 10,
        keyword: this.keyword,
        status: this.statusFilter >= 0 ? this.statusFilter : undefined,
      })
      .pipe(
        finalize(() => {
          // 旧请求结束时不能关闭新请求的 loading
          if (seq === this.loadSeq) {
            this.loading = false;
          }
        })
      )
      .subscribe({
        next: ({ data }) => {
          // 旧响应直接丢弃
          if (seq !== this.loadSeq) {
            return;
          }
          this.articles = data?.items ?? [];
          this.total = data?.total ?? 0;
        },
        error: () => {
          if (seq !== this.loadSeq) {
            return;
          }
          this.articles = [];
          this.total = 0;
        },
      });
  }

  public loadTypes(): void {
    this.contentAdmin
      .getArticleTypes<ArticleType>()
      .subscribe({
        next: ({ data }) => (this.types = Array.isArray(data) ? data : []),
        error: () => (this.types = []),
      });
  }

  // 新增人：fgz
  // 新增时间：2026-12-21 18:20
  // 新增内容：加载全部标签名称，供编辑器标签选择与 AI 建议复用。
  public loadTags(): void {
    this.contentAdmin
      .getTagList<TagOption>(true)
      .subscribe({
        next: ({ data }) => {
          const list = Array.isArray(data) ? data : [];
          this.tagOptions = list
            .map((tag) => tag.name ?? '')
            .filter((name) => name.length > 0);
        },
        error: () => (this.tagOptions = []),
      });
  }

  public statusLabel(status?: number): string {
    if (status === 0) {
      return this.i18n.t('article.statusDraft');
    }
    if (status === 2) {
      return this.i18n.t('article.statusScheduled');
    }
    return this.i18n.t('article.statusPublished');
  }

  public statusClass(status?: number): string {
    if (status === 0) {
      return 'status-draft';
    }
    if (status === 2) {
      return 'status-scheduled';
    }
    return 'status-published';
  }

  public get coverPreview(): string {
    return resolveFileUrl(this.form.coverImg);
  }

  public handleCoverUpload(info: NzUploadChangeParam): void {
    if (info.file.status === 'uploading') {
      this.coverUploading = true;
      return;
    }

    this.coverUploading = false;
    if (info.file.status === 'done') {
      const response = info.file.response as ResponseResult<{ url: string }>;
      const url = response?.data?.url;
      if (url) {
        // 修改人：fgz
        // 修改时间：2026-12-04 17:45
        // 修改内容：数据库只存相对地址，展示时再由 resolveFileUrl 补全；原来存绝对地址，
        //           切换域名/端口后封面会指向旧主机。
        this.form.coverImg = url;
      }
      this.message.success(this.i18n.t('article.coverUploadSuccess'));
    } else if (info.file.status === 'error') {
      this.message.error(this.i18n.t('article.coverUploadFailed'));
    }
  }

  public clearCover(): void {
    this.form.coverImg = '';
  }

  public openCreate(): void {
    this.editingId = '';
    this.form = {
      title: '',
      coverImg: '',
      content: '',
      articleTypeID: this.types[0]?.id ?? '00000000-0000-0000-0000-000000000000',
      status: 1,
      publishTime: '',
      isPinned: false,
      summary: '',
      seoDescription: '',
      tagNames: [],
    };
    this.modalVisible = true;
  }

  public openEdit(row: ArticleRow): void {
    this.editingId = row.id;
    this.contentAdmin
      // 修改人：fgz
      // 修改时间：2026-12-04 17:45
      // 修改内容：后台编辑只是加载详情，传 increaseHeat=false，避免每打开一次编辑框热度 +1。
      .getArticleDetail<ArticleDetail>(row.id, false)
      .subscribe({
        next: ({ data }) => {
          this.form = {
            title: data?.title ?? '',
            coverImg: data?.coverImg ?? '',
            content: data?.content ?? '',
            articleTypeID: row.articleTypeID,
            status: data?.status ?? row.status ?? 1,
            publishTime: this.toLocalInput(data?.publishTime),
            isPinned: Boolean(data?.isPinned ?? row.isPinned),
            summary: data?.summary ?? '',
            seoDescription: data?.seoDescription ?? '',
            tagNames: (data?.tags ?? row.tags ?? [])
              .map((tag) => tag.name ?? '')
              .filter((name) => name.length > 0),
          };
          this.modalVisible = true;
        },
      });
  }

  public save(): void {
    if (!this.form.title.trim()) {
      this.message.warning(this.i18n.t('article.titleRequired'));
      return;
    }
    if (this.form.status === 2 && !this.form.publishTime) {
      this.message.warning(this.i18n.t('article.publishTimeRequired'));
      return;
    }

    this.saving = true;
    const body = {
      title: this.form.title,
      coverImg: this.form.coverImg,
      content: this.form.content,
      articleTypeID: this.form.articleTypeID,
      status: this.form.status,
      publishTime: this.form.publishTime ? new Date(this.form.publishTime).toISOString() : undefined,
      isPinned: this.form.isPinned,
      summary: this.form.summary.trim(),
      seoDescription: this.form.seoDescription.trim(),
      tagNames: this.form.tagNames.map((name) => name.trim()).filter((name) => name.length > 0),
    };
    const request$ = this.editingId
      ? this.contentAdmin.editArticle({ id: this.editingId, ...body })
      : this.contentAdmin.addArticle(body);

    request$.pipe(finalize(() => (this.saving = false))).subscribe({
      next: () => {
        this.message.success(this.i18n.t('common.saveSuccess'));
        this.modalVisible = false;
        this.load();
        this.loadTags();
      },
    });
  }

  public generateAi(type: 'summary' | 'seo' | 'tags'): void {
    if (!this.form.title.trim() && !this.form.content.trim()) {
      this.message.warning(this.i18n.t('article.aiNeedContent'));
      return;
    }
    this.aiLoading = type;
    this.contentAdmin
      .generateAiContent({ type, title: this.form.title, content: this.form.content })
      .pipe(finalize(() => (this.aiLoading = '')))
      .subscribe({
        next: ({ data }) => {
          if (!data?.result) {
            return;
          }
          if (type === 'summary') {
            this.form.summary = data.result;
          } else if (type === 'seo') {
            this.form.seoDescription = data.result;
          } else {
            const incoming = (data.tags?.length ? data.tags : data.result.split(/[,，]/))
              .map((name) => name.trim())
              .filter((name) => name.length > 0);
            const merged = [...this.form.tagNames];
            incoming.forEach((name) => {
              if (!merged.some((item) => item.toLowerCase() === name.toLowerCase())) {
                merged.push(name);
              }
            });
            this.form.tagNames = merged.slice(0, 10);
          }
          this.message.success(this.i18n.t('article.aiSuccess'));
        },
        error: () => this.message.error(this.i18n.t('article.aiError')),
      });
  }

  public handleImportFile(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    input.value = '';
    if (!file) {
      return;
    }
    if (file.size > 500_000) {
      this.message.warning(this.i18n.t('article.importTooLarge'));
      return;
    }
    this.importing = true;
    void this.importMarkdownFile(file);
  }

  private async importMarkdownFile(file: File): Promise<void> {
    try {
      const text = await file.text();
      const { data } = await firstValueFrom(
        this.contentAdmin.importArticleMarkdown({
          fileName: file.name,
          markdown: text,
          articleTypeID: this.types[0]?.id,
          status: 0,
        })
      );
      if (data?.id) {
        this.message.success(this.i18n.t('article.importSuccess'));
        this.load(1);
        this.loadTags();
      }
    } catch {
      this.message.error(this.i18n.t('article.importError'));
    } finally {
      this.importing = false;
    }
  }

  public exportMarkdown(): void {
    if (!this.editingId) {
      return;
    }
    this.contentAdmin.exportArticleMarkdown(this.editingId).subscribe({
      next: ({ data }) => {
        if (!data?.markdown) {
          return;
        }
        const blob = new Blob([data.markdown], { type: 'text/markdown;charset=utf-8' });
        const url = URL.createObjectURL(blob);
        const anchor = document.createElement('a');
        anchor.href = url;
        anchor.download = data.fileName || 'article.md';
        anchor.click();
        URL.revokeObjectURL(url);
        this.message.success(this.i18n.t('article.exportSuccess'));
      },
      error: () => this.message.error(this.i18n.t('article.exportError')),
    });
  }

  public remove(id: string): void {
    this.contentAdmin
      .removeArticle(id)
      .subscribe({
        next: () => {
          this.message.success(this.i18n.t('common.deleteSuccess'));
          this.load();
        },
      });
  }

  private toLocalInput(value?: string): string {
    if (!value) {
      return '';
    }
    const date = new Date(value);
    if (Number.isNaN(date.getTime())) {
      return '';
    }
    const pad = (num: number): string => String(num).padStart(2, '0');
    return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`;
  }
}
