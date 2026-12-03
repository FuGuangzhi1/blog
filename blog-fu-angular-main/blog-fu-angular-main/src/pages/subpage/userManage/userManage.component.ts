import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ResponseResult } from 'src/shared/uilts/entities';
import { isError } from 'src/shared/uilts/httpContextToken';

// 新增人：fgz
// 新增时间：2026-12-03 21:00
// 新增内容：用户管理页原来只有 “userManage works!”，现接入 user/queryAll、user/remove 实现列表、搜索与删除。
interface UserRow {
  id: string;
  account?: string;
  name?: string;
  nickName?: string;
  email?: string;
  sex?: string;
  age?: number;
  createTime?: string;
  lastLoginDate?: string;
}

@Component({
  selector: 'app-userManage',
  templateUrl: './userManage.component.html',
  styleUrls: ['./userManage.component.scss'],
})
export class UserManageComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly message = inject(NzMessageService);

  public loading = false;
  public keyword = '';
  public users: UserRow[] = [];

  public ngOnInit(): void {
    this.load();
  }

  public load(): void {
    this.loading = true;
    this.http
      .get<ResponseResult<UserRow[]>>('user/queryAll', { ...isError })
      .pipe(finalize(() => (this.loading = false)))
      .subscribe({
        next: ({ data }) => (this.users = data ?? []),
        error: () => (this.users = []),
      });
  }

  public get filteredUsers(): UserRow[] {
    const keyword = this.keyword.trim().toLowerCase();
    if (!keyword) return this.users;
    return this.users.filter((user) =>
      [user.account, user.name, user.nickName, user.email]
        .filter(Boolean)
        .some((value) => value!.toLowerCase().includes(keyword))
    );
  }

  public remove(id: string): void {
    this.http
      .delete<ResponseResult<boolean>>(`user/remove?id=${id}`, { ...isError })
      .subscribe({
        next: ({ message }) => {
          this.message.success(message || '删除成功');
          this.load();
        },
      });
  }
}
