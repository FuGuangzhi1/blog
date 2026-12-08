import { Component, OnInit, inject } from '@angular/core';
import { AiService, AiSettingInput, AiSettingView } from 'src/shared/services/ai.service';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { TranslatePipe } from 'src/shared/i18n/translate.pipe';
import { NzTagComponent } from 'ng-zorro-antd/tag';
import { NgIf } from '@angular/common';
import { NzAlertComponent } from 'ng-zorro-antd/alert';
import { NzSpinComponent } from 'ng-zorro-antd/spin';
import { NzRowDirective, NzColDirective } from 'ng-zorro-antd/grid';
import { NzCardComponent } from 'ng-zorro-antd/card';
import { FormsModule } from '@angular/forms';
import { NzFormDirective, NzFormItemComponent, NzFormLabelComponent, NzFormControlComponent } from 'ng-zorro-antd/form';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzSelectComponent, NzOptionComponent } from 'ng-zorro-antd/select';
import { NzInputDirective } from 'ng-zorro-antd/input';
import { NzCheckboxComponent } from 'ng-zorro-antd/checkbox';
import { NzInputNumberComponent } from 'ng-zorro-antd/input-number';
import { NzSwitchComponent } from 'ng-zorro-antd/switch';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzWaveDirective } from 'ng-zorro-antd/core/wave';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzIconDirective } from 'ng-zorro-antd/icon';

// 新增人：fgz
// 新增时间：2026-12-05 09:40
// 新增内容：AI 设置页。支持自定义 OpenAI 兼容接口、模型、Key、温度和系统提示词，
//           可测试连接；Key 只写不读，页面只显示掩码。
@Component({
    selector: 'app-ai-setting',
    templateUrl: './aiSetting.component.html',
    styleUrls: ['./aiSetting.component.scss'],
    imports: [
        NzTagComponent,
        NgIf,
        NzAlertComponent,
        NzSpinComponent,
        NzRowDirective,
        NzColDirective,
        NzCardComponent,
        FormsModule,
        NzFormDirective,
        NzFormItemComponent,
        NzFormLabelComponent,
        NzFormControlComponent,
        NzSpaceCompactItemDirective,
        NzSelectComponent,
        NzOptionComponent,
        NzInputDirective,
        NzCheckboxComponent,
        NzInputNumberComponent,
        NzSwitchComponent,
        NzButtonComponent,
        NzWaveDirective,
        ɵNzTransitionPatchDirective,
        NzIconDirective,
        TranslatePipe,
    ],
})
export class AiSettingComponent implements OnInit {
  private readonly aiService = inject(AiService);
  // 新增人：fgz 新增时间：2026-12-08 13:30 新增内容：设置页提示与默认提示词接入 i18n。
  private readonly i18n = inject(I18nService);

  public loading = false;
  public saving = false;
  public testing = false;
  public status: 'success' | 'error' | 'info' = 'info';
  public statusMessage = '';
  public setting: AiSettingView | null = null;
  public form: AiSettingInput = this.defaultForm();

  public ngOnInit(): void {
    this.load();
  }

  public load(): void {
    this.loading = true;
    this.aiService.getSetting().subscribe({
      next: ({ data }) => {
        this.setting = data ?? null;
        if (data) {
          this.form = {
            provider: data.provider,
            baseUrl: data.baseUrl,
            model: data.model,
            apiKey: '',
            clearApiKey: false,
            temperature: data.temperature,
            maxTokens: data.maxTokens,
            systemPrompt: data.systemPrompt,
            isEnabled: data.isEnabled,
          };
        }
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.setStatus('error', this.i18n.t('aiSetting.loadFailed'));
      },
    });
  }

  public save(): void {
    if (!this.form.baseUrl.trim() || !this.form.model.trim()) {
      this.setStatus('error', this.i18n.t('aiSetting.required'));
      return;
    }
    this.saving = true;
    this.aiService.saveSetting(this.form).subscribe({
      next: () => {
        this.saving = false;
        this.setStatus('success', this.i18n.t('aiSetting.saved'));
        this.load();
      },
      error: (error: Error) => {
        this.saving = false;
        this.setStatus('error', error?.message ?? this.i18n.t('aiSetting.saveFailed'));
      },
    });
  }

  public testConnection(): void {
    this.testing = true;
    this.aiService.testConnection().subscribe({
      next: ({ data }) => {
        this.testing = false;
        this.setStatus(
          'success',
          this.i18n.t('aiSetting.testSuccess')
            .replace('{0}', String(data?.latencyMs ?? 0))
            .replace('{1}', data?.reply ?? 'OK')
        );
      },
      error: (error: Error) => {
        this.testing = false;
        this.setStatus('error', error?.message ?? this.i18n.t('aiSetting.testFailed'));
      },
    });
  }

  private defaultForm(): AiSettingInput {
    return {
      provider: 'openai-compatible',
      baseUrl: 'https://api.openai.com/v1',
      model: 'gpt-4o-mini',
      apiKey: '',
      clearApiKey: false,
      temperature: 0.7,
      maxTokens: 800,
      systemPrompt: this.i18n.t('aiSetting.defaultSystemPrompt'),
      isEnabled: true,
    };
  }

  private setStatus(status: 'success' | 'error' | 'info', message: string): void {
    this.status = status;
    this.statusMessage = message;
  }
}
