import { Component, ElementRef, ViewChild, inject } from '@angular/core';
import { AiChatMessage, AiService } from 'src/shared/services/ai.service';

interface ChatItem extends AiChatMessage {
  pending?: boolean;
}

// 新增人：fgz
// 新增时间：2026-12-05 09:50
// 新增内容：后台全局 AI 助手。右下角悬浮入口，抽屉内流式对话；
//           后台上下文包含文章/评论/日记统计，回答逐字返回。
@Component({
  standalone: false,
  selector: 'app-ai-assistant',
  templateUrl: './ai-assistant.component.html',
  styleUrls: ['./ai-assistant.component.scss'],
})
export class AiAssistantComponent {
  private readonly aiService = inject(AiService);
  private abortController: AbortController | null = null;

  @ViewChild('scrollContainer') private scrollContainer?: ElementRef<HTMLElement>;

  public visible = false;
  public input = '';
  public streaming = false;
  public error = '';
  public messages: ChatItem[] = [
    {
      role: 'assistant',
      content:
        '我是后台 AI 助手，可以基于文章、评论、日记的真实数据回答运营问题。\n试试：总结最近的内容表现，或给我三个选题建议。',
    },
  ];

  public readonly suggestions = [
    '总结最近的内容表现',
    '给我三个选题建议',
    '哪些文章最值得继续更新？',
  ];

  public open(): void {
    this.visible = true;
    this.scrollToBottom();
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
        this.error = error instanceof Error ? error.message : 'AI 请求失败';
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
        content: '对话已清空。你可以继续问我关于站点内容、评论或运营的问题。',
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
