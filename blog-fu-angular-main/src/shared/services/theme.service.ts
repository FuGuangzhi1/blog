import { Injectable, inject } from '@angular/core';
import { GlobalConfigService } from './global-config.service';

// 修改人：fgz
// 修改时间：2026-12-04 14:36
// 修改内容：主题切换统一交给 GlobalConfigService，保留原 ThemeService 作为兼容入口。
@Injectable({
  providedIn: 'root',
})
export class ThemeService {
  private readonly globalConfig = inject(GlobalConfigService);

  public onChangeConfig = (color: string): void => {
    if (!color) {
      return;
    }
    this.globalConfig.update({ primaryColor: color });
  };
}
