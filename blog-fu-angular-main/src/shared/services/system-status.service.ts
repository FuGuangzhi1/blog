import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ResponseResult } from '../utils/entities';
import { isError } from '../utils/httpContextToken';

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：系统状态监控接口与类型定义。

export interface SystemStatus {
  serverTime: string;
  uptimeSeconds: number;
  environment: string;
  runtimeVersion: string;
  appVersion: string;
  workingSetMb: number;
  managedMemoryMb: number;
  gen0Collections: number;
  gen1Collections: number;
  gen2Collections: number;
  threadCount: number;
  dbProvider: string;
  dbConnected: boolean;
  dbLatencyMs: number;
  dbError?: string | null;
  articleCount: number;
  commentCount: number;
  userCount: number;
  diaryCount: number;
  aiConfigured: boolean;
  mailConfigured: boolean;
  scheduledPublisherLastRun?: string | null;
  scheduledPublisherLastCount: number;
}

@Injectable({ providedIn: 'root' })
export class SystemStatusService {
  private readonly http = inject(HttpClient);

  public getStatus(): Observable<ResponseResult<SystemStatus>> {
    return this.http.get<ResponseResult<SystemStatus>>('systemStatus/getStatus', { ...isError });
  }
}
