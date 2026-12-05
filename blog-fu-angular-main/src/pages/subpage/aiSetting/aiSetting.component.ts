import { Component, OnInit, inject } from '@angular/core';
import { AiService, AiSettingInput, AiSettingView } from 'src/shared/services/ai.service';

// 新增人：fgz
// 新增时间：2026-12-05 09:40
// 新增内容：AI 设置页。支持自定义 OpenAI 兼容接口、模型、Key、温度和系统提示词，
//           可测试连接；Key 只写不读，页面只显示掩码。
@Component({
  standalone: false,
  selector: 'app-ai-setting',
  templateUrl: './aiSetting.component.html',
  styleUrls: ['./aiSetting.component.scss'],
})
export class AiSettingComponent implements OnInit {
  private readonly aiService = inject(AiService);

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
        this.setStatus('error', '读取 AI 设置失败');
      },
    });
  }

  public save(): void {
    if (!this.form.baseUrl.trim() || !this.form.model.trim()) {
      this.setStatus('error', '接口地址和模型名称不能为空');
      return;
    }
    this.saving = true;
    this.aiService.saveSetting(this.form).subscribe({
      next: () => {
        this.saving = false;
        this.setStatus('success', 'AI 配置已保存');
        this.load();
      },
      error: (error: Error) => {
        this.saving = false;
        this.setStatus('error', error?.message ?? '保存失败');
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
          `连接成功（${data?.latencyMs ?? 0} ms）：${data?.reply ?? 'OK'}`
        );
      },
      error: (error: Error) => {
        this.testing = false;
        this.setStatus('error', error?.message ?? '连接失败');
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
      systemPrompt:
        '你是付少博客的 AI 助手。回答要简洁、准确、友好；优先使用提供的站点文章作为依据，资料不足时明确说明。',
      isEnabled: true,
    };
  }

  private setStatus(status: 'success' | 'error' | 'info', message: string): void {
    this.status = status;
    this.statusMessage = message;
  }
}
