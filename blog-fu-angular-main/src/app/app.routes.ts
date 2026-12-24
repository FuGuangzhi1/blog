// 修改人：fgz
// 修改时间：2026-12-08 11:55
// 修改内容：Angular standalone 迁移后路由表不再依赖 NgModule，懒加载从 loadChildren 改为 loadComponent。
import { Routes } from '@angular/router';
import { NotFoundComponent } from 'src/pages/components/notFound/notFound.component';
import { IndexComponent } from 'src/pages/index/index.component';
import { LayoutComponent } from 'src/pages/layout/layout.component';
import { LoginGuard } from 'src/shared/utils/loginGuard';
import { AdminGuard } from 'src/shared/utils/adminGuard';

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
        loadComponent: () => import('../pages/subpage/welcome/welcome.component').then((welcome) => welcome.WelcomeComponent),
        data: { animation: 'welcome' },
      },
      // 修改人：fgz
      // 修改时间：2026-12-04 12:18
      // 修改内容：数据库菜单的 path 是 chatRoom / friendChat / picture / video，
      //           这里补齐对应路由；旧的 chat、baerVideo 保留重定向，避免已保存的 tab 失效。
      { path: 'chat', redirectTo: 'chatRoom', pathMatch: 'full' },
      {
        path: 'chatRoom',
        loadComponent: () => import('../pages/subpage/chatRoom/chatRoom.component').then((chatRoom) => chatRoom.ChatRoomComponent),
        data: { animation: 'chatRoom' },
      },
      {
        path: 'friendChat',
        loadComponent: () => import('../pages/subpage/friendChat/friendChat.component').then((friendChat) => friendChat.FriendChatComponent),
        data: { animation: 'friendChat' },
      },
      {
        path: 'picture',
        loadComponent: () => import('../pages/subpage/picture/picture.component').then((picture) => picture.PictureComponent),
        data: { animation: 'picture' },
      },
      {
        path: 'diary',
        loadComponent: () => import('../pages/subpage/diary/diary.component').then((diary) => diary.DiaryComponent),
        data: { animation: 'diary' },
      },
      {
        path: 'dictionaryData',
        canActivate: [AdminGuard],
        loadComponent: () => import('../pages/subpage/dictionaryData/dictionaryData.component').then((dictionaryData) => dictionaryData.DictionaryDataComponent),
        data: { animation: 'dictionaryData' },
      },
      {
        path: 'log',
        canActivate: [AdminGuard],
        loadComponent: () => import('../pages/subpage/log/log.component').then((log) => log.LogComponent),
        data: { animation: 'log' },
      },
      // 新增人：fgz 新增时间：2026-12-04 00:24
      // 新增内容：文章管理、评论管理路由（对应数据库已有 Article/Comment 表）。
      {
        path: 'article',
        loadComponent: () => import('../pages/subpage/article/article.component').then((article) => article.ArticleComponent),
        data: { animation: 'article' },
      },
      {
        path: 'comment',
        loadComponent: () => import('../pages/subpage/comment/comment.component').then((comment) => comment.CommentComponent),
        data: { animation: 'comment' },
      },
      // 新增人：fgz 新增时间：2026-12-04 11:30 新增内容：回收站路由
      {
        path: 'recycle',
        canActivate: [AdminGuard],
        loadComponent: () => import('../pages/subpage/recycle/recycle.component').then((recycle) => recycle.RecycleComponent),
        data: { animation: 'recycle' },
      },
      {
        path: 'permissions',
        canActivate: [AdminGuard],
        loadComponent: () => import('../pages/subpage/permissions/permissions.component').then((permissions) => permissions.PermissionsComponent),
        data: { animation: 'permissions' },
      },
      {
        path: 'personalInfo',
        loadComponent: () => import('../pages/subpage/personalInfo/personalInfo.component').then((personalInfo) => personalInfo.PersonalInfoComponent),
        data: { animation: 'personalInfo' },
      },
      {
        path: 'role',
        canActivate: [AdminGuard],
        loadComponent: () => import('../pages/subpage/role/role.component').then((role) => role.RoleComponent),
        data: { animation: 'role' },
      },
      {
        path: 'study',
        canActivate: [AdminGuard],
        loadComponent: () => import('../pages/subpage/study/study.component').then((study) => study.StudyComponent),
        data: { animation: 'study' },
      },
      {
        path: 'userManage',
        canActivate: [AdminGuard],
        loadComponent: () => import('../pages/subpage/userManage/userManage.component').then((userManage) => userManage.UserManageComponent),
        data: { animation: 'userManage' },
      },
      { path: 'baerVideo', redirectTo: 'video', pathMatch: 'full' },
      {
        path: 'video',
        loadComponent: () => import('../pages/subpage/video/video.component').then((video) => video.VideoComponent),
        data: { animation: 'video' },
      },
      {
        path: 'aiSetting',
        canActivate: [AdminGuard],
        loadComponent: () => import('../pages/subpage/aiSetting/aiSetting.component').then((aiSetting) => aiSetting.AiSettingComponent),
        data: { animation: 'aiSetting' },
      },
      {
        path: 'analytics',
        canActivate: [AdminGuard],
        loadComponent: () => import('../pages/subpage/analytics/analytics.component').then((analytics) => analytics.AnalyticsComponent),
        data: { animation: 'analytics' },
      },
      {
        path: 'dataLab',
        canActivate: [AdminGuard],
        loadComponent: () => import('../pages/subpage/dataLab/dataLab.component').then((dataLab) => dataLab.DataLabComponent),
        data: { animation: 'dataLab' },
      },
      {
        path: 'demo',
        canActivate: [AdminGuard],
        loadComponent: () => import('../pages/subpage/demo/demo.component').then((demo) => demo.DemoComponent),
        data: { animation: 'demo' },
      },
      // 新增人：fgz
      // 新增时间：2026-12-21 18:20
      // 新增内容：标签管理与友链管理后台页面路由。
      {
        path: 'tag',
        canActivate: [AdminGuard],
        loadComponent: () => import('../pages/subpage/tag/tag.component').then((tag) => tag.TagComponent),
        data: { animation: 'tag' },
      },
      {
        path: 'friendLink',
        canActivate: [AdminGuard],
        loadComponent: () => import('../pages/subpage/friendLink/friendLink.component').then((friendLink) => friendLink.FriendLinkComponent),
        data: { animation: 'friendLink' },
      },
      // 新增人：fgz
      // 新增时间：2026-12-24 11:00
      // 新增内容：系统状态监控后台页面路由。
      {
        path: 'systemStatus',
        canActivate: [AdminGuard],
        loadComponent: () => import('../pages/subpage/systemStatus/systemStatus.component').then((status) => status.SystemStatusComponent),
        data: { animation: 'systemStatus' },
      },
      {
        path: 'test',
        loadComponent: () => import('../pages/subpage/test/test.component').then((test) => test.TestComponent),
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

