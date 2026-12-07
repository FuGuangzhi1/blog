import { NgModule, inject, provideAppInitializer } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { TitleStrategy } from '@angular/router';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { AppTitleStrategy } from './app-title.strategy';
import {
  HashLocationStrategy,
  LocationStrategy,
  registerLocaleData,
} from '@angular/common';
import { NZ_I18N } from 'ng-zorro-antd/i18n';
import { zh_CN } from 'ng-zorro-antd/i18n';
import zh from '@angular/common/locales/zh';
import {
  HTTP_INTERCEPTORS,
  provideHttpClient,
  withInterceptorsFromDi,
} from '@angular/common/http';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { NZ_CONFIG, NzConfig } from 'ng-zorro-antd/core/config';
import { Interceptor } from 'src/shared/uilts/baseService';
import { LayoutModule } from 'src/pages/layout/layout.module';
import { IndexModule } from 'src/pages/index/index.module';
import { GlobalConfigService } from 'src/shared/services/global-config.service';

registerLocaleData(zh);
const trigger: NzConfig = {
  theme: { primaryColor: '#1e88e5' },
};

// 修改人：fgz
// 修改时间：2026-12-04 13:52
// 修改内容：
//   1) Angular 21 改用 provideHttpClient(withInterceptorsFromDi())，不再导入 HttpClientModule；
//   2) 移除已废弃的 provideClientHydration 与 @tinkoff/ng-event-plugins（.Stop 已改为 stopPropagation）；
//   3) 主题色仍保留默认 NZ_CONFIG，运行时由 GlobalConfigService 覆盖。
@NgModule({
  declarations: [AppComponent],
  imports: [
    BrowserModule,
    BrowserAnimationsModule,
    LayoutModule,
    IndexModule,
    AppRoutingModule,
  ],
  providers: [
    { provide: LocationStrategy, useClass: HashLocationStrategy },
    { provide: TitleStrategy, useClass: AppTitleStrategy },
    { provide: NZ_I18N, useValue: zh_CN },
    { provide: NZ_CONFIG, useValue: trigger },
    { provide: HTTP_INTERCEPTORS, useClass: Interceptor, multi: true },
    provideHttpClient(withInterceptorsFromDi()),
    // 新增人：fgz 新增时间：2026-12-04 14:34 新增内容：启动时应用本地保存的主题/布局/语言等全局配置。
    provideAppInitializer(() => inject(GlobalConfigService).init()),
  ],
  bootstrap: [AppComponent],
})
export class AppModule {}
