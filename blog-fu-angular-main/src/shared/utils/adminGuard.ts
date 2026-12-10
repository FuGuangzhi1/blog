import { Injectable } from '@angular/core';
import { CanActivate, Router, UrlTree } from '@angular/router';
import { Observable, map } from 'rxjs';
import { PermissionService } from '../services/permission.service';

// 新增人：fgz
// 新增时间：2026-12-05 16:05
// 新增内容：管理员路由守卫。后端已对管理接口做角色校验，这里补前端 UX 防线，
//           普通登录用户直接输入 /home/permissions 等 URL 时跳回欢迎页。
//           角色查询失败时按无权限处理（fail closed），避免异常情况下误放行。
@Injectable({ providedIn: 'root' })
export class AdminGuard implements CanActivate {
  constructor(
    private readonly router: Router,
    private readonly permission: PermissionService
  ) {}

  public canActivate(): Observable<boolean | UrlTree> {
    return this.permission
      .hasRole('主角')
      .pipe(map((isAdmin) => (isAdmin ? true : this.router.createUrlTree(['/home/welcome']))));
  }
}
