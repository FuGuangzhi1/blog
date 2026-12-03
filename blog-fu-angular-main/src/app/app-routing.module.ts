import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { Routes, RouterModule } from '@angular/router';
import { NotFoundComponent } from 'src/pages/commpots/notFound/notFound.component';
import { IndexComponent } from 'src/pages/index/index.component';
import { LayoutComponent } from 'src/pages/layout/layout.component';
import { LoginGuard } from 'src/shared/uilts/loginGuard';

const routes: Routes = [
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
      {
        path: 'chat',
        loadChildren: () =>
          import('../pages/subpage/chat/chat.module').then(
            (chat) => chat.ChatModule
          ),
        data: { animation: 'chat' },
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
        loadChildren: () =>
          import('../pages/subpage/dictionaryData/dictionaryData.module').then(
            (dictionaryData) => dictionaryData.DictionaryDataModule
          ),
        data: { animation: 'dictionaryData' },
      },
      {
        path: 'log',
        loadChildren: () =>
          import('../pages/subpage/log/log.module').then(
            (log) => log.LogModule
          ),
        data: { animation: 'log' },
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
        path: 'permissions',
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
        loadChildren: () =>
          import('../pages/subpage/role/role.module').then(
            (role) => role.RoleModule
          ),
        data: { animation: 'role' },
      },
      {
        path: 'study',
        loadChildren: () =>
          import('../pages/subpage/study/study.module').then(
            (study) => study.StudyModule
          ),
        data: { animation: 'study' },
      },
      {
        path: 'userManage',
        loadChildren: () =>
          import('../pages/subpage/userManage/userManage.module').then(
            (userManage) => userManage.UserManageModule
          ),
        data: { animation: 'userManage' },
      },
      {
        path: 'baerVideo',
        loadChildren: () =>
          import('../pages/subpage/video/video.module').then(
            (baerVideo) => baerVideo.VideoModule
          ),
        data: { animation: 'baerVideo' },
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
