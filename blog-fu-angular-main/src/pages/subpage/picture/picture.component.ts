import { getAuthToken } from 'src/shared/utils/auth';
import { HttpClient } from '@angular/common/http';
import { Component, HostListener, OnInit, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzUploadChangeParam, NzUploadComponent } from 'ng-zorro-antd/upload';
import { ResponseResult } from 'src/shared/utils/entities';
import { isError } from 'src/shared/utils/httpContextToken';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { GlobalConfigService } from 'src/shared/services/global-config.service';
import { resolveFileUrl, saveBlob } from 'src/shared/utils/url';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzIconDirective } from 'ng-zorro-antd/icon';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzInputGroupComponent, NzInputGroupWhitSuffixOrPrefixDirective, NzInputDirective } from 'ng-zorro-antd/input';
import { FormsModule } from '@angular/forms';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzWaveDirective } from 'ng-zorro-antd/core/wave';
import { NzSpinComponent } from 'ng-zorro-antd/spin';
import { NgIf, NgFor, DatePipe } from '@angular/common';
import { NzPopconfirmDirective } from 'ng-zorro-antd/popconfirm';
import { NzPaginationComponent } from 'ng-zorro-antd/pagination';
import { TranslatePipe } from '../../../shared/i18n/translate.pipe';

// 修改人：fgz
// 修改时间：2026-12-04 16:45
// 修改内容：图库体验升级：支持拖拽上传、单图下载、键盘可操作的预览灯箱
//           （缩放/旋转/上一张/下一张/缩略图导航）。
interface PictureRow {
  id: string;
  fileName?: string;
  url: string;
  createTime?: string;
}

@Component({
    selector: 'app-picture',
    templateUrl: './picture.component.html',
    styleUrls: ['./picture.component.scss'],
    imports: [
        ɵNzTransitionPatchDirective,
        NzIconDirective,
        NzSpaceCompactItemDirective,
        NzInputGroupComponent,
        NzInputGroupWhitSuffixOrPrefixDirective,
        NzInputDirective,
        FormsModule,
        NzButtonComponent,
        NzWaveDirective,
        NzUploadComponent,
        NzSpinComponent,
        NgIf,
        NgFor,
        NzPopconfirmDirective,
        NzPaginationComponent,
        DatePipe,
        TranslatePipe,
    ],
})
export class PictureComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly message = inject(NzMessageService);
  private readonly i18n = inject(I18nService);
  private readonly globalConfig = inject(GlobalConfigService);

  // 修改人：fgz
  // 修改时间：2026-12-08 10:30
  // 修改内容：改为 getter，上传时读取最新的内存令牌；原来在构造时快照，
  //           401 自动续期后仍用旧 token，上传会再次 401。
  public get headers(): { AccessToken: string } {
    return { AccessToken: getAuthToken() };
  }
  public readonly accept = 'image/png,image/jpeg,image/gif,image/webp,image/bmp';
  public loading = false;
  public uploading = false;
  public downloadingId = '';
  public pictures: PictureRow[] = [];
  public total = 0;
  public page = 1;
  public size = 12;
  public keyword = '';
  public previewIndex = -1;
  public zoom = 1;
  public rotation = 0;

  public get previewItem(): PictureRow | null {
    return this.previewIndex >= 0 ? this.pictures[this.previewIndex] ?? null : null;
  }

  public get previewSrc(): string {
    return this.previewItem ? this.fullUrl(this.previewItem) : '';
  }

  public get zoomPercent(): number {
    return Math.round(this.zoom * 100);
  }

  public ngOnInit(): void {
    this.size = this.globalConfig.config().pageSize;
    this.load();
  }

  public load(): void {
    this.loading = true;
    this.http
      .get<ResponseResult<{ total: number; items: PictureRow[] }>>('picture/getPictureList', {
        params: { page: this.page, size: this.size, keyword: this.keyword },
        ...isError,
      })
      .pipe(finalize(() => (this.loading = false)))
      .subscribe({
        next: ({ data }) => {
          this.pictures = data?.items ?? [];
          this.total = data?.total ?? 0;
          if (this.previewIndex >= this.pictures.length) {
            this.previewIndex = this.pictures.length - 1;
          }
        },
        error: () => {
          this.pictures = [];
          this.total = 0;
          this.previewIndex = -1;
        },
      });
  }

  public search(): void {
    this.page = 1;
    this.load();
  }

  public onPageChange(page: number): void {
    this.page = page;
    this.closePreview();
    this.load();
  }

  public handleUpload(info: NzUploadChangeParam): void {
    if (info.file.status === 'uploading') {
      this.uploading = true;
      return;
    }

    this.uploading = false;
    if (info.file.status === 'done') {
      this.message.success(this.i18n.t('picture.uploadSuccess'));
      this.page = 1;
      this.load();
    } else if (info.file.status === 'error') {
      this.message.error(this.i18n.t('picture.uploadFailed'));
    }
  }

  public openPreview(item: PictureRow): void {
    const index = this.pictures.findIndex((picture) => picture.id === item.id);
    if (index < 0) {
      return;
    }
    this.previewIndex = index;
    this.zoom = 1;
    this.rotation = 0;
  }

  public selectPreview(index: number): void {
    this.previewIndex = index;
    this.zoom = 1;
    this.rotation = 0;
  }

  public closePreview(): void {
    this.previewIndex = -1;
    this.zoom = 1;
    this.rotation = 0;
  }

  public prev(event?: Event): void {
    event?.stopPropagation();
    if (this.previewIndex > 0) {
      this.selectPreview(this.previewIndex - 1);
    }
  }

  public next(event?: Event): void {
    event?.stopPropagation();
    if (this.previewIndex < this.pictures.length - 1) {
      this.selectPreview(this.previewIndex + 1);
    }
  }

  public zoomIn(event?: Event): void {
    event?.stopPropagation();
    this.zoom = Math.min(4, Number((this.zoom + 0.2).toFixed(2)));
  }

  public zoomOut(event?: Event): void {
    event?.stopPropagation();
    this.zoom = Math.max(0.4, Number((this.zoom - 0.2).toFixed(2)));
  }

  public resetZoom(event?: Event): void {
    event?.stopPropagation();
    this.zoom = 1;
    this.rotation = 0;
  }

  public rotate(event?: Event): void {
    event?.stopPropagation();
    this.rotation = (this.rotation + 90) % 360;
  }

  public download(item: PictureRow | null, event?: Event): void {
    event?.stopPropagation();
    if (!item || this.downloadingId) {
      return;
    }

    this.downloadingId = item.id;
    this.http
      .get('picture/getPictureDownload', {
        params: { id: item.id },
        responseType: 'blob',
        ...isError,
      })
      .pipe(finalize(() => (this.downloadingId = '')))
      .subscribe({
        next: (blob) => {
          saveBlob(blob as Blob, item.fileName || 'picture');
          this.message.success(this.i18n.t('picture.downloadSuccess'));
        },
      });
  }

  public remove(id: string): void {
    this.http
      .delete<ResponseResult<boolean>>('picture/removePicture', { params: { id }, ...isError })
      .subscribe({
        next: () => {
          this.message.success(this.i18n.t('common.deleteSuccess'));
          if (this.pictures.length === 1 && this.page > 1) {
            this.page--;
          }
          this.load();
        },
      });
  }

  public fullUrl(item: PictureRow): string {
    return resolveFileUrl(item.url);
  }

  @HostListener('window:keydown', ['$event'])
  public onKeydown(event: KeyboardEvent): void {
    if (this.previewIndex < 0) {
      return;
    }

    switch (event.key) {
      case 'Escape':
        this.closePreview();
        break;
      case 'ArrowLeft':
        this.prev();
        break;
      case 'ArrowRight':
        this.next();
        break;
      case '+':
      case '=':
        this.zoomIn();
        break;
      case '-':
        this.zoomOut();
        break;
      case '0':
        this.resetZoom();
        break;
    }
  }
}
