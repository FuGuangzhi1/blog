import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { ResponseResult } from 'src/shared/uilts/entities';
import { isError } from 'src/shared/uilts/httpContextToken';
import { CurrentUser, getCurrentUser } from 'src/shared/uilts/auth';

// 新增人：fgz
// 新增时间：2026-12-04 11:25
// 新增内容：首页仪表盘。原来只有 “welcome works!”，现展示文章/评论/日记/用户/图片统计
//           与最近文章、评论、日记，数据来自 dashboard/getSummary。
interface DashboardSummary {
  articleCount: number;
  commentCount: number;
  diaryCount: number;
  userCount: number;
  pictureCount: number;
  recentArticles: Array<{ id: string; title?: string; heat: number; createTime?: string }>;
  recentComments: Array<{ id: string; content?: string; authorName?: string; createTime?: string }>;
  recentDiaries: Array<{ id: string; title?: string; mood?: string; createTime?: string }>;
}

interface StatCard {
  key: string;
  icon: string;
  color: string;
  value: number;
}

@Component({
  standalone: false,
  selector: 'app-welcome',
  templateUrl: './welcome.component.html',
  styleUrls: ['./welcome.component.scss'],
})
export class WelcomeComponent implements OnInit {
  private readonly http = inject(HttpClient);

  public loading = false;
  public summary: DashboardSummary | null = null;
  public currentUser: CurrentUser | null = getCurrentUser();
  public readonly today = new Date();

  public stats: StatCard[] = this.buildStats(null);

  public get displayName(): string {
    return (
      this.currentUser?.nickName ||
      this.currentUser?.name ||
      this.currentUser?.account ||
      ''
    );
  }

  public ngOnInit(): void {
    this.load();
  }

  public load(): void {
    this.loading = true;
    this.http
      .get<ResponseResult<DashboardSummary>>('dashboard/getSummary', { ...isError })
      .pipe(finalize(() => (this.loading = false)))
      .subscribe({
        next: ({ data }) => {
          this.summary = data ?? null;
          this.stats = this.buildStats(this.summary);
        },
        error: () => {
          this.summary = null;
          this.stats = this.buildStats(null);
        },
      });
  }

  /**
   * 统计卡片数据
   */
  private buildStats(summary: DashboardSummary | null): StatCard[] {
    return [
      { key: 'welcome.articles', icon: 'file-text', color: '#1e88e5', value: summary?.articleCount ?? 0 },
      { key: 'welcome.comments', icon: 'message', color: '#00a870', value: summary?.commentCount ?? 0 },
      { key: 'welcome.diaries', icon: 'book', color: '#ed7b2f', value: summary?.diaryCount ?? 0 },
      { key: 'welcome.users', icon: 'team', color: '#7b61ff', value: summary?.userCount ?? 0 },
      { key: 'welcome.pictures', icon: 'picture', color: '#d54941', value: summary?.pictureCount ?? 0 },
    ];
  }
}
