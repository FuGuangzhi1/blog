import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import {
  FormBuilder,
  FormControl,
  FormGroup,
  Validators,
} from '@angular/forms';
import { LoginService } from 'src/shared/services/login.service';
import { RegisterService } from 'src/shared/services/register.service';
import { get } from 'src/shared/uilts/localStorage';
import { MyValidators } from 'src/shared/uilts/myValidators';

@Component({
  standalone: false,
  selector: 'app-index',
  templateUrl: './index.component.html',
  styleUrls: ['./index.component.scss'],
})
export class IndexComponent implements OnInit, OnDestroy {
  public isLogin: boolean = true; //登录和注册区分
  public loginForm!: FormGroup; //登录表单
  public registerForm!: FormGroup; //注册表单

  protected formBuilder = inject(FormBuilder);
  protected loginService = inject(LoginService);
  protected registerService = inject(RegisterService);
  public ngOnInit(): void {
    this.loginForm = this.formBuilder.group({
      emailOrAccount: [
        '',
        [
          Validators.required,
          MyValidators.checkBlank,
          Validators.minLength(6),
          Validators.maxLength(32),
          MyValidators.checkEmailOrAccount,
        ],
      ],
      password: [
        '',
        [
          Validators.required,
          MyValidators.checkBlank,
          MyValidators.checkPassword,
        ],
      ],
      verificationCode: [null, [Validators.required]],
      verificationCodeKey: [],
      rememberMe: [false],
    });

    // 修改人：fgz
    // 修改时间：2026-12-03 20:28
    // 修改内容：不再回填密码（历史上会把密码明文存在 localStorage），只回填账号；并兼容旧格式。
    const userInfoJsonString = get('userInfo');
    if (userInfoJsonString) {
      try {
        const userInfo = JSON.parse(userInfoJsonString);
        this.loginForm.patchValue({ emailOrAccount: userInfo.emailOrAccount });
      } catch {
        try {
          const userInfo = JSON.parse(unescape(userInfoJsonString));
          this.loginForm.patchValue({ emailOrAccount: userInfo.emailOrAccount });
        } catch {
          // 旧数据损坏时忽略，不影响登录
        }
      }
    }
    this.registerForm = this.formBuilder.group({
      email: ['', [Validators.email, Validators.required]],
      verificationCode: ['', [Validators.required, MyValidators.checkBlank]],
      password: [
        '',
        [
          Validators.required,
          MyValidators.checkPassword,
          MyValidators.checkBlank,
          Validators.minLength(6),
          Validators.maxLength(22),
        ],
      ],
      confirmPassword: ['', [this.confirmValidator]],
    });

    // 新增人：fgz
    // 新增时间：2026-12-03 20:30
    // 新增内容：密码校验规则变化时（含修改密码），重新触发确认密码校验，避免提交两次不一致的密码。
    this.registerForm.controls['password'].valueChanges.subscribe(() =>
      this.registerForm.controls['confirmPassword'].updateValueAndValidity()
    );

    this.getImgCode();
    this.loginService.testShow();
  }
  /**
   * 登录和注册切换
   */
  public toLoginOrRegister = () => {
    this.isLogin = !this.isLogin;
  };
  /**
   * 重置表单
   */
  public resetForm = (e: MouseEvent): void => {
    e.preventDefault();

    if (this.isLogin) {
      this.loginForm.reset();
    } else {
      this.registerForm.reset();
    }
  };
  /**
   * 登录
   */
  public loginSubmitForm = () => {
    if (!this.loginForm.valid) return;
    this.loginService.submitForm(this.loginForm.value);
  };
  /**
   * 注册
   */
  public registerSubmitForm = () => {
    if (!this.registerForm.valid) return;
    this.registerService.submitForm(this.registerForm.value);
  };
  /**
   * 获得登录图片验证码
   */
  public getImgCode = () => {
    this.loginService.getCode(this.loginForm);
  };
  /**
   * 获得邮箱图片验证码
   */
  public getEmailCode = (e: MouseEvent) => {
    e.preventDefault();
    this.registerService.getCode(this.registerForm.value['email']);
  };
  /**
   * 注册二次输入密码验证
   */
  public confirmValidator = (
    control: FormControl
  ): { [s: string]: boolean } => {
    if (!control.value) {
      return { error: true, required: true };
    } else if (control.value !== this.registerForm.controls['password'].value) {
      return { confirm: true, error: true };
    }
    return {};
  };
  /**
   * 销毁右上角文字切换事件
   */
  public ngOnDestroy(): void {
    this.loginService.intervalSubscription?.unsubscribe();
  }
}
