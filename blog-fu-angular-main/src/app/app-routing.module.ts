import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { Routes, RouterModule } from '@angular/router';
import { NotFoundComponent } from 'src/pages/commpots/notFound/notFound.component';
import { IndexComponent } from 'src/pages/index/index.component';
import { LayoutComponent } from 'src/pages/layout/layout.component';
import { LoginGuard } from 'src/shared/uilts/loginGuard';
import { AdminGuard } from 'src/shared/uilts/adminGuard';

// 修改人：fgz 修改时间：2026-12-07 12:50 修改内容：导出路由表，供单测校验懒加载与管理员守卫覆盖。
export const routes: Routes = [
  {
    path: '',
    redirectTo: 'index',
    pathMatch: 'full',
  },
  { path: 'index', component: IndexComponent },
  {
    path: 'home',
    component: LayoutComponent,
    canActivate: [LoginGuard],
    children: [
      {
        path: '',
        redirectTo: 'welcome',
        pathMatch: 'full',
      },
      {
        path: 'welcome',
        loadChildren: () =>
          import('../pages/subpage/welcome/welcome.module').then(
            (welcome) => welcome.WelcomeModule
          ),
        data: { animation: 'welcome' },
      },
      // 修改人：fgz
      // 修改时间：2026-12-04 12:18
      // 修改内容：数据库菜单的 path 是 chatRoom / friendChat / picture / video，
      //           这里补齐对应路由；旧的 chat、baerVideo 保留重定向，避免已保存的 tab 失效。
      { path: 'chat', redirectTo: 'chatRoom', pathMatch: 'full' },
      {
        path: 'chatRoom',
        loadChildren: () =>
          import('../pages/subpage/chatRoom/chatRoom.module').then(
            (chatRoom) => chatRoom.ChatRoomModule
          ),
        data: { animation: 'chatRoom' },
      },
      {
        path: 'friendChat',
        loadChildren: () =>
          import('../pages/subpage/friendChat/friendChat.module').then(
            (friendChat) => friendChat.FriendChatModule
          ),
        data: { animation: 'friendChat' },
      },
      {
        path: 'picture',
        loadChildren: () =>
          import('../pages/subpage/picture/picture.module').then(
            (picture) => picture.PictureModule
          ),
        data: { animation: 'picture' },
      },
      {
        path: 'diary',
        loadChildren: () =>
          import('../pages/subpage/diary/diary.module').then(
            (diary) => diary.DiaryModule
          ),
        data: { animation: 'diary' },
      },
      {
        path: 'dictionaryData',
        canActivate: [AdminGuard],
        loadChildren: () =>
          import('../pages/subpage/dictionaryData/dictionaryData.module').then(
            (dictionaryData) => dictionaryData.DictionaryDataModule
          ),
        data: { animation: 'dictionaryData' },
      },
      {
        path: 'log',
        canActivate: [AdminGuard],
        loadChildren: () =>
          import('../pages/subpage/log/log.module').then(
            (log) => log.LogModule
          ),
        data: { animation: 'log' },
      },
      // 新增人：fgz 新增时间：2026-12-04 00:24
      // 新增内容：文章管理、评论管理路由（对应数据库已有 Article/Comment 表）。
      {
        path: 'article',
        loadChildren: () =>
          import('../pages/subpage/article/article.module').then(
            (article) => article.ArticleModule
          ),
        data: { animation: 'article' },
      },
      {
        path: 'comment',
        loadChildren: () =>
          import('../pages/subpage/comment/comment.module').then(
            (comment) => comment.CommentModule
          ),
        data: { animation: 'comment' },
      },
      // 新增人：fgz 新增时间：2026-12-04 11:30 新增内容：回收站路由
      {
        path: 'recycle',
        canActivate: [AdminGuard],
        loadChildren: () =>
          import('../pages/subpage/recycle/recycle.module').then(
            (recycle) => recycle.RecycleModule
          ),
        data: { animation: 'recycle' },
      },
      {
        path: 'permissions',
        canActivate: [AdminGuard],
        loadChildren: () =>
          import('../pages/subpage/permissions/permissions.module').then(
            (permissions) => permissions.PermissionsModule
          ),
        data: { animation: 'permissions' },
      },
      {
        path: 'personalInfo',
        loadChildren: () =>
          import('../pages/subpage/personalInfo/personalInfo.module').then(
            (personalInfo) => personalInfo.PersonalInfoModule
          ),
        data: { animation: 'personalInfo' },
      },
      {
        path: 'role',
        canActivate: [AdminGuard],
        loadChildren: () =>
          import('../pages/subpage/role/role.module').then(
            (role) => role.RoleModule
          ),
        data: { animation: 'role' },
      },
      {
        path: 'study',
        canActivate: [AdminGuard],
        loadChildren: () =>
          import('../pages/subpage/study/study.module').then(
            (study) => study.StudyModule
          ),
        data: { animation: 'study' },
      },
      {
        path: 'userManage',
        canActivate: [AdminGuard],
        loadChildren: () =>
          import('../pages/subpage/userManage/userManage.module').then(
            (userManage) => userManage.UserManageModule
          ),
        data: { animation: 'userManage' },
      },
      { path: 'baerVideo', redirectTo: 'video', pathMatch: 'full' },
      {
        path: 'video',
        loadChildren: () =>
          import('../pages/subpage/video/video.module').then(
            (video) => video.VideoModule
          ),
        data: { animation: 'video' },
      },
      {
        path: 'aiSetting',
        canActivate: [AdminGuard],
        loadChildren: () =>
          import('../pages/subpage/aiSetting/aiSetting.module').then(
            (aiSetting) => aiSetting.AiSettingModule
          ),
        data: { animation: 'aiSetting' },
      },
      {
        path: 'analytics',
        canActivate: [AdminGuard],
        loadChildren: () =>
          import('../pages/subpage/analytics/analytics.module').then(
            (analytics) => analytics.AnalyticsModule
          ),
        data: { animation: 'analytics' },
      },
      {
        path: 'dataLab',
        canActivate: [AdminGuard],
        loadChildren: () =>
          import('../pages/subpage/dataLab/dataLab.module').then(
            (dataLab) => dataLab.DataLabModule
          ),
        data: { animation: 'dataLab' },
      },
      {
        path: 'demo',
        canActivate: [AdminGuard],
        loadChildren: () =>
          import('../pages/subpage/demo/demo.module').then(
            (demo) => demo.DemoModule
          ),
        data: { animation: 'demo' },
      },
      {
        path: 'test',
        loadChildren: () =>
          import('../pages/subpage/test/test.module').then(
            (test) => test.TestModule
          ),
        data: { animation: 'test' },
      },
    ],
  },
  {
    path: '**',
    component: NotFoundComponent,
    pathMatch: 'full',
  },
];

@NgModule({
  imports: [
    BrowserModule,
    BrowserAnimationsModule,
    RouterModule.forRoot(routes),
  ],
  exports: [RouterModule],
})
export class AppRoutingModule {}
