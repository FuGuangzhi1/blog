import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ResponseResult } from 'src/shared/uilts/entities';
import { debounceTime, finalize } from 'rxjs';
import { isError } from '../uilts/httpContextToken';
import { I18nService } from '../i18n/i18n.service';
@Injectable({
  providedIn: 'root',
})
export class RegisterService {
  // 新增人：fgz 新增时间：2026-12-08 13:30 新增内容：注册提示按当前界面语言显示。
  private readonly i18n = inject(I18nService);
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
        this.message.success(this.i18n.t('register.created').replace('{0}', data.account));
      });
  };
  public getCode = (email: string) => {
    const emailCheck =
      /^([A-Za-z0-9_.-])+@([A-Za-z0-9_.-])+\.([A-Za-z]{2,4})$/;
    if (email && emailCheck.test(email)) {
      this.http
        // 修改人：fgz 修改时间：2026-12-05 17:51
        // 修改内容：发送验证码接口不需要具体 data 类型，用 unknown 替代 any。
        .post<ResponseResult<unknown>>(
          `Account/SendEmailVerificationCode?email=${email}`,
          null
        )
        .pipe(debounceTime(2 * 1000))
        .subscribe(({ message }) => {
          this.message.success(message);
        });
    } else {
      this.message.warning(this.i18n.t('register.emailInvalid'));
    }
  };
}
