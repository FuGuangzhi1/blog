import { NgModule } from '@angular/core';
import { LayoutComponent } from './layout.component';
import { CoreModule } from 'src/shared/modules/core.module';
// 修改人：fgz 修改时间：2026-12-07 12:14 修改内容：后台外壳改用窄模块 NzShellModule，功能页继续使用完整 NzUIModule。
import { NzShellModule } from 'src/shared/modules/nzShell.module';
import { LoadingComponent } from '../commpots/loading/loading.component';
import { GlobalConfigComponent } from 'src/shared/components/global-config/global-config.component';
import { AiAssistantComponent } from 'src/shared/components/ai-assistant/ai-assistant.component';

// 修改人：fgz
// 修改时间：2026-12-04 14:26
// 修改内容：注册全局配置抽屉组件，供布局顶栏打开。
@NgModule({
  imports: [CoreModule, NzShellModule],
  declarations: [LoadingComponent, LayoutComponent, GlobalConfigComponent, AiAssistantComponent],
})
export class LayoutModule {}
