import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ResponseResult } from 'src/shared/utils/entities';
import { isError } from 'src/shared/utils/httpContextToken';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { GlobalConfigService } from 'src/shared/services/global-config.service';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzWaveDirective } from 'ng-zorro-antd/core/wave';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzTableComponent, NzTheadComponent, NzTrDirective, NzTableCellDirective, NzThMeasureDirective, NzTbodyComponent } from 'ng-zorro-antd/table';
import { NgFor, DatePipe } from '@angular/common';
import { NzPopconfirmDirective } from 'ng-zorro-antd/popconfirm';
import { NzModalComponent, NzModalContentDirective } from 'ng-zorro-antd/modal';
import { NzRowDirective, NzColDirective } from 'ng-zorro-antd/grid';
import { NzFormItemComponent, NzFormLabelComponent, NzFormControlComponent } from 'ng-zorro-antd/form';
import { NzInputDirective } from 'ng-zorro-antd/input';
import { FormsModule } from '@angular/forms';
import { TranslatePipe } from '../../../shared/i18n/translate.pipe';

// 新增人：fgz
// 新增时间：2026-12-03 21:10
// 新增内容：角色管理页原来只有 “Role works!”，现接入 role/queryAll、role/add、role/edit、role/remove。
interface RoleRow {
  id: string;
  roleName?: string;
  roleDescribe?: string;
  createTime?: string;
}

@Component({
    selector: 'app-role',
    templateUrl: './role.component.html',
    styleUrls: ['./role.component.scss'],
    imports: [
        NzSpaceCompactItemDirective,
        NzButtonComponent,
        NzWaveDirective,
        ɵNzTransitionPatchDirective,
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
        NzRowDirective,
        NzFormItemComponent,
        NzColDirective,
        NzFormLabelComponent,
        NzFormControlComponent,
        NzInputDirective,
        FormsModule,
        DatePipe,
        TranslatePipe,
    ],
})
export class RoleComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly message = inject(NzMessageService);
  private readonly i18n = inject(I18nService);
  protected readonly globalConfig = inject(GlobalConfigService);

  public loading = false;
  public roles: RoleRow[] = [];
  public modalVisible = false;
  public saving = false;
  public editingId = '';
  public form = { roleName: '', roleDescribe: '' };

  public ngOnInit(): void {
    this.load();
  }

  public load(): void {
    this.loading = true;
    this.http
      .get<ResponseResult<RoleRow[]>>('role/queryAll', { ...isError })
      .pipe(finalize(() => (this.loading = false)))
      .subscribe({
        next: ({ data }) => (this.roles = data ?? []),
        error: () => (this.roles = []),
      });
  }

  public openCreate(): void {
    this.editingId = '';
    this.form = { roleName: '', roleDescribe: '' };
    this.modalVisible = true;
  }

  public openEdit(role: RoleRow): void {
    this.editingId = role.id;
    this.form = {
      roleName: role.roleName ?? '',
      roleDescribe: role.roleDescribe ?? '',
    };
    this.modalVisible = true;
  }

  public save(): void {
    if (!this.form.roleName.trim()) {
      this.message.warning(this.i18n.t('role.nameRequired'));
      return;
    }

    this.saving = true;
    const request$ = this.editingId
      ? this.http.put<ResponseResult<boolean>>(
          'role/edit',
          { id: this.editingId, ...this.form },
          { ...isError }
        )
      : this.http.post<ResponseResult<boolean>>('role/add', this.form, {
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
      .delete<ResponseResult<boolean>>(`role/remove?id=${id}`, { ...isError })
      .subscribe({
        next: () => {
          this.message.success(this.i18n.t('common.deleteSuccess'));
          this.load();
        },
      });
  }
}
