import { Injectable, inject } from '@angular/core';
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
  NzFormatEmitEvent,
  NzTreeNode,
  NzTreeNodeOptions,
} from 'ng-zorro-antd/tree';
import {
  isLoadingAndError,
  isLoadingAndMessageAndError,
} from 'src/shared/uilts/httpContextToken';
import { MyValidators } from 'src/shared/uilts/myValidators';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { Observable, map } from 'rxjs';
@Injectable({
  providedIn: 'root',
})
export class DictionaryDataService {
  // 修改人：fgz 修改时间：2026-12-08 13:30
  // 修改内容：校验提示原来写死中英文，改为按当前界面语言返回。
  public get autoTips(): Record<string, Record<string, string>> {
    return {
      default: {
        required: this.i18n.t('dictionary.required'),
        checkNumber: this.i18n.t('dictionary.number'),
        email: this.i18n.t('dictionary.email'),
      },
    };
  }
  private readonly i18n = inject(I18nService);
  public form!: FormGroup;
  public searchValue = STRING_EMPTY;
  // 修改人：fgz 修改时间：2026-12-05 17:51
  // 修改内容：nz-tree 的数据源与事件参数改用 ng-zorro 官方类型，既去掉 any 又满足 strictTemplates。
  public data: Array<NzTreeNodeOptions> = [];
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
      .get<ResponseResult<NzTreeNodeOptions[]>>(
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
    origin: NzTreeNodeOptions;
    parentNode: NzTreeNode | NzTreeNodeOptions | null;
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
  public addData = (node: NzTreeNodeOptions): void =>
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
      this.message.warning(this.i18n.t('dictionary.selectToDelete'));
      return;
    }
    this.http
      .delete(`DataDictionary/RemoveRange`, {
        body: this.keys,
        ...isLoadingAndMessageAndError,
      })
      .subscribe(this.initData);
  };
  // 修改人：fgz 修改时间：2026-12-05 17:51
  // 修改内容：nzCheckBoxChange 在模板里声明为 Event，实际运行时是带 checkedKeys 的事件对象，
  //           这里用交叉类型接住，避免退回 any。
  public checkedData = (data: Event & { checkedKeys?: NzTreeNode[] }): void => {
    this.keys = [];
    Array.from(data.checkedKeys || []).forEach((node) => {
      this.addKey(node.origin);
    });
  };
  public copyID = (data: NzFormatEmitEvent): void => {
    copyText(data.node?.key ?? '');
    this.message.success(this.i18n.t('dictionary.copySuccess'));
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

  private addKey = (origin: NzTreeNodeOptions) => {
    if (this.keys.some((x) => x == origin.key)) return;
    this.keys.push(origin.key);
    if (origin.children && origin.children.length > 0) {
      origin.children.forEach((x) => {
        this.addKey(x);
      });
    }
  };
}
