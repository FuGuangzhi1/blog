import { getAuthToken } from 'src/shared/uilts/auth';
import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzUploadChangeParam, NzUploadComponent } from 'ng-zorro-antd/upload';
import { ResponseResult } from 'src/shared/uilts/entities';
import { isError } from 'src/shared/uilts/httpContextToken';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { VideoRow, VideoService } from 'src/shared/services/video.service';
import { saveBlob } from 'src/shared/uilts/url';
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
import { NzEmptyComponent } from 'ng-zorro-antd/empty';
import { TranslatePipe } from '../../../shared/i18n/translate.pipe';

// 修改人：fgz
// 修改时间：2026-12-04 17:05
// 修改内容：视频页体验升级：拖拽上传、搜索、播放信息栏、下载与删除。
@Component({
    selector: 'app-video',
    templateUrl: './video.component.html',
    styleUrls: ['./video.component.scss'],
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
        NzPopconfirmDirective,
        NzEmptyComponent,
        NgFor,
        DatePipe,
        TranslatePipe,
    ],
})
export class VideoComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly msg = inject(NzMessageService);
  private readonly i18n = inject(I18nService);
  protected readonly videoService = inject(VideoService);

  // 修改人：fgz
  // 修改时间：2026-12-08 10:30
  // 修改内容：改为 getter，上传时读取最新的内存令牌；原来在构造时快照，
  //           401 自动续期后仍用旧 token，上传会再次 401。
  public get headers(): { AccessToken: string } {
    return { AccessToken: getAuthToken() };
  }
  public selected: VideoRow | null = null;
  public keyword = '';
  public uploading = false;
  public downloadingId = '';
  public deletingId = '';

  public get filteredVideos(): VideoRow[] {
    const keyword = this.keyword.trim().toLowerCase();
    if (!keyword) {
      return this.videoService.videos;
    }
    return this.videoService.videos.filter((item) =>
      (item.fileName || item.guidName).toLowerCase().includes(keyword)
    );
  }

  public ngOnInit(): void {
    this.reload();
  }

  public reload(): void {
    this.videoService.load().subscribe({
      next: (list) => {
        if (this.selected) {
          this.selected = list.find((item) => item.id === this.selected!.id) ?? list[0] ?? null;
        } else {
          this.selected = list[0] ?? null;
        }
      },
      error: () => (this.selected = null),
    });
  }

  public play(item: VideoRow): void {
    this.selected = item;
  }

  public download(item: VideoRow, event?: Event): void {
    event?.stopPropagation();
    if (this.downloadingId) {
      return;
    }

    this.downloadingId = item.id;
    this.http
      .get('Video/getVideoDownload', {
        params: { id: item.id },
        responseType: 'blob',
        ...isError,
      })
      .pipe(finalize(() => (this.downloadingId = '')))
      .subscribe({
        next: (blob) => {
          saveBlob(blob as Blob, item.fileName || 'video');
          this.msg.success(this.i18n.t('video.downloadSuccess'));
        },
      });
  }

  public remove(item: VideoRow, event?: Event): void {
    event?.stopPropagation();
    this.deletingId = item.id;
    this.http
      .delete<ResponseResult<boolean>>('Video/removeVideo', {
        params: { id: item.id },
        ...isError,
      })
      .pipe(finalize(() => (this.deletingId = '')))
      .subscribe({
        next: () => {
          this.msg.success(this.i18n.t('common.deleteSuccess'));
          if (this.selected?.id === item.id) {
            this.selected = null;
          }
          this.reload();
        },
      });
  }

  public handleChange(info: NzUploadChangeParam): void {
    if (info.file.status === 'uploading') {
      this.uploading = true;
      return;
    }

    this.uploading = false;
    if (info.file.status === 'done') {
      this.msg.success(this.i18n.t('video.uploadSuccess'));
      this.reload();
    } else if (info.file.status === 'error') {
      this.msg.error(this.i18n.t('video.uploadFailed'));
    }
  }
}
