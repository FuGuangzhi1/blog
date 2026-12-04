import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ResponseResult } from 'src/shared/uilts/entities';
import { isError } from 'src/shared/uilts/httpContextToken';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { GlobalConfigService } from 'src/shared/services/global-config.service';

// 新增人：fgz
// 新增时间：2026-12-04 00:12
// 新增内容：评论管理页。列表展示评论内容、作者、所属文章，支持删除。
interface CommentRow {
  id: string;
  commentContent?: string;
  authorName?: string;
  level: number;
  articleTitle?: string;
  isAnonymity: boolean;
  createTime?: string;
}

@Component({
  standalone: false,
  selector: 'app-comment',
  templateUrl: './comment.component.html',
  styleUrls: ['./comment.component.scss'],
})
export class CommentComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly message = inject(NzMessageService);
  private readonly i18n = inject(I18nService);
  protected readonly globalConfig = inject(GlobalConfigService);

  public loading = false;
  public keyword = '';
  public comments: CommentRow[] = [];

  public ngOnInit(): void {
    this.load();
  }

  public load(): void {
    this.loading = true;
    this.http
      .get<ResponseResult<{ total: number; items: CommentRow[] }>>(
        'comment/getCommentList',
        { params: { page: 1, size: 100 }, ...isError }
      )
      .pipe(finalize(() => (this.loading = false)))
      .subscribe({
        next: ({ data }) => (this.comments = data?.items ?? []),
        error: () => (this.comments = []),
      });
  }

  public get filteredComments(): CommentRow[] {
    const key = this.keyword.trim().toLowerCase();
    if (!key) return this.comments;
    return this.comments.filter((item) =>
      [item.commentContent, item.authorName, item.articleTitle]
        .filter(Boolean)
        .some((value) => value!.toLowerCase().includes(key))
    );
  }

  public authorLabel(row: CommentRow): string {
    return row.authorName || (row.isAnonymity ? this.i18n.t('comment.anonymous') : '-');
  }

  public remove(id: string): void {
    this.http
      .delete<ResponseResult<boolean>>(`comment/removeComment?id=${id}`, {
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
