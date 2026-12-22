import { Component, OnInit, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { ContentAdminService } from 'src/shared/services/content-admin.service';
import { GlobalConfigService } from 'src/shared/services/global-config.service';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzInputGroupComponent, NzInputGroupWhitSuffixOrPrefixDirective, NzInputDirective } from 'ng-zorro-antd/input';
import { FormsModule } from '@angular/forms';
import { NzIconDirective } from 'ng-zorro-antd/icon';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzWaveDirective } from 'ng-zorro-antd/core/wave';
import { NzTableComponent, NzTheadComponent, NzTrDirective, NzTableCellDirective, NzThMeasureDirective, NzTbodyComponent } from 'ng-zorro-antd/table';
import { NgClass, NgFor, DatePipe } from '@angular/common';
import { NzPopconfirmDirective } from 'ng-zorro-antd/popconfirm';
import { NzSelectComponent, NzOptionComponent } from 'ng-zorro-antd/select';
import { TranslatePipe } from '../../../shared/i18n/translate.pipe';

// 新增人：fgz
// 新增时间：2026-12-04 00:12
// 新增内容：评论管理页。列表展示评论内容、作者、所属文章，支持删除。
// 修改人：fgz
// 修改时间：2026-12-21 18:20
// 修改内容：新增审核状态筛选、状态列以及待审核评论的通过/拒绝操作。
interface CommentRow {
  id: string;
  commentContent?: string;
  authorName?: string;
  level: number;
  articleTitle?: string;
  isAnonymity: boolean;
  createTime?: string;
  status?: number;
}

@Component({
    selector: 'app-comment',
    templateUrl: './comment.component.html',
    styleUrls: ['./comment.component.scss'],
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
        NzSelectComponent,
        NzOptionComponent,
        NgClass,
        DatePipe,
        TranslatePipe,
    ],
})
export class CommentComponent implements OnInit {
  private readonly contentAdmin = inject(ContentAdminService);
  private readonly message = inject(NzMessageService);
  private readonly i18n = inject(I18nService);
  protected readonly globalConfig = inject(GlobalConfigService);

  public loading = false;
  public keyword = '';
  public statusFilter = -1;
  public comments: CommentRow[] = [];

  public ngOnInit(): void {
    this.load();
  }

  public load(): void {
    this.loading = true;
    this.contentAdmin
      .getCommentList<CommentRow>({
        page: 1,
        size: 100,
        status: this.statusFilter >= 0 ? this.statusFilter : undefined,
      })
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

  public statusLabel(status?: number): string {
    if (status === 0) {
      return this.i18n.t('comment.statusPending');
    }
    if (status === 2) {
      return this.i18n.t('comment.statusRejected');
    }
    return this.i18n.t('comment.statusApproved');
  }

  public statusClass(status?: number): string {
    if (status === 0) {
      return 'status-pending';
    }
    if (status === 2) {
      return 'status-rejected';
    }
    return 'status-approved';
  }

  public approve(id: string): void {
    this.contentAdmin.approveComment(id).subscribe({
      next: () => {
        this.message.success(this.i18n.t('comment.auditSuccess'));
        this.load();
      },
    });
  }

  public reject(id: string): void {
    this.contentAdmin.rejectComment(id).subscribe({
      next: () => {
        this.message.success(this.i18n.t('comment.auditSuccess'));
        this.load();
      },
    });
  }

  public remove(id: string): void {
    this.contentAdmin
      .removeComment(id)
      .subscribe({
        next: () => {
          this.message.success(this.i18n.t('common.deleteSuccess'));
          this.load();
        },
      });
  }
}
