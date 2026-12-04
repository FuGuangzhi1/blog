import { platformBrowser } from '@angular/platform-browser';

import { AppModule } from './app/app.module';

// 修改人：fgz
// 修改时间：2026-12-04 13:50
// 修改内容：Angular 21 使用 platformBrowser 启动 NgModule 应用，
//           同时项目已移除 SSR，不再需要 platformBrowserDynamic 与 enableProdMode。
platformBrowser()
  .bootstrapModule(AppModule)
  .catch((err) => console.error(err));
