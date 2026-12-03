import { NgModule } from '@angular/core';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzLayoutModule } from 'ng-zorro-antd/layout';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzBreadCrumbModule } from 'ng-zorro-antd/breadcrumb';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzPaginationModule } from 'ng-zorro-antd/pagination';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzDropDownModule } from 'ng-zorro-antd/dropdown';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzAvatarModule } from 'ng-zorro-antd/avatar';
import { NzDrawerModule } from 'ng-zorro-antd/drawer';
import { NzMessageModule } from 'ng-zorro-antd/message';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzUploadModule } from 'ng-zorro-antd/upload';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzTreeModule } from 'ng-zorro-antd/tree';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTimePickerModule } from 'ng-zorro-antd/time-picker';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzResizableModule } from 'ng-zorro-antd/resizable';
import { NzPopoverModule } from 'ng-zorro-antd/popover';
import { NzxTableModule } from '@xmagic/nzx-antd/table';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
@NgModule({
  exports: [
    NzToolTipModule,
    NzPopoverModule,
    NzResizableModule,
    NzDatePickerModule,
    NzTimePickerModule,
    NzSelectModule,
    NzTabsModule,
    NzDividerModule,
    NzPopconfirmModule,
    NzCheckboxModule,
    NzUploadModule,
    NzButtonModule,
    NzPaginationModule,
    NzLayoutModule,
    NzMenuModule,
    NzBreadCrumbModule,
    NzIconModule,
    NzInputModule,
    NzTableModule,
    NzDropDownModule,
    NzModalModule,
    NzAvatarModule,
    NzMessageModule,
    NzFormModule,
    NzDrawerModule,
    NzSwitchModule,
    NzSpinModule,
    NzTreeModule,
    NzxTableModule,
  ],
  declarations: [],
  providers: [],
})
export class NzUIModule {}
