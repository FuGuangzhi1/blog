import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, Validators, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { LoginService } from 'src/shared/services/login.service';
import { RegisterService } from 'src/shared/services/register.service';
import { get } from 'src/shared/uilts/localStorage';
import { MyValidators } from 'src/shared/uilts/myValidators';
import { I18nService, Lang } from 'src/shared/i18n/i18n.service';
import { GlobalConfigService } from 'src/shared/services/global-config.service';
import { TranslatePipe } from 'src/shared/i18n/translate.pipe';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzIconDirective } from 'ng-zorro-antd/icon';
import { NgFor, NgIf } from '@angular/common';
import { NzFormDirective, NzFormItemComponent, NzFormControlComponent } from 'ng-zorro-antd/form';
import { NzRowDirective, NzColDirective } from 'ng-zorro-antd/grid';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzInputGroupComponent, NzInputGroupWhitSuffixOrPrefixDirective, NzInputDirective } from 'ng-zorro-antd/input';
import { NzCheckboxComponent } from 'ng-zorro-antd/checkbox';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzWaveDirective } from 'ng-zorro-antd/core/wave';

@Component({
    selector: 'app-index',
    templateUrl: './index.component.html',
    styleUrls: ['./index.component.scss'],
    imports: [
        ɵNzTransitionPatchDirective,
        NzIconDirective,
        NgIf,
        NgFor,
        FormsModule,
        NzFormDirective,
        ReactiveFormsModule,
        NzRowDirective,
        NzFormItemComponent,
        NzColDirective,
        NzFormControlComponent,
        NzSpaceCompactItemDirective,
        NzInputGroupComponent,
        NzInputGroupWhitSuffixOrPrefixDirective,
        NzInputDirective,
        NzCheckboxComponent,
        NzButtonComponent,
        NzWaveDirective,
        TranslatePipe,
    ],
})
export class IndexComponent implements OnInit {
  public isLogin: boolean = true; //登录和注册区分
  public loginForm!: FormGroup; //登录表单
  public registerForm!: FormGroup; //注册表单

  protected formBuilder = inject(FormBuilder);
  protected loginService = inject(LoginService);
  protected registerService = inject(RegisterService);

  // 新增人：fgz 新增时间：2026-12-08 13:30
  // 新增内容：登录页支持中/英/德/日切换；语言标签使用各语言母语写法，避免切换后看不懂选项。
  protected i18n = inject(I18nService);
  private readonly globalConfig = inject(GlobalConfigService);
  protected readonly languages: ReadonlyArray<{ code: Lang; label: string }> = [
    { code: 'zh', label: '中文' },
    { code: 'en', label: 'EN' },
    { code: 'de', label: 'DE' },
    { code: 'ja', label: '日本語' },
  ];

  public switchLang(lang: Lang): void {
    this.i18n.setLang(lang);
    // 新增人：fgz 新增时间：2026-12-08 13:30
    // 新增内容：同步全局配置里的语言，避免进入后台后修改其他设置时被旧语言配置覆盖。
    this.globalConfig.update({ lang });
  }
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
    // 修改人：fgz 修改时间：2026-12-04 18:10
    // 修改内容：新登录页不再展示顶部轮播文案，移除 testShow 计时器，避免登录页后台空跑 interval。
  }
  // 修改人：fgz 修改时间：2026-12-04 18:10
  // 修改内容：登录/注册切换改由模板直接绑定 isLogin，移除不再使用的切换与重置方法。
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
}
