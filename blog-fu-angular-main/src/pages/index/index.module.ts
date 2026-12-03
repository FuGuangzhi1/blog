import { NgModule } from '@angular/core';
import { IndexComponent } from './index.component';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { CoreModule } from 'src/shared/modules/core.module';

@NgModule({
  imports: [
    NzUIModule,
    CoreModule
  ],
  declarations: [IndexComponent]
})
export class IndexModule { }
