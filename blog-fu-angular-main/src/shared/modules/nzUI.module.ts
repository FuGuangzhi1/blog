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
// 修改人：fgz 修改时间：2026-12-04 13:44
// 修改内容：@xmagic/nzx-antd 不支持 Angular 21，日志页已改用原生 nz-table，移除 NzxTableModule。
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
// 新增人：fgz
// 新增时间：2026-12-04 11:22
// 新增内容：仪表盘、图库、权限与聊天页面用到的卡片/栅格/统计/列表/标签等组件。
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzStatisticModule } from 'ng-zorro-antd/statistic';
import { NzListModule } from 'ng-zorro-antd/list';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzGridModule } from 'ng-zorro-antd/grid';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzBadgeModule } from 'ng-zorro-antd/badge';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
// 新增人：fgz 新增时间：2026-12-05 09:40
// 新增内容：AI 设置页与数据洞察页需要的提示/进度组件。
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzProgressModule } from 'ng-zorro-antd/progress';
@NgModule({
  exports: [
    NzAlertModule,
    NzProgressModule,
    NzInputNumberModule,
    NzCardModule,
    NzStatisticModule,
    NzListModule,
    NzTagModule,
    NzGridModule,
    NzEmptyModule,
    NzBadgeModule,
    NzTooltipModule,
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
    NzFormModule,
    NzDrawerModule,
    NzSwitchModule,
    NzSpinModule,
    NzTreeModule,
  ],
  declarations: [],
  providers: [],
})
export class NzUIModule {}
