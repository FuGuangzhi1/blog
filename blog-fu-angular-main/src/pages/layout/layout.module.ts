import { NgModule } from '@angular/core';
import { LayoutComponent } from './layout.component';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { LoadingComponent } from '../commpots/loading/loading.component';

@NgModule({
  imports: [
    CoreModule,
    NzUIModule,
  ],
  declarations: [
    LoadingComponent,
    LayoutComponent
  ]
})
export class LayoutModule { }
