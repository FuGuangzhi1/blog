import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { ResponseResult, SelectData } from '../uilts/entities';
import { formatData } from '../uilts';

@Injectable({
  providedIn: 'root',
})
export class JSONToLinqService {
  private http = inject(HttpClient);
  public whereSelectData: SelectData[] = [];

  public sQLWhereSelectData() {
    this.http
      .get<ResponseResult<Array<SelectData>>>('JSONToLinq/GetSQLWhere')
      .pipe(map(formatData))
      .subscribe((data) => {
        this.whereSelectData = data;
      });
  }
  public constructor() {
    this.sQLWhereSelectData();
  }
}
