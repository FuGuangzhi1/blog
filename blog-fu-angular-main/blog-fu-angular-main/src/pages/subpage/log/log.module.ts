import { NgModule } from '@angular/core';
import { MyTableComponent } from 'src/pages/commpots/tables/my-table/my-table.component';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { LogComponent } from './log.component';
import { LogRoutes } from './log.routing';
@NgModule({
  imports: [LogRoutes, NzUIModule, CoreModule],
  declarations: [LogComponent, MyTableComponent],
})
export class LogModule {}
