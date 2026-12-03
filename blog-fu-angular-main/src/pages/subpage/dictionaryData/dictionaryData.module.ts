import { NgModule } from '@angular/core';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { DictionaryDataComponent } from './dictionaryData.component';
import { DictionaryDataRoutes } from './dictionaryData.routing';
@NgModule({
  imports: [
    DictionaryDataRoutes,
    CoreModule,
    NzUIModule
  ],
  declarations: [DictionaryDataComponent]
})
export class DictionaryDataModule { }
