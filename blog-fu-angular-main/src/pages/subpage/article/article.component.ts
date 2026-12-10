import { getAuthToken } from 'src/shared/utils/auth';
import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzUploadChangeParam, NzUploadComponent } from 'ng-zorro-antd/upload';
import { ResponseResult } from 'src/shared/utils/entities';
import { isError } from 'src/shared/utils/httpContextToken';
import { I18nService } from 'src/shared/i18n/i18n.service';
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
import { NgFor, NgIf, DatePipe } from '@angular/common';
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
interface ArticleRow {
  id: string;
  title?: string;
  coverImg?: string;
  heat: number;
  articleTypeID: string;
  articleTypeName?: string;
  createTime?: string;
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
        DatePipe,
        TranslatePipe,
    ],
})
export class ArticleComponent implements OnInit {
  private readonly http = inject(HttpClient);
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
  public articles: ArticleRow[] = [];
  public types: ArticleType[] = [];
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
  };

  public ngOnInit(): void {
    this.loadTypes();
    this.load(1);
  }

  public load(page = this.page): void {
    // 修改人：fgz
    // 修改时间：2026-12-08 10:30
    // 修改内容：为每次列表请求分配递增序号，响应回来时只应用最新序号的数据。
    const seq = ++this.loadSeq;
    this.page = page;
    this.loading = true;
    this.http
      .get<ResponseResult<{ total: number; items: ArticleRow[] }>>(
        'article/getArticleList',
        {
          params: {
            page: this.page,
            size: this.globalConfig.config().pageSize || 10,
            keyword: this.keyword,
          },
          ...isError,
        }
      )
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
    this.http
      .get<ResponseResult<ArticleType[]>>('article/getArticleTypes', { ...isError })
      .subscribe({
        next: ({ data }) => (this.types = data ?? []),
        error: () => (this.types = []),
      });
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
    };
    this.modalVisible = true;
  }

  public openEdit(row: ArticleRow): void {
    this.editingId = row.id;
    this.http
      // 修改人：fgz
      // 修改时间：2026-12-04 17:45
      // 修改内容：后台编辑只是加载详情，传 increaseHeat=false，避免每打开一次编辑框热度 +1。
      .get<ResponseResult<ArticleDetail>>(`article/getArticleDetail?id=${row.id}&increaseHeat=false`, { ...isError })
      .subscribe({
        next: ({ data }) => {
          this.form = {
            title: data?.title ?? '',
            coverImg: data?.coverImg ?? '',
            content: data?.content ?? '',
            articleTypeID: row.articleTypeID,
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

    this.saving = true;
    const body = {
      title: this.form.title,
      coverImg: this.form.coverImg,
      content: this.form.content,
      articleTypeID: this.form.articleTypeID,
    };
    const request$ = this.editingId
      ? this.http.put<ResponseResult<boolean>>(
          'article/editArticle',
          { id: this.editingId, ...body },
          { ...isError }
        )
      : this.http.post<ResponseResult<boolean>>('article/addArticle', body, {
          ...isError,
        });

    request$.pipe(finalize(() => (this.saving = false))).subscribe({
      next: () => {
        this.message.success(this.i18n.t('common.saveSuccess'));
        this.modalVisible = false;
        this.load();
      },
    });
  }

  public remove(id: string): void {
    this.http
      .delete<ResponseResult<boolean>>(`article/removeArticle?id=${id}`, {
        ...isError,
      })
      .subscribe({
        next: () => {
          this.message.success(this.i18n.t('common.deleteSuccess'));
          this.load();
        },
      });
  }
}
