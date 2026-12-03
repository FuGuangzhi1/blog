import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ResponseResult } from 'src/shared/uilts/entities';
import { debounceTime, finalize, map } from 'rxjs';
import { isError } from '../uilts/httpContextToken';
@Injectable({
  providedIn: 'root',
})
export class RegisterService {
  public isLoding: boolean = false;
  public constructor(
    private http: HttpClient,
    private message: NzMessageService
  ) {}

  public submitForm = (value: FormGroup): void => {
    this.isLoding = true;
    this.http
      .post<ResponseResult<{ account: string }>>('Account/Register', value, {
        ...isError,
      })
      .pipe(finalize(() => (this.isLoding = false)))
      .subscribe(({ data }) => {
        this.message.success(
          `获得账号：${data.account},亲，也可以用邮箱登录哦`
        );
      });
  };
  public getCode = (email: string) => {
    const emailCheck =
      /^([A-Za-z0-9_\-\.])+\@([A-Za-z0-9_\-\.])+\.([A-Za-z]{2,4})$/;
    if (email && emailCheck.test(email)) {
      this.http
        .post<ResponseResult<any>>(
          `Account/SendEmailVerificationCode?email=${email}`,
          null
        )
        .pipe(debounceTime(2 * 1000))
        .subscribe(({ message }) => {
          this.message.success(message);
        });
    } else {
      this.message.warning('请输入邮箱或者邮箱格式不正确');
    }
  };
}
