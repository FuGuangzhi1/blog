import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map } from 'rxjs';
import {
  LogRow,
  QueryEntity,
  ResponseResult,
  SelectData,
  Where,
} from '../uilts/entities';
import { isError } from '../uilts/httpContextToken';
import { formatData } from '../uilts';

@Injectable({
  providedIn: 'root',
})
export class LogService {
  private http = inject(HttpClient);
  public queryEntities: QueryEntity[] = []; //查询条件
  public where: Where = {
    currentPage: 1,
    pageSize: 30,
    OrderByName: '',
    SelectName: '',
  };
  public fieldAndDescribe: SelectData[] = [];
  public constructor() {
    this.getFieldAndDescribe();
  }
  public getFieldAndDescribe() {
    this.http
      .get<ResponseResult<SelectData[]>>('diaryRecord/getFieldAndDescribe')
      .pipe(map(formatData))
      .subscribe((data) => {
        this.fieldAndDescribe = data;
      });
  }

  public loadTableData() {
    // 修改人：fgz 修改时间：2026-12-05 17:57
    // 修改内容：移除调试用 console.log，并把响应类型收敛为 ResponseResult<LogRow[]>。
    return this.http.get<ResponseResult<LogRow[]>>('diaryRecord/Query', {
      params: {
        jsonWhere: JSON.stringify({
          queryEntities: this.queryEntities,
          where: this.where,
        }),
        // diaryRecordTypeID: this.selectValue,
      },
      ...isError,
    });
  }
}
