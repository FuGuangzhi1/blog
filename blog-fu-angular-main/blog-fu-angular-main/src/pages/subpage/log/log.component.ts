import { Component, OnInit, inject } from '@angular/core';
import { NzxColumn, NzxTableComponent, PageInfo } from '@xmagic/nzx-antd/table';
import { finalize } from 'rxjs';
import { CacheService } from 'src/shared/services/cache.service';
import { JSONToLinqService } from 'src/shared/services/jSONToLinq.service';
import { LogService } from 'src/shared/services/log.service';
import { ResponseResult, STRING_EMPTY } from 'src/shared/uilts/entities';

@Component({
  selector: 'app-log',
  templateUrl: './log.component.html',
  styleUrls: ['./log.component.less'],
})
export class LogComponent implements OnInit {
  public scrollValue: any = { y: 0, x: 0 };
  public dictionaries: any[] = []; //字典数据
  public cols: NzxColumn<any>[] = [
    {
      thAlign: 'center',
      tdAlign: 'center',
      nzShowCheckbox: true,
      nzShowCheckAll: true,
    },
    {
      thAlign: 'center',
      tdAlign: 'center',
      isIndex: true,
    },
    {
      thAlign: 'center',
      tdAlign: 'center',
      name: 'diaryRecordType',
      nzWidth: '180px',
      thText: '类型',
      format: (_, { diaryRecordTypeID }) =>
        this.dictionaries.find((x) => x.id == diaryRecordTypeID).value,
    },
    {
      thAlign: 'center',
      tdAlign: 'center',
      name: 'content',
      thText: '内容',
    },
    {
      thAlign: 'center',
      tdAlign: 'center',
      nzWidth: '180px',
      name: 'id',
      thText: '最后修改时间',
      format: (_, { createTime, updateTime }) => updateTime ?? createTime,
    },
  ];
  protected isVisible: boolean = false;
  protected logSecice = inject(LogService);
  protected jSONToLinqService = inject(JSONToLinqService);
  protected cacheService = inject(CacheService);
  public dataTable: any[] = []; //表格数据
  public keyWhereType: string = STRING_EMPTY;
  public keyWhere: string = STRING_EMPTY;

  public total: number = 0;
  public isLoading: boolean = true;
  public selectValue: number | string = STRING_EMPTY;
  public value?: string;
  public type: string = 'text'; //text| date | select

  public whereFormat: any[] = [];

  ngOnInit() {
    const { dictionaries } = this.cacheService;
    const { id } = dictionaries.find((x) => x.value == '日志类型');
    this.dictionaries = dictionaries.filter((x) => x.parentID == id);
    console.log(this.dictionaries);
    this.dataTable && this.dataTable.length == 0 && this.loadData();

    const container = document.querySelector('body') as HTMLBodyElement;
    const top = document.querySelector('.top') as HTMLBodyElement;
    const bottom = document.querySelector('.bottom') as HTMLBodyElement;
    this.scrollValue.y =
      container.clientHeight -
      top.offsetHeight -
      bottom.offsetHeight -
      330 +
      'px';
    this.scrollValue.x = container.offsetWidth - 12 + 'px';
  }
  tableRefresh(table: NzxTableComponent) {
    console.log(table.nzxColumns);
    this.loadData();
  }

  private loadData = () => {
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
      alert('已经存在筛选条件，多个用逗号隔开');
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
  public lookWhere = (): void => {
    this.isVisible = !this.isVisible;
  };
  public whereChange = (element: string, data: any) => {
    console.log({ data, element });
  };
}
