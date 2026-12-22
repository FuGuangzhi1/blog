import { DatePipe, NgFor } from '@angular/common';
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
// 新增内容：标签管理页。支持标签的新增、编辑、删除与文章数量统计。
interface TagRow {
  id: string;
  name?: string;
  color?: string;
  sort?: number;
  articleCount?: number;
  createTime?: string;
}

@Component({
  selector: 'app-tag',
  templateUrl: './tag.component.html',
  styleUrls: ['./tag.component.scss'],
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
export class TagComponent implements OnInit {
  private readonly contentAdmin = inject(ContentAdminService);
  private readonly message = inject(NzMessageService);
  private readonly i18n = inject(I18nService);
  protected readonly globalConfig = inject(GlobalConfigService);

  public loading = false;
  public saving = false;
  public tags: TagRow[] = [];
  public modalVisible = false;
  public editingId = '';
  public form = {
    name: '',
    color: '#2563eb',
    sort: 0,
  };

  public ngOnInit(): void {
    this.load();
  }

  public load(): void {
    this.loading = true;
    this.contentAdmin
      .getTagList<TagRow>(true)
      .pipe(finalize(() => (this.loading = false)))
      .subscribe({
        next: ({ data }) => (this.tags = Array.isArray(data) ? data : []),
        error: () => (this.tags = []),
      });
  }

  public openCreate(): void {
    this.editingId = '';
    this.form = { name: '', color: '#2563eb', sort: this.tags.length };
    this.modalVisible = true;
  }

  public openEdit(row: TagRow): void {
    this.editingId = row.id;
    this.form = {
      name: row.name ?? '',
      color: row.color ?? '#2563eb',
      sort: row.sort ?? 0,
    };
    this.modalVisible = true;
  }

  public save(): void {
    if (!this.form.name.trim()) {
      this.message.warning(this.i18n.t('tag.nameRequired'));
      return;
    }
    this.saving = true;
    const body = {
      name: this.form.name.trim(),
      color: this.form.color.trim() || null,
      sort: Number(this.form.sort) || 0,
    };
    const request$ = this.editingId
      ? this.contentAdmin.editTag({ id: this.editingId, ...body })
      : this.contentAdmin.addTag(body);
    request$.pipe(finalize(() => (this.saving = false))).subscribe({
      next: () => {
        this.message.success(this.i18n.t('common.saveSuccess'));
        this.modalVisible = false;
        this.load();
      },
    });
  }

  public remove(id: string): void {
    this.contentAdmin.removeTag(id).subscribe({
      next: () => {
        this.message.success(this.i18n.t('common.deleteSuccess'));
        this.load();
      },
    });
  }
}
