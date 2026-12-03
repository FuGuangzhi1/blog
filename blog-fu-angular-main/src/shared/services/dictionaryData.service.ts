import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { NzMessageService } from 'ng-zorro-antd/message';
import { copyText, formatData, verifyTheDisplay } from 'src/shared/uilts';
import {
  GUID_EMPTY,
  ResponseResult,
  SelectData,
  STRING_EMPTY,
} from 'src/shared/uilts/entities';
import {
  isLoadingAndError,
  isLoadingAndMessageAndError,
} from 'src/shared/uilts/httpContextToken';
import { MyValidators } from 'src/shared/uilts/myValidators';
import { Observable, map } from 'rxjs';
@Injectable({
  providedIn: 'root',
})
export class DictionaryDataService {
  public autoTips: Record<string, Record<string, string>> = {
    'zh-cn': {
      required: '必填项',
      checkNumber: '必须为数字',
    },
    en: {
      required: 'Input is required',
    },
    default: {
      email: '邮箱格式不正确/The input is not valid email',
    },
  };
  public form!: FormGroup;
  public searchValue = STRING_EMPTY;
  public data: Array<any> = [];
  public keys: Array<string> = [];
  public constructor(
    private formBuilder: FormBuilder,
    private http: HttpClient,
    private message: NzMessageService
  ) {
    this.form = this.formBuilder.group({
      id: [GUID_EMPTY],
      parentName: [],
      parentID: [null],
      value: [null, Validators.required],
      sort: [0, [Validators.required, MyValidators.checkNumber]],
    });
    this.form?.get('parentName')?.disable();
  }

  public initData = (): void => {
    this.http
      .get<ResponseResult<any>>(
        'dataDictionary/queryAllDataDictionaryNZTreeView',
        { ...isLoadingAndError }
      )
      .pipe(map(formatData))
      .subscribe((data) => {
        this.data = data;
      });
    this.form.reset({ id: GUID_EMPTY, sort: 0 });
  };
  public deleteData = (key: string): void => {
    this.http
      .delete(`dataDictionary/remove?id=${key}`, {
        ...isLoadingAndMessageAndError,
      })
      .subscribe(this.initData);
  };
  public submitForm = (): void => {
    if (this.form.valid) {
      const data = this.form.value;
      const method = data.id !== GUID_EMPTY ? 'put' : 'post';
      const url =
        data.id !== GUID_EMPTY ? 'dataDictionary/edit' : 'dataDictionary/add';
      const options = { body: data, ...isLoadingAndMessageAndError };
      this.http.request(method, url, options).subscribe(this.initData);
    } else {
      verifyTheDisplay(this.form);
    }
  };
  public resetForm = (mouseEvent: MouseEvent): void => {
    mouseEvent.preventDefault();
    this.form.reset({ sort: 0 });
  };
  public editData = ({
    origin,
    parentNode,
  }: {
    origin: any;
    parentNode: any;
  }): void =>
    parentNode
      ? this.form.patchValue({
          id: origin.key,
          parentName: parentNode.title,
          parentID: parentNode.key,
          value: origin.title,
          sort: origin['sort'],
        })
      : this.form.patchValue({
          id: origin.key,
          parentName: null,
          parentID: null,
          value: origin.title,
          sort: origin['sort'],
        });
  public addData = (node: any): void =>
    this.form.patchValue({
      id: GUID_EMPTY,
      parentName: node.title,
      parentID: node.key,
      value: null,
      sort: node['sort'],
    });
  public selectData = (key: string): void => {
    if (this.keys.some((x) => x == key))
      this.keys = this.keys.filter((x) => x != key);
    else this.keys.push(key);
  };
  public batchDeleteData = (): void => {
    if (this.keys.length == 0) {
      this.message.warning('请选择需要删除的数据');
      return;
    }
    this.http
      .delete(`DataDictionary/RemoveRange`, {
        body: this.keys,
        ...isLoadingAndMessageAndError,
      })
      .subscribe(this.initData);
  };
  public checkedData = (data: any): void => {
    this.keys = [];
    Array.from(data.checkedKeys || []).forEach((data: any) => {
      this.addKey(data.origin);
    });
  };
  public copyID = (data: any): void => {
    copyText(data.node.key);
    this.message.success('复制ID成功');
  };
  public queryDataDictionaryFindIDByName = (
    name: string
  ): Observable<ResponseResult<{ id: string }>> =>
    this.http.get<ResponseResult<{ id: string }>>(
      `dataDictionary/queryDataDictionaryFindIDByName?name=${name}`
    );

  public queryDataDictionaryByParentID = (
    id: string
  ): Observable<ResponseResult<SelectData[]>> =>
    this.http.get<ResponseResult<SelectData[]>>(
      `dataDictionary/queryDataDictionaryByParentID?id=${id}`
    );

  private addKey = (origin: any) => {
    if (this.keys.some((x) => x == origin.key)) return;
    this.keys.push(origin.key);
    if (origin.children && origin.children.length > 0) {
      origin.children.forEach((x: any) => {
        this.addKey(x);
      });
    }
  };
}
