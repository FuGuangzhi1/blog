import { bootstrapApplication } from '@angular/platform-browser';


import { LocationStrategy, HashLocationStrategy } from '@angular/common';
import { provideRouter, TitleStrategy } from '@angular/router';
import { AppTitleStrategy } from './app/app-title.strategy';
import { NZ_I18N, zh_CN } from 'ng-zorro-antd/i18n';
import { NZ_CONFIG, NzConfig } from 'ng-zorro-antd/core/config';
import { HTTP_INTERCEPTORS, provideHttpClient, withInterceptorsFromDi } from '@angular/common/http';
import { Interceptor } from 'src/shared/utils/baseService';
import { provideAppInitializer, inject } from '@angular/core';
import { GlobalConfigService } from 'src/shared/services/global-config.service';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { routes } from './app/app.routes';
import { AppComponent } from './app/app.component';

const trigger: NzConfig = {
  theme: { primaryColor: '#1565c0' },
};



// 修改人：fgz
// 修改时间：2026-12-04 13:50
// 修改内容：Angular 21 使用 platformBrowser 启动应用，项目已移除 SSR。
// 修改人：fgz
// 修改时间：2026-12-08 11:55
// 修改内容：standalone 迁移后改用 bootstrapApplication + provideRouter/provideAnimations，
//           不再通过 AppModule/AppRoutingModule 引导。
bootstrapApplication(AppComponent, {
    providers: [
        provideRouter(routes),
        // 修改人：fgz 修改时间：2026-12-10 17:44 修改内容：provideAnimations 在 Angular 20.2+ 已废弃，改用异步提供者。
        provideAnimationsAsync(),
        { provide: LocationStrategy, useClass: HashLocationStrategy },
        { provide: TitleStrategy, useClass: AppTitleStrategy },
        { provide: NZ_I18N, useValue: zh_CN },
        { provide: NZ_CONFIG, useValue: trigger },
        { provide: HTTP_INTERCEPTORS, useClass: Interceptor, multi: true },
        provideHttpClient(withInterceptorsFromDi()),
        // 新增人：fgz 新增时间：2026-12-04 14:34 新增内容：启动时应用本地保存的主题/布局/语言等全局配置。
        provideAppInitializer(() => inject(GlobalConfigService).init()),
    ]
})
  .catch((err) => console.error(err));
