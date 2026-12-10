import { Injectable, inject } from '@angular/core';
import { DictionaryItem, ResponseResult } from '../utils/entities';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs';
import { isError } from '../utils/httpContextToken';
import { formatData } from '../utils';

@Injectable({
  providedIn: 'root',
})
export class CacheService {
  private http = inject(HttpClient)
  // 修改人：fgz 修改时间：2026-12-05 17:56
  // 修改内容：字典数组由 any[] 改为 DictionaryItem[]，与后端 Home/getDataDictionary 的返回结构一致。
  public dictionaries: DictionaryItem[] = [];
  constructor() {
    this.initDictionarie();
  }
  public initDictionarie = (): void => {
    // 修改人：fgz
    // 修改时间：2026-12-03 21:32
    // 修改内容：字典管理接口已收紧到“主角”角色，前端初始化改用登录即可访问的 Home/getDataDictionary。
    // 修改人：fgz
    // 修改时间：2026-12-04 17:45
    // 修改内容：补充错误回调。字典加载失败时保持空数组并结束，不再抛出未处理异常，
    //           内容区也不再因为字典为空而整体不渲染。
    this.http
      .get<ResponseResult<DictionaryItem[]>>('home/getDataDictionary', { ...isError })
      .pipe(map(formatData))
      .subscribe({
        next: (data) => (this.dictionaries = data ?? []),
        error: () => (this.dictionaries = []),
      });
  };

}
