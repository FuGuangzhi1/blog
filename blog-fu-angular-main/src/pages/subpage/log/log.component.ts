import { Component, OnInit, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { CacheService } from 'src/shared/services/cache.service';
import { JSONToLinqService } from 'src/shared/services/jSONToLinq.service';
import { LogService } from 'src/shared/services/log.service';
import { DictionaryItem, LogRow, STRING_EMPTY } from 'src/shared/utils/entities';
import { GlobalConfigService } from 'src/shared/services/global-config.service';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzIconDirective } from 'ng-zorro-antd/icon';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzSelectComponent, NzOptionComponent } from 'ng-zorro-antd/select';
import { FormsModule } from '@angular/forms';
import { NgFor, NgIf, DatePipe } from '@angular/common';
import { NzInputDirective } from 'ng-zorro-antd/input';
import { NzDatePickerComponent } from 'ng-zorro-antd/date-picker';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzWaveDirective } from 'ng-zorro-antd/core/wave';
import { NzTagComponent } from 'ng-zorro-antd/tag';
import { NzTableComponent, NzTheadComponent, NzTrDirective, NzTableCellDirective, NzThMeasureDirective, NzTbodyComponent } from 'ng-zorro-antd/table';
import { NzPaginationComponent } from 'ng-zorro-antd/pagination';
import { TranslatePipe } from '../../../shared/i18n/translate.pipe';
import { I18nService } from 'src/shared/i18n/i18n.service';

// 修改人：fgz
// 修改时间：2026-12-04 13:40
// 修改内容：@xmagic/nzx-antd 仅支持 Angular 17，升级 Angular 21 前改为原生 nz-table，
//           保留原有的条件查询、分页与条件查看功能。
@Component({
    selector: 'app-log',
    templateUrl: './log.component.html',
    styleUrls: ['./log.component.less'],
    imports: [
        ɵNzTransitionPatchDirective,
        NzIconDirective,
        NzSpaceCompactItemDirective,
        NzSelectComponent,
        FormsModule,
        NgFor,
        NzOptionComponent,
        NgIf,
        NzInputDirective,
        NzDatePickerComponent,
        NzButtonComponent,
        NzWaveDirective,
        NzTagComponent,
        NzTableComponent,
        NzTheadComponent,
        NzTrDirective,
        NzTableCellDirective,
        NzThMeasureDirective,
        NzTbodyComponent,
        NzPaginationComponent,
        DatePipe,
        TranslatePipe,
    ],
})
export class LogComponent implements OnInit {
  // 修改人：fgz 修改时间：2026-12-05 17:58
  // 修改内容：字典、表格行与筛选条件补齐显式类型，消除 any[] 警告。
  public dictionaries: DictionaryItem[] = [];
  protected logSecice = inject(LogService);
  protected jSONToLinqService = inject(JSONToLinqService);
  protected cacheService = inject(CacheService);
  protected globalConfig = inject(GlobalConfigService);
  // 新增人：fgz 新增时间：2026-12-08 13:30 新增内容：重复筛选条件提示按当前语言显示。
  private readonly i18n = inject(I18nService);
  public dataTable: LogRow[] = [];
  public keyWhereType: string = STRING_EMPTY;
  public keyWhere: string = STRING_EMPTY;
  public total: number = 0;
  public isLoading: boolean = true;
  public value?: string;
  public type: string = 'text';
  public whereFormat: Array<{
    keyText?: string;
    operator?: string;
    value: string;
    type: 'AND' | 'OR';
  }> = [];

  public ngOnInit(): void {
    this.logSecice.where.pageSize = this.globalConfig.config().pageSize;
    const { dictionaries } = this.cacheService;
    const logType = dictionaries.find((x) => x.value == '日志类型');
    this.dictionaries = logType
      ? dictionaries.filter((x) => x.parentID == logType.id)
      : [];
    this.loadData();
  }

  public tableRefresh(): void {
    this.loadData();
  }

  public getTypeName(typeID: string): string {
    return this.dictionaries.find((x) => x.id == typeID)?.value ?? '-';
  }

  // 新增人：fgz
  // 新增时间：2026-12-04 17:15
  // 新增内容：日志类型标签颜色与筛选条件标签操作，替代原来突兀的“条件查看”浮层。
  public getTypeColor(typeID: string): string {
    const name = this.getTypeName(typeID);
    if (name.includes('错误') || name.includes('异常')) {
      return 'error';
    }
    if (name.includes('警告') || name.includes('告警')) {
      return 'warning';
    }
    if (name.includes('提示') || name.includes('信息')) {
      return 'processing';
    }
    return 'default';
  }

  public removeWhere(index: number): void {
    this.whereFormat.splice(index, 1);
    this.logSecice.queryEntities.splice(index, 1);
  }

  public clearWhere(): void {
    this.whereFormat = [];
    this.logSecice.queryEntities = [];
  }

  public onPageIndexChange(page: number): void {
    this.logSecice.where.currentPage = page;
    this.tableRefresh();
  }

  public onPageSizeChange(size: number): void {
    this.logSecice.where.pageSize = size;
    this.logSecice.where.currentPage = 1;
    this.tableRefresh();
  }

  private loadData = (): void => {
    this.isLoading = true;
    this.logSecice
      .loadTableData()
      .pipe(
        finalize(() => {
          this.isLoading = false;
        })
      )
      .subscribe(({ data: dataTable, total }) => {
        Object.assign(this, { dataTable, total });
      });
  };

  public addWhere = (type: 'AND' | 'OR') => {
    const { value, keyWhere, keyWhereType, whereFormat } = this;
    if (!value || !keyWhere || !keyWhereType) return;

    const { fieldAndDescribe, queryEntities } = this.logSecice;
    const { whereSelectData } = this.jSONToLinqService;

    const hasFilterCondition =
      (type === 'AND' &&
        queryEntities.some(
          (x) => x.key === keyWhere && ['Equals'].includes(x.operator)
        )) ||
      queryEntities.some(
        (x) => x.key === keyWhere && ['NotEqual'].includes(x.operator)
      );

    if (hasFilterCondition) {
      alert(this.i18n.t('log.addWhereExists'));
      return;
    }

    whereFormat.push({
      keyText: fieldAndDescribe.find((f) => f.id == keyWhere)?.value,
      operator: whereSelectData.find((f) => f.id == keyWhereType)?.value,
      value,
      type,
    });
    queryEntities.push({
      key: keyWhere,
      value,
      operator: keyWhereType,
      logicalOperator: type,
    });
  };
}
