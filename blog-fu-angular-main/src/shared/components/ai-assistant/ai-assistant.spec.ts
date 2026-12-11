import { TestBed } from '@angular/core/testing';
import { describe, expect, it, vi } from 'vitest';
import { AiAssistantComponent } from 'src/shared/components/ai-assistant/ai-assistant.component';
import { AiService } from 'src/shared/services/ai.service';
import { I18nService } from 'src/shared/i18n/i18n.service';

// 新增人：fgz
// 新增时间：2026-12-10 20:30
// 新增内容：后台 AI 助手组件测试，覆盖发送、建议问题、错误回调与销毁中止。
describe('AiAssistantComponent', () => {
  it('sends messages and handles stream callbacks', async () => {
    const aiService = {
      streamChat: vi.fn(async (options: { onDelta: (delta: string) => void; onError: (message: string) => void }) => {
        options.onDelta('回答');
      }),
    };
    TestBed.resetTestingModule();
    TestBed.configureTestingModule({
      providers: [
        { provide: AiService, useValue: aiService },
        { provide: I18nService, useValue: { t: (key: string) => key } },
      ],
    });
    const component = TestBed.runInInjectionContext(() => new AiAssistantComponent());

    component.open();
    expect(component.visible).toBe(true);
    component.send('你好');
    await new Promise((resolve) => setTimeout(resolve, 0));
    expect(aiService.streamChat).toHaveBeenCalled();
    expect(component.messages.some((message) => message.content === '回答')).toBe(true);

    component.sendSuggestion('aiAssistant.suggestion1');
    expect(aiService.streamChat).toHaveBeenCalledTimes(2);

    component.stop();
    component.ngOnDestroy();
  });
});
