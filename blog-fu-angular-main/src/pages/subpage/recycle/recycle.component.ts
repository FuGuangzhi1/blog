import { Component, OnInit, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { ContentAdminService } from 'src/shared/services/content-admin.service';
import { GlobalConfigService } from 'src/shared/services/global-config.service';
import { NzTabsComponent, NzTabComponent } from 'ng-zorro-antd/tabs';
import { NzTableComponent, NzTheadComponent, NzTrDirective, NzTableCellDirective, NzThMeasureDirective, NzTbodyComponent } from 'ng-zorro-antd/table';
import { NgFor, DatePipe } from '@angular/common';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzPopconfirmDirective } from 'ng-zorro-antd/popconfirm';
import { TranslatePipe } from '../../../shared/i18n/translate.pipe';

// 新增人：fgz
// 新增时间：2026-12-04 11:30
// 新增内容：后台回收站。展示软删除的文章、评论、日记，并支持一键恢复。
interface DeletedArticle {
  id: string;
  title?: string;
  articleTypeName?: string;
  author?: string;
  createTime?: string;
}

interface DeletedComment {
  id: string;
  commentContent?: string;
  authorName?: string;
  articleTitle?: string;
  isAnonymity?: boolean;
  createTime?: string;
}

interface DeletedDiary {
  id: string;
  title?: string;
  mood?: string;
  content?: string;
  createTime?: string;
}

@Component({
    selector: 'app-recycle',
    templateUrl: './recycle.component.html',
    styleUrls: ['./recycle.component.scss'],
    imports: [
        NzTabsComponent,
        NzTabComponent,
        NzTableComponent,
        NzTheadComponent,
        NzTrDirective,
        NzTableCellDirective,
        NzThMeasureDirective,
        NzTbodyComponent,
        NgFor,
        NzSpaceCompactItemDirective,
        NzButtonComponent,
        ɵNzTransitionPatchDirective,
        NzPopconfirmDirective,
        DatePipe,
        TranslatePipe,
    ],
})
export class RecycleComponent implements OnInit {
  private readonly contentAdmin = inject(ContentAdminService);
  private readonly message = inject(NzMessageService);
  private readonly i18n = inject(I18nService);
  protected readonly globalConfig = inject(GlobalConfigService);

  public activeTab = 0;
  public loadingArticles = false;
  public loadingComments = false;
  public loadingDiaries = false;
  public articles: DeletedArticle[] = [];
  public comments: DeletedComment[] = [];
  public diaries: DeletedDiary[] = [];

  public ngOnInit(): void {
    this.loadArticles();
    this.loadComments();
    this.loadDiaries();
  }

  public loadArticles(): void {
    this.loadingArticles = true;
    this.contentAdmin
      .getDeletedArticles<DeletedArticle>({ page: 1, size: 100 })
      .pipe(finalize(() => (this.loadingArticles = false)))
      .subscribe({
        next: ({ data }) => (this.articles = data?.items ?? []),
        error: () => (this.articles = []),
      });
  }

  public loadComments(): void {
    this.loadingComments = true;
    this.contentAdmin
      .getDeletedComments<DeletedComment>({ page: 1, size: 100 })
      .pipe(finalize(() => (this.loadingComments = false)))
      .subscribe({
        next: ({ data }) => (this.comments = data?.items ?? []),
        error: () => (this.comments = []),
      });
  }

  public loadDiaries(): void {
    this.loadingDiaries = true;
    this.contentAdmin
      .getDeletedDiaries<DeletedDiary>({ page: 1, size: 100 })
      .pipe(finalize(() => (this.loadingDiaries = false)))
      .subscribe({
        next: ({ data }) => (this.diaries = data?.items ?? []),
        error: () => (this.diaries = []),
      });
  }

  public restoreArticle(id: string): void {
    this.restore(this.contentAdmin.restoreArticle(id), () => this.loadArticles());
  }

  public restoreComment(id: string): void {
    this.restore(this.contentAdmin.restoreComment(id), () => this.loadComments());
  }

  public restoreDiary(id: string): void {
    this.restore(this.contentAdmin.restoreDiary(id), () => this.loadDiaries());
  }

  private restore(request$: ReturnType<ContentAdminService['restoreArticle']>, reload: () => void): void {
    request$.subscribe({
      next: () => {
        this.message.success(this.i18n.t('recycle.restoreSuccess'));
        reload();
      },
    });
  }
}
