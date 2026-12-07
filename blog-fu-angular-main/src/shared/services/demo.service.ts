import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ResponseResult } from '../uilts/entities';
import { isError } from '../uilts/httpContextToken';

// 新增人：fgz
// 新增时间：2026-12-08 10:20
// 新增内容：功能演示模块前端服务。CRUD 使用标准 ResponseResult，上传使用 FormData。
export interface DemoItem {
  id: string;
  title?: string;
  content?: string;
  isEnabled: boolean;
  attachmentUrl?: string;
  attachmentName?: string;
  createTime?: string;
  updateTime?: string;
}

export interface DemoItemInput {
  title?: string;
  content?: string;
  isEnabled: boolean;
  attachmentUrl?: string;
  attachmentName?: string;
}

export interface DemoUploadResult {
  url: string;
  fileName: string;
  size: number;
}

@Injectable({ providedIn: 'root' })
export class DemoService {
  private readonly http = inject(HttpClient);

  public list(page: number, size: number, keyword = ''): Observable<ResponseResult<{ total: number; items: DemoItem[] }>> {
    const query = `page=${page}&size=${size}${keyword ? `&keyword=${encodeURIComponent(keyword)}` : ''}`;
    return this.http.get<ResponseResult<{ total: number; items: DemoItem[] }>>(`demo/items?${query}`, { ...isError });
  }

  public get(id: string): Observable<ResponseResult<DemoItem>> {
    return this.http.get<ResponseResult<DemoItem>>(`demo/items/${id}`, { ...isError });
  }

  public create(input: DemoItemInput): Observable<ResponseResult<{ id: string }>> {
    return this.http.post<ResponseResult<{ id: string }>>('demo/items', input, { ...isError });
  }

  public update(id: string, input: DemoItemInput): Observable<ResponseResult<{ id: string }>> {
    return this.http.put<ResponseResult<{ id: string }>>(`demo/items/${id}`, input, { ...isError });
  }

  public remove(id: string): Observable<ResponseResult<{ id: string }>> {
    return this.http.delete<ResponseResult<{ id: string }>>(`demo/items/${id}`, { ...isError });
  }

  public upload(file: File): Observable<ResponseResult<DemoUploadResult>> {
    const form = new FormData();
    form.append('file', file, file.name);
    return this.http.post<ResponseResult<DemoUploadResult>>('demo/items/upload', form, { ...isError });
  }
}
