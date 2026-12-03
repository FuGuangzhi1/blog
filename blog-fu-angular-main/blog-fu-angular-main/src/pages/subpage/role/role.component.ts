import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ResponseResult } from 'src/shared/uilts/entities';
import { isError } from 'src/shared/uilts/httpContextToken';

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
})
export class RoleComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly message = inject(NzMessageService);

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
      this.message.warning('请填写角色名');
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
      next: ({ message }) => {
        this.message.success(message || '保存成功');
        this.modalVisible = false;
        this.load();
      },
    });
  }

  public remove(id: string): void {
    this.http
      .delete<ResponseResult<boolean>>(`role/remove?id=${id}`, { ...isError })
      .subscribe({
        next: ({ message }) => {
          this.message.success(message || '删除成功');
          this.load();
        },
      });
  }
}
