import { HttpClient } from '@angular/common/http';
import { NgZone } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';
import { FriendChatComponent } from 'src/pages/subpage/friendChat/friendChat.component';
import { SignalrService } from 'src/shared/services/signalr.service';

// 新增人：fgz
// 新增时间：2026-12-10 20:35
// 新增内容：好友聊天页面用户列表、未读数、发送与筛选逻辑测试。
describe('FriendChatComponent', () => {
  it('loads users/unread, selects and sends', () => {
    const http = {
      get: vi.fn((url: string) => {
        if (url.includes('getUsers')) {
          return of({ data: [{ id: 'u1', account: 'alice', name: 'Alice' }, { id: 'u2', account: 'bob', name: 'Bob' }] });
        }
        if (url.includes('getUnreadCounts')) {
          return of({ data: [{ userID: 'u1', count: 2 }] });
        }
        return of({ data: [] });
      }),
      post: vi.fn(() => of({ data: { id: 'm1', content: 'hi', sendUserID: 'u1' } })),
    };
    const signalr = {
      init: vi.fn(),
      on: vi.fn(async () => undefined),
      invoke: vi.fn(async () => null),
      start: vi.fn(async () => undefined),
      stop: vi.fn(async () => undefined),
      isConnected: false,
    };

    TestBed.resetTestingModule();
    TestBed.configureTestingModule({
      providers: [
        { provide: HttpClient, useValue: http },
        { provide: SignalrService, useValue: signalr },
        { provide: NgZone, useValue: { run: (fn: () => void) => fn() } },
      ],
    });
    const component = TestBed.runInInjectionContext(() => new FriendChatComponent());

    component.ngOnInit();
    expect(component.users.length).toBe(2);
    expect(component.unreadMap['u1']).toBe(2);

    component.keyword = 'alice';
    expect(component.filteredUsers.length).toBe(1);
    component.keyword = '';

    component.selectUser(component.users[1]);
    expect(component.selectedUserId).toBe('u2');
    expect(http.get).toHaveBeenCalled();

    component.content = 'hi';
    component.send();
    expect(http.post).toHaveBeenCalled();

    expect(component.isMine({ fromUserID: 'u1' } as never)).toBe(false);
    expect(component.userLabel({ name: 'A', account: 'a' } as never)).toBeTruthy();

    component.ngOnDestroy();
    expect(signalr.stop).toHaveBeenCalled();
  });
});
