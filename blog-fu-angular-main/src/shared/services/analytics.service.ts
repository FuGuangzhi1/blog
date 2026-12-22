import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ResponseResult } from '../utils/entities';
import { isError } from '../utils/httpContextToken';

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
    pv: number;
    uv: number;
    todayPv: number;
    todayUv: number;
  };
  trend: Array<{ date: string; articles: number; comments: number }>;
  // 新增人：fgz
  // 新增时间：2026-12-21 18:20
  // 新增内容：访问统计：PV/UV 趋势、热门页面、来源与设备分布。
  visitTrend: Array<{ date: string; pv: number; uv: number }>;
  topPages: Array<{ path: string; count: number }>;
  referrers: Array<{ name: string; count: number }>;
  devices: Array<{ name: string; count: number }>;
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
