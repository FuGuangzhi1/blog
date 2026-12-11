import { Component, ElementRef, OnDestroy, ViewChild, inject } from '@angular/core';
import { AiChatMessage, AiService } from 'src/shared/services/ai.service';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { TranslatePipe } from 'src/shared/i18n/translate.pipe';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzIconDirective } from 'ng-zorro-antd/icon';
import { NzDrawerComponent, NzDrawerContentDirective } from 'ng-zorro-antd/drawer';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NgFor, NgIf } from '@angular/common';
import { NzAlertComponent } from 'ng-zorro-antd/alert';
import { NzInputDirective } from 'ng-zorro-antd/input';
import { FormsModule } from '@angular/forms';
import { NzWaveDirective } from 'ng-zorro-antd/core/wave';

interface ChatItem extends AiChatMessage {
  pending?: boolean;
}

// 新增人：fgz
// 新增时间：2026-12-05 09:50
// 新增内容：后台全局 AI 助手。右下角悬浮入口，抽屉内流式对话；
//           后台上下文包含文章/评论/日记统计，回答逐字返回。
@Component({
    selector: 'app-ai-assistant',
    templateUrl: './ai-assistant.component.html',
    styleUrls: ['./ai-assistant.component.scss'],
    imports: [
        ɵNzTransitionPatchDirective,
        NzIconDirective,
        NzDrawerComponent,
        NzDrawerContentDirective,
        NzSpaceCompactItemDirective,
        NzButtonComponent,
        NgFor,
        NgIf,
        NzAlertComponent,
        NzInputDirective,
        FormsModule,
        NzWaveDirective,
        TranslatePipe,
    ],
})
export class AiAssistantComponent implements OnDestroy {
  private readonly aiService = inject(AiService);
  // 新增人：fgz 新增时间：2026-12-08 13:30 新增内容：欢迎语、建议问题与错误提示接入 i18n。
  private readonly i18n = inject(I18nService);
  private abortController: AbortController | null = null;

  @ViewChild('scrollContainer') private scrollContainer?: ElementRef<HTMLElement>;

  public visible = false;
  public input = '';
  public streaming = false;
  public error = '';
  public messages: ChatItem[] = [
    {
      role: 'assistant',
      content: this.i18n.t('aiAssistant.welcome'),
    },
  ];

  // 修改人：fgz 修改时间：2026-12-08 13:30
  // 修改内容：建议问题存 i18n key，模板按当前语言显示并发送翻译后的文本。
  public readonly suggestions = [
    'aiAssistant.suggestion1',
    'aiAssistant.suggestion2',
    'aiAssistant.suggestion3',
  ];

  public open(): void {
    this.visible = true;
    this.scrollToBottom();
  }

  // 新增人：fgz
  // 新增时间：2026-12-10 17:46
  // 新增内容：组件销毁时中止仍在进行的 SSE 请求，避免离开页面后继续占用连接。
  public ngOnDestroy(): void {
    this.abortController?.abort();
  }

  // 新增人：fgz 新增时间：2026-12-08 13:30
  // 新增内容：事件绑定不能直接使用管道，这里先翻译建议问题再发送。
  public sendSuggestion(key: string): void {
    this.send(this.i18n.t(key));
  }

  public send(text?: string): void {
    const content = (text ?? this.input).trim();
    if (!content || this.streaming) {
      return;
    }
    this.input = '';
    this.error = '';
    this.messages.push({ role: 'user', content });
    const history = this.messages
      .filter((x) => !x.pending)
      .slice(-10)
      .map((x) => ({ role: x.role, content: x.content }));

    const assistant: ChatItem = { role: 'assistant', content: '', pending: true };
    this.messages.push(assistant);
    this.streaming = true;
    this.scrollToBottom();

    this.abortController = new AbortController();
    void this.aiService
      .streamChat({
        messages: history,
        admin: true,
        signal: this.abortController.signal,
        onDelta: (delta) => {
          assistant.content += delta;
          assistant.pending = false;
          this.scrollToBottom();
        },
        onError: (message) => {
          this.error = message;
          assistant.pending = false;
          if (!assistant.content) {
            assistant.content = message;
          }
        },
      })
      .catch((error: unknown) => {
        if (error instanceof DOMException && error.name === 'AbortError') {
          return;
        }
        this.error = error instanceof Error ? error.message : this.i18n.t('aiAssistant.failed');
      })
      .finally(() => {
        this.streaming = false;
        assistant.pending = false;
        this.abortController = null;
      });
  }

  public stop(): void {
    this.abortController?.abort();
    this.streaming = false;
  }

  public clear(): void {
    this.stop();
    this.error = '';
    this.messages = [
      {
        role: 'assistant',
        content: this.i18n.t('aiAssistant.cleared'),
      },
    ];
  }

  public onKeydown(event: KeyboardEvent): void {
    if (event.key === 'Enter' && !event.shiftKey) {
      event.preventDefault();
      this.send();
    }
  }

  private scrollToBottom(): void {
    requestAnimationFrame(() => {
      const container = this.scrollContainer?.nativeElement;
      if (container) {
        container.scrollTop = container.scrollHeight;
      }
    });
  }
}
