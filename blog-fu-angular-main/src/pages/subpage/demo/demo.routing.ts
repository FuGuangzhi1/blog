import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { DemoComponent } from './demo.component';

// 新增人：fgz
// 新增时间：2026-12-08 10:36
// 新增内容：功能演示路由。父路由 /home 已加 AdminGuard，这里只声明页面。
const routes: Routes = [{ path: '', component: DemoComponent }];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class DemoRoutes {}
