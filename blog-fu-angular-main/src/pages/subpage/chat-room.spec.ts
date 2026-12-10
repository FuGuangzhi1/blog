import { NgZone } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { NzMessageService } from 'ng-zorro-antd/message';
import { of } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';
import { ChatRoomComponent } from 'src/pages/subpage/chatRoom/chatRoom.component';
import { SignalrService } from 'src/shared/services/signalr.service';
import { I18nService } from 'src/shared/i18n/i18n.service';

// 新增人：fgz
// 新增时间：2026-12-10 20:25
// 新增内容：聊天室页面加载房间/消息、切换房间与发送消息的类级测试。
describe('ChatRoomComponent', () => {
  it('loads rooms/messages and sends a message', async () => {
    const http = {
      get: vi.fn((url: string) => {
        if (url.includes('getRooms')) {
          return of({ data: [{ id: 'room-1', name: '公共聊天室' }] });
        }
        return of({ data: [] });
      }),
      post: vi.fn(() => of({ data: { id: 'm1', content: 'hi', sendUserID: 'u1' } })),
    };
    const signalr = {
      init: vi.fn(),
      start: vi.fn(async () => undefined),
      on: vi.fn(async () => undefined),
      invoke: vi.fn(async () => null),
      stop: vi.fn(async () => undefined),
      isConnected: false,
    };

    TestBed.resetTestingModule();
    TestBed.configureTestingModule({
      providers: [
        { provide: HttpClient, useValue: http },
        { provide: NzMessageService, useValue: { success: vi.fn(), error: vi.fn(), warning: vi.fn() } },
        { provide: I18nService, useValue: { t: (key: string) => key } },
        { provide: SignalrService, useValue: signalr },
        { provide: NgZone, useValue: { run: (fn: () => void) => fn() } },
      ],
    });
    const component = TestBed.runInInjectionContext(() => new ChatRoomComponent());

    component.ngOnInit();
    expect(signalr.init).toHaveBeenCalled();
    expect(component.rooms.length).toBe(1);

    await component.selectRoom({ id: 'room-2', name: '二号房' } as never);
    expect(signalr.invoke).toHaveBeenCalled();

    component.content = 'hello';
    component.send();
    expect(http.post).toHaveBeenCalled();
    expect(component.content).toBe('');

    component.content = 'x';
    component.onKeydown(new KeyboardEvent('keydown', { key: 'Enter' }));
    expect(component.sending).toBe(false);
    component.ngOnDestroy();
    expect(signalr.stop).toHaveBeenCalled();
  });
});
