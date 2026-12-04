import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ResponseResult } from 'src/shared/uilts/entities';
import { isError } from 'src/shared/uilts/httpContextToken';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { GlobalConfigService } from 'src/shared/services/global-config.service';

// 新增人：fgz
// 新增时间：2026-12-04 00:18
// 新增内容：日记页原来只有 “Diary works!”，现接入 diary 接口实现列表、新增、编辑、删除。
interface DiaryRow {
  id: string;
  title?: string;
  weather?: string;
  mood?: string;
  content?: string;
  createTime?: string;
}

@Component({
  standalone: false,
  selector: 'app-diary',
  templateUrl: './diary.component.html',
  styleUrls: ['./diary.component.scss'],
})
export class DiaryComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly message = inject(NzMessageService);
  private readonly i18n = inject(I18nService);
  protected readonly globalConfig = inject(GlobalConfigService);

  public loading = false;
  public saving = false;
  public diaries: DiaryRow[] = [];
  public modalVisible = false;
  public editingId = '';
  public form = { title: '', weather: '', mood: '', content: '' };

  public ngOnInit(): void {
    this.load();
  }

  public load(): void {
    this.loading = true;
    this.http
      .get<ResponseResult<{ total: number; items: DiaryRow[] }>>(
        'diary/getDiaryList',
        { params: { page: 1, size: 50 }, ...isError }
      )
      .pipe(finalize(() => (this.loading = false)))
      .subscribe({
        next: ({ data }) => (this.diaries = data?.items ?? []),
        error: () => (this.diaries = []),
      });
  }

  public openCreate(): void {
    this.editingId = '';
    this.form = { title: '', weather: '', mood: '', content: '' };
    this.modalVisible = true;
  }

  public openEdit(row: DiaryRow): void {
    this.editingId = row.id;
    this.form = {
      title: row.title ?? '',
      weather: row.weather ?? '',
      mood: row.mood ?? '',
      content: row.content ?? '',
    };
    this.modalVisible = true;
  }

  public save(): void {
    if (!this.form.title.trim() && !this.form.content.trim()) {
      this.message.warning(this.i18n.t('diary.emptyCheck'));
      return;
    }

    this.saving = true;
    const request$ = this.editingId
      ? this.http.put<ResponseResult<boolean>>(
          'diary/editDiary',
          { id: this.editingId, ...this.form },
          { ...isError }
        )
      : this.http.post<ResponseResult<boolean>>('diary/addDiary', this.form, {
          ...isError,
        });

    request$.pipe(finalize(() => (this.saving = false))).subscribe({
      next: () => {
        this.message.success(this.i18n.t('common.saveSuccess'));
        this.modalVisible = false;
        this.load();
      },
    });
  }

  public remove(id: string): void {
    this.http
      .delete<ResponseResult<boolean>>(`diary/removeDiary?id=${id}`, {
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
