import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, finalize, map, tap } from 'rxjs';
import { environment } from 'src/environments/environment';
import { isError } from '../utils/httpContextToken';
import { ResponseResult } from '../utils/entities';

// 修改人：fgz
// 修改时间：2026-12-04 17:00
// 修改内容：视频服务补齐 id/创建时间/完整播放地址，供列表、下载、删除使用。
export interface VideoRow {
  id: string;
  fileName?: string;
  /** 后端存储文件名（用于拼接播放地址） */
  guidName: string;
  /** 完整播放地址 */
  url: string;
  createTime?: string;
}

@Injectable({
  providedIn: 'root',
})
export class VideoService {
  private readonly http = inject(HttpClient);

  public videos: VideoRow[] = [];
  public loading = false;

  /**
   * 加载视频列表
   */
  public load(): Observable<VideoRow[]> {
    this.loading = true;
    return this.http
      .get<VideoRow[] | ResponseResult<VideoRow[]>>('Video/getVideoUrl', { ...isError })
      .pipe(
        map((response) => {
          const list = Array.isArray(response) ? response : response?.data ?? [];
          return list.map((item) => ({
            ...item,
            url: /^https?:/i.test(item.guidName)
              ? item.guidName
              : `${environment.imgUrl}/video/${item.guidName}`,
          }));
        }),
        tap((list) => (this.videos = list)),
        finalize(() => (this.loading = false))
      );
  }

  /**
   * 下载视频
   */
  public download(id: string): Observable<Blob> {
    return this.http.get("Video/getVideoDownload", {
      params: { id },
      responseType: "blob",
      ...isError,
    });
  }

  /**
   * 删除视频
   */
  public remove(id: string): Observable<ResponseResult<boolean>> {
    return this.http.delete<ResponseResult<boolean>>("Video/removeVideo", {
      params: { id },
      ...isError,
    });
  }

  /**
   * 兼容旧调用
   */
  public getBaerVideoStream(): void {
    this.load().subscribe({ error: () => (this.videos = []) });
  }
}
