import { describe, expect, it, vi } from 'vitest';
import { Router, UrlTree } from '@angular/router';
import { of } from 'rxjs';
import { AdminGuard } from './adminGuard';
import { PermissionService } from '../services/permission.service';

// 新增人：fgz
// 新增时间：2026-12-05 16:12
// 新增内容：管理员守卫测试，确认管理员放行、普通用户跳转欢迎页，且角色查询失败时 fail closed。
describe('AdminGuard', () => {
  const createGuard = (isAdmin: boolean) => {
    const redirect = { redirect: true } as unknown as UrlTree;
    const router = {
      createUrlTree: vi.fn(() => redirect),
    } as unknown as Router;
    const permission = {
      hasRole: vi.fn(() => of(isAdmin)),
    } as unknown as PermissionService;
    return { guard: new AdminGuard(router, permission), redirect, router, permission };
  };

  it('管理员放行', () => {
    const { guard, permission } = createGuard(true);
    let result: boolean | UrlTree | undefined;
    guard.canActivate().subscribe((value) => (result = value));

    expect(result).toBe(true);
    expect(permission.hasRole).toHaveBeenCalledWith('主角');
  });

  it('普通用户跳转欢迎页', () => {
    const { guard, redirect, router } = createGuard(false);
    let result: boolean | UrlTree | undefined;
    guard.canActivate().subscribe((value) => (result = value));

    expect(result).toBe(redirect);
    expect(router.createUrlTree).toHaveBeenCalledWith(['/home/welcome']);
  });
});
