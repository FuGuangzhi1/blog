import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map } from 'rxjs';
import {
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
    console.log(this.queryEntities);
    return this.http.get<ResponseResult<any>>('diaryRecord/Query', {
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
