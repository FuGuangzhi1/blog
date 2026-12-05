import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ResponseResult } from '../uilts/entities';
import { isError } from '../uilts/httpContextToken';

// 新增人：fgz
// 新增时间：2026-12-05 10:00
// 新增内容：数据洞察接口。
export interface AnalyticsOverview {
  generatedAt: string;
  kpis: {
    articles: number;
    comments: number;
    diaries: number;
    users: number;
    pictures: number;
    totalHeat: number;
    todayArticles: number;
    todayComments: number;
    weekComments: number;
  };
  trend: Array<{ date: string; articles: number; comments: number }>;
  topArticles: Array<{ id: string; title: string; heat: number; createTime: string }>;
  types: Array<{ name: string; value: number }>;
}

@Injectable({ providedIn: 'root' })
export class AnalyticsService {
  private readonly http = inject(HttpClient);

  public getOverview(days = 14): Observable<ResponseResult<AnalyticsOverview>> {
    return this.http.get<ResponseResult<AnalyticsOverview>>('analytics/getOverview', {
      params: { days },
      ...isError,
    });
  }
}
