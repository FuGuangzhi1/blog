import { getAuthToken } from 'src/shared/uilts/auth';
import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzUploadChangeParam, NzUploadComponent } from 'ng-zorro-antd/upload';
import { ResponseResult } from 'src/shared/uilts/entities';
import { isError } from 'src/shared/uilts/httpContextToken';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { LoginService } from 'src/shared/services/login.service';
import { resolveFileUrl } from 'src/shared/uilts/url';
import { NzSpinComponent } from 'ng-zorro-antd/spin';
import { NzRowDirective, NzColDirective } from 'ng-zorro-antd/grid';
import { NzCardComponent } from 'ng-zorro-antd/card';
import { NzAvatarComponent } from 'ng-zorro-antd/avatar';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzIconDirective } from 'ng-zorro-antd/icon';
import { NgIf, NgFor, DatePipe } from '@angular/common';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzTagComponent } from 'ng-zorro-antd/tag';
import { NzDividerComponent } from 'ng-zorro-antd/divider';
import { FormsModule } from '@angular/forms';
import { NzFormDirective, NzFormItemComponent, NzFormLabelComponent, NzFormControlComponent } from 'ng-zorro-antd/form';
import { NzInputDirective } from 'ng-zorro-antd/input';
import { NzSelectComponent, NzOptionComponent } from 'ng-zorro-antd/select';
import { NzInputNumberComponent } from 'ng-zorro-antd/input-number';
import { NzWaveDirective } from 'ng-zorro-antd/core/wave';
import { TranslatePipe } from '../../../shared/i18n/translate.pipe';

// 新增人：fgz
// 新增时间：2026-12-04 11:35
// 新增内容：个人信息页。原来只有 “PersonalInfo works!”，现支持查看/修改自己的资料与密码，
//           对应后端 personal/getProfile、personal/updateProfile、personal/changePassword。
interface UserProfile {
  id: string;
  account?: string;
  name?: string;
  nickName?: string;
  email?: string;
  sex?: string;
  age: number;
  hobby?: string;
  phone?: string;
  address?: string;
  github?: string;
  userAvatar?: string;
  avatarUrl?: string;
  roles?: string[];
  createTime?: string;
  lastLoginDate?: string;
}

@Component({
    selector: 'app-personalInfo',
    templateUrl: './personalInfo.component.html',
    styleUrls: ['./personalInfo.component.scss'],
    imports: [
        NzSpinComponent,
        NzRowDirective,
        NzColDirective,
        NzCardComponent,
        NzAvatarComponent,
        NzUploadComponent,
        ɵNzTransitionPatchDirective,
        NzIconDirective,
        NgIf,
        NzSpaceCompactItemDirective,
        NzButtonComponent,
        NgFor,
        NzTagComponent,
        NzDividerComponent,
        FormsModule,
        NzFormDirective,
        NzFormItemComponent,
        NzFormLabelComponent,
        NzFormControlComponent,
        NzInputDirective,
        NzSelectComponent,
        NzOptionComponent,
        NzInputNumberComponent,
        NzWaveDirective,
        DatePipe,
        TranslatePipe,
    ],
})
export class PersonalInfoComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly message = inject(NzMessageService);
  private readonly i18n = inject(I18nService);
  private readonly loginService = inject(LoginService);

  public loading = false;
  public saving = false;
  public passwordSaving = false;
  public avatarUploading = false;
  // 修改人：fgz
  // 修改时间：2026-12-04 17:45
  // 修改内容：改为 getter，头像上传时读取最新令牌，避免 token 刷新后沿用旧值。
  public get avatarHeaders(): { AccessToken: string } {
    return { AccessToken: getAuthToken() };
  }
  public readonly avatarAccept = 'image/png,image/jpeg,image/jpg,image/gif,image/webp';
  public profile: UserProfile | null = null;
  public form = {
    name: '',
    nickName: '',
    email: '',
    sex: '',
    age: 0,
    hobby: '',
    phone: '',
    address: '',
    github: '',
    avatarUrl: '',
  };
  public passwordForm = { oldPassword: '', newPassword: '', confirmPassword: '' };

  public ngOnInit(): void {
    this.load();
  }

  public load(): void {
    this.loading = true;
    this.http
      .get<ResponseResult<UserProfile>>('personal/getProfile', { ...isError })
      .pipe(finalize(() => (this.loading = false)))
      .subscribe({
        next: ({ data }) => {
          this.profile = data ?? null;
          if (!data) {
            return;
          }
          this.form = {
            name: data.name ?? '',
            nickName: data.nickName ?? '',
            email: data.email ?? '',
            sex: data.sex ?? '',
            age: data.age ?? 0,
            hobby: data.hobby ?? '',
            phone: data.phone ?? '',
            address: data.address ?? '',
            github: data.github ?? '',
            avatarUrl: data.avatarUrl ?? '',
          };
        },
      });
  }

  public get avatarPreview(): string {
    return resolveFileUrl(this.form.avatarUrl || this.profile?.avatarUrl || this.profile?.userAvatar);
  }

  public handleAvatarUpload(info: NzUploadChangeParam): void {
    if (info.file.status === 'uploading') {
      this.avatarUploading = true;
      return;
    }

    this.avatarUploading = false;
    if (info.file.status === 'done') {
      const response = info.file.response as ResponseResult<{ url: string }>;
      const url = response?.data?.url;
      if (url) {
        this.form.avatarUrl = url;
      }
      this.message.success(this.i18n.t('personal.avatarUploadSuccess'));
    } else if (info.file.status === 'error') {
      this.message.error(this.i18n.t('personal.avatarUploadFailed'));
    }
  }

  public removeAvatar(): void {
    this.form.avatarUrl = '';
  }

  public save(): void {
    if (this.form.email && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(this.form.email)) {
      this.message.warning(this.i18n.t('personal.emailInvalid'));
      return;
    }

    this.saving = true;
    this.http
      .put<ResponseResult<boolean>>('personal/updateProfile', this.form, { ...isError })
      .pipe(finalize(() => (this.saving = false)))
      .subscribe({
        next: () => {
          this.message.success(this.i18n.t('common.saveSuccess'));
          this.load();
        },
      });
  }

  public changePassword(): void {
    if (!this.passwordForm.oldPassword || !this.passwordForm.newPassword) {
      this.message.warning(this.i18n.t('personal.passwordRequired'));
      return;
    }
    if (this.passwordForm.newPassword.length < 6) {
      this.message.warning(this.i18n.t('personal.passwordTooShort'));
      return;
    }
    if (this.passwordForm.newPassword !== this.passwordForm.confirmPassword) {
      this.message.warning(this.i18n.t('personal.passwordMismatch'));
      return;
    }

    this.passwordSaving = true;
    this.http
      .post<ResponseResult<boolean>>('personal/changePassword', {
        oldPassword: this.passwordForm.oldPassword,
        newPassword: this.passwordForm.newPassword,
      }, { ...isError })
      .pipe(finalize(() => (this.passwordSaving = false)))
      .subscribe({
        next: () => {
          this.message.success(this.i18n.t('personal.passwordChanged'));
          this.passwordForm = { oldPassword: '', newPassword: '', confirmPassword: '' };
          setTimeout(() => this.loginService.logout(), 1200);
        },
      });
  }
}
