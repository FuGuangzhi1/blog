import { HttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { FormBuilder } from '@angular/forms';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalService } from 'ng-zorro-antd/modal';
import { of } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';
import { ArticleComponent } from 'src/pages/subpage/article/article.component';
import { DemoComponent } from 'src/pages/subpage/demo/demo.component';
import { DiaryComponent } from 'src/pages/subpage/diary/diary.component';
import { PictureComponent } from 'src/pages/subpage/picture/picture.component';
import { UserManageComponent } from 'src/pages/subpage/userManage/userManage.component';
import { DemoService } from 'src/shared/services/demo.service';
import { GlobalConfigService } from 'src/shared/services/global-config.service';
import { I18nService } from 'src/shared/i18n/i18n.service';

// 新增人：fgz
// 新增时间：2026-12-10 20:05
// 新增内容：后台核心页面类测试，通过注入上下文实例化组件并驱动加载/弹窗/保存/删除分支。
interface Mocks {
  http: {
    get: ReturnType<typeof vi.fn>;
    post: ReturnType<typeof vi.fn>;
    put: ReturnType<typeof vi.fn>;
    delete: ReturnType<typeof vi.fn>;
  };
  message: { success: ReturnType<typeof vi.fn>; error: ReturnType<typeof vi.fn>; warning: ReturnType<typeof vi.fn> };
  modal: { confirm: ReturnType<typeof vi.fn> };
  demo: Record<string, ReturnType<typeof vi.fn>>;
}

function createHttp(): Mocks['http'] {
  const get = vi.fn((url: string) => {
    if (url.includes('getArticleTypes')) {
      return of({ data: [{ id: 'type-1', name: '技术' }] });
    }
    if (url.includes('getArticleList')) {
      return of({
        data: {
          total: 1,
          items: [
            {
              id: 'article-1',
              title: '文章一',
              articleTypeID: 'type-1',
              articleTypeName: '技术',
              createTime: '2026-01-01T00:00:00',
              heat: 1,
            },
          ],
        },
      });
    }
    if (url.includes('getDiaryList')) {
      return of({
        data: {
          total: 1,
          items: [{ id: 'diary-1', title: '日记一', weather: '晴', mood: '开心', content: '内容' }],
        },
      });
    }
    if (url.includes('getPictureList')) {
      return of({
        data: {
          total: 1,
          items: [{ id: 'pic-1', name: '图片', url: '/pic.png', createTime: '2026-01-01' }],
        },
      });
    }
    if (url.includes('queryAll')) {
      return of({ data: [{ id: 'user-1', name: '用户一', account: 'u1', roles: [] }] });
    }
    return of({ data: { total: 0, items: [] } });
  });
  return {
    get,
    post: vi.fn(() => of({ data: true })),
    put: vi.fn(() => of({ data: true })),
    delete: vi.fn(() => of({ data: true })),
  };
}

function createComponent<T>(factory: () => T): { component: T; mocks: Mocks } {
  TestBed.resetTestingModule();
  const http = createHttp();
  const message = { success: vi.fn(), error: vi.fn(), warning: vi.fn() };
  const modal = { confirm: vi.fn() };
  const demo = {
    list: vi.fn(() => of({ data: { total: 1, items: [{ id: 'demo-1', title: '演示', isEnabled: true }] } })),
    get: vi.fn(() => of({ data: { id: 'demo-1', title: '演示' } })),
    create: vi.fn(() => of({ data: { id: 'demo-1' } })),
    update: vi.fn(() => of({ data: { id: 'demo-1' } })),
    remove: vi.fn(() => of({ data: { id: 'demo-1' } })),
    upload: vi.fn(() => of({ data: { url: '/f', name: 'f' } })),
  };

  TestBed.configureTestingModule({
    providers: [
      { provide: HttpClient, useValue: http },
      { provide: NzMessageService, useValue: message },
      { provide: NzModalService, useValue: modal },
      { provide: I18nService, useValue: { t: (key: string) => key } },
      { provide: GlobalConfigService, useValue: { config: () => ({ pageSize: 10 }) } },
      { provide: DemoService, useValue: demo },
      FormBuilder,
    ],
  });

  const component = TestBed.runInInjectionContext(factory);
  return { component, mocks: { http, message, modal, demo } };
}

describe('后台页面组件', () => {
  it('ArticleComponent loads, creates, saves and removes', () => {
    const { component, mocks } = createComponent(() => new ArticleComponent());
    component.ngOnInit();
    expect(component.articles.length).toBe(1);
    expect(component.types.length).toBe(1);

    component.openCreate();
    component.form.title = '';
    component.save();
    expect(mocks.message.warning).toHaveBeenCalled();

    component.form.title = '新文章';
    component.save();
    expect(mocks.http.post).toHaveBeenCalled();

    component.openEdit(component.articles[0]);
    expect(component.modalVisible).toBe(true);
    component.remove('article-1');
    expect(mocks.http.delete).toHaveBeenCalled();
  });

  it('PictureComponent loads and manages preview', () => {
    const { component } = createComponent(() => new PictureComponent());
    component.ngOnInit();
    expect(component.pictures.length).toBe(1);

    component.openPreview(component.pictures[0]);
    expect(component.previewIndex).toBe(0);
    component.zoomIn();
    expect(component.zoom).toBeGreaterThan(1);
    component.zoomOut();
    component.rotate();
    component.next();
    component.prev();
    component.selectPreview(-1);
    component.closePreview();
    expect(component.previewIndex).toBe(-1);
  });

  it('DemoComponent loads, validates and saves', () => {
    const { component, mocks } = createComponent(() => new DemoComponent());
    component.ngOnInit();
    expect(component.items.length).toBe(1);

    component.openCreate();
    component.form.patchValue({ title: '' });
    component.save();
    expect(mocks.demo.create).not.toHaveBeenCalled();

    component.form.patchValue({ title: '演示标题', content: '内容' });
    component.save();
    expect(mocks.demo.create).toHaveBeenCalled();

    component.openEdit(component.items[0]);
    component.save();
    expect(mocks.demo.update).toHaveBeenCalled();

    component.pageIndexChange(2);
    expect(component.page).toBe(2);
    component.pageSizeChange(20);
    expect(component.size).toBe(20);
  });

  it('UserManageComponent loads and filters users', () => {
    const { component } = createComponent(() => new UserManageComponent());
    component.ngOnInit();
    expect(component.users.length).toBe(1);
    component.keyword = '用户';
    expect(component.filteredUsers.length).toBe(1);
    component.keyword = '不存在';
    expect(component.filteredUsers.length).toBe(0);
  });

  it('DiaryComponent loads, saves and removes', () => {
    const { component, mocks } = createComponent(() => new DiaryComponent());
    component.ngOnInit();
    expect(component.diaries.length).toBe(1);

    component.openCreate();
    component.form = { title: '', weather: '', mood: '', content: '' };
    component.save();
    expect(mocks.message.warning).toHaveBeenCalled();

    component.form = { title: '日记', weather: '晴', mood: '开心', content: '内容' };
    component.save();
    expect(mocks.http.post).toHaveBeenCalled();
    component.remove('diary-1');
    expect(mocks.http.delete).toHaveBeenCalled();
  });
});
