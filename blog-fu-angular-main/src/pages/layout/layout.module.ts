import { NgModule } from '@angular/core';
import { LayoutComponent } from './layout.component';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { LoadingComponent } from '../commpots/loading/loading.component';
import { GlobalConfigComponent } from 'src/shared/components/global-config/global-config.component';
import { AiAssistantComponent } from 'src/shared/components/ai-assistant/ai-assistant.component';

// 修改人：fgz
// 修改时间：2026-12-04 14:26
// 修改内容：注册全局配置抽屉组件，供布局顶栏打开。
@NgModule({
  imports: [CoreModule, NzUIModule],
  declarations: [LoadingComponent, LayoutComponent, GlobalConfigComponent, AiAssistantComponent],
})
export class LayoutModule {}
