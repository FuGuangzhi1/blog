import { DatePipe, NgFor, NgIf } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzFormControlComponent, NzFormItemComponent, NzFormLabelComponent } from 'ng-zorro-antd/form';
import { NzInputDirective } from 'ng-zorro-antd/input';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalComponent, NzModalContentDirective } from 'ng-zorro-antd/modal';
import { NzPopconfirmDirective } from 'ng-zorro-antd/popconfirm';
import {
  NzTableComponent,
  NzTbodyComponent,
  NzTableCellDirective,
  NzThMeasureDirective,
  NzTheadComponent,
  NzTrDirective,
} from 'ng-zorro-antd/table';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { ContentAdminService } from 'src/shared/services/content-admin.service';
import { GlobalConfigService } from 'src/shared/services/global-config.service';
import { TranslatePipe } from '../../../shared/i18n/translate.pipe';

// 新增人：fgz
// 新增时间：2026-12-21 18:20
// 新增内容：友情链接管理页。支持新增、编辑、删除与前台可见性开关。
interface FriendLinkRow {
  id: string;
  name?: string;
  url?: string;
  description?: string;
  avatarUrl?: string;
  sort?: number;
  isVisible?: boolean;
  createTime?: string;
}

@Component({
  selector: 'app-friend-link',
  templateUrl: './friendLink.component.html',
  styleUrls: ['./friendLink.component.scss'],
  imports: [
    NzInputDirective,
    FormsModule,
    NzButtonComponent,
    NzTableComponent,
    NzTheadComponent,
    NzTrDirective,
    NzTableCellDirective,
    NzThMeasureDirective,
    NzTbodyComponent,
    NgFor,
    NgIf,
    NzPopconfirmDirective,
    NzModalComponent,
    NzModalContentDirective,
    NzFormItemComponent,
    NzFormLabelComponent,
    NzFormControlComponent,
    DatePipe,
    TranslatePipe,
  ],
})
export class FriendLinkComponent implements OnInit {
  private readonly contentAdmin = inject(ContentAdminService);
  private readonly message = inject(NzMessageService);
  private readonly i18n = inject(I18nService);
  protected readonly globalConfig = inject(GlobalConfigService);

  public loading = false;
  public saving = false;
  public links: FriendLinkRow[] = [];
  public modalVisible = false;
  public editingId = '';
  public form = {
    name: '',
    url: '',
    description: '',
    avatarUrl: '',
    sort: 0,
    isVisible: true,
  };

  public ngOnInit(): void {
    this.load();
  }

  public load(): void {
    this.loading = true;
    this.contentAdmin
      .getFriendLinks<FriendLinkRow>(true)
      .pipe(finalize(() => (this.loading = false)))
      .subscribe({
        next: ({ data }) => (this.links = Array.isArray(data) ? data : []),
        error: () => (this.links = []),
      });
  }

  public openCreate(): void {
    this.editingId = '';
    this.form = {
      name: '',
      url: '',
      description: '',
      avatarUrl: '',
      sort: this.links.length,
      isVisible: true,
    };
    this.modalVisible = true;
  }

  public openEdit(row: FriendLinkRow): void {
    this.editingId = row.id;
    this.form = {
      name: row.name ?? '',
      url: row.url ?? '',
      description: row.description ?? '',
      avatarUrl: row.avatarUrl ?? '',
      sort: row.sort ?? 0,
      isVisible: row.isVisible ?? true,
    };
    this.modalVisible = true;
  }

  public save(): void {
    if (!this.form.name.trim()) {
      this.message.warning(this.i18n.t('friendLink.nameRequired'));
      return;
    }
    if (!/^https?:\/\//i.test(this.form.url.trim())) {
      this.message.warning(this.i18n.t('friendLink.urlRequired'));
      return;
    }
    this.saving = true;
    const body = {
      name: this.form.name.trim(),
      url: this.form.url.trim(),
      description: this.form.description.trim() || null,
      avatarUrl: this.form.avatarUrl.trim() || null,
      sort: Number(this.form.sort) || 0,
      isVisible: this.form.isVisible,
    };
    const request$ = this.editingId
      ? this.contentAdmin.editFriendLink({ id: this.editingId, ...body })
      : this.contentAdmin.addFriendLink(body);
    request$.pipe(finalize(() => (this.saving = false))).subscribe({
      next: () => {
        this.message.success(this.i18n.t('common.saveSuccess'));
        this.modalVisible = false;
        this.load();
      },
    });
  }

  public remove(id: string): void {
    this.contentAdmin.removeFriendLink(id).subscribe({
      next: () => {
        this.message.success(this.i18n.t('common.deleteSuccess'));
        this.load();
      },
    });
  }
}
