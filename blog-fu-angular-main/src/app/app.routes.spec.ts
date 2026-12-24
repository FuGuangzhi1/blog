import '@angular/compiler';
import { describe, expect, it } from 'vitest';
import { routes } from './app.routes';
import { AdminGuard } from 'src/shared/utils/adminGuard';
import { LoginGuard } from 'src/shared/utils/loginGuard';

// 新增人：fgz
// 新增时间：2026-12-07 12:54
// 新增内容：路由表回归测试。管理员页面必须同时有 AdminGuard 且保持懒加载，
//           避免后续加页面时误把权限页放进公开路由或改成同步加载。
describe('app routing', () => {
  const home = routes.find((route) => route.path === 'home');

  it('后台外壳需要登录守卫', () => {
    expect(home).toBeTruthy();
    expect(home?.canActivate).toContain(LoginGuard);
  });

  it.each([
    'permissions',
    'role',
    'userManage',
    'dictionaryData',
    'log',
    'aiSetting',
    'analytics',
    'dataLab',
    'demo',
    'study',
    'recycle',
    'tag',
    'friendLink',
    'systemStatus',
  ])('管理员路由 %s 使用 AdminGuard 且懒加载', (path) => {
    const route = home?.children?.find((child) => child.path === path);

    expect(route).toBeTruthy();
    expect(route?.canActivate).toContain(AdminGuard);
    expect(typeof route?.loadComponent).toBe('function');
  });

  it('未知路径落到 404 组件', () => {
    const wildcard = routes.find((route) => route.path === '**');

    expect(wildcard).toBeTruthy();
    expect(typeof wildcard?.component).toBe('function');
  });
});
