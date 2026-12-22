import '@angular/compiler';
import { HttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { NzMessageService } from 'ng-zorro-antd/message';
import { of } from 'rxjs';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { AnalyticsComponent } from 'src/pages/subpage/analytics/analytics.component';
import { ArticleComponent } from 'src/pages/subpage/article/article.component';
import { CommentComponent } from 'src/pages/subpage/comment/comment.component';
import { FriendLinkComponent } from 'src/pages/subpage/friendLink/friendLink.component';
import { TagComponent } from 'src/pages/subpage/tag/tag.component';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { AnalyticsService } from 'src/shared/services/analytics.service';
import { GlobalConfigService } from 'src/shared/services/global-config.service';

// 新增人：fgz
// 新增时间：2026-12-21 18:30
// 新增内容：后台新增功能单测：标签/友链管理、文章 AI/导入导出/状态、评论审核与访问统计。

interface HttpMocks {
  get: ReturnType<typeof vi.fn>;
  post: ReturnType<typeof vi.fn>;
  put: ReturnType<typeof vi.fn>;
  delete: ReturnType<typeof vi.fn>;
}

function createHttp(getImpl?: (url: string) => unknown): HttpMocks {
  const get = vi.fn((url: string) => {
    if (getImpl) {
      const custom = getImpl(url);
      if (custom !== undefined) {
        return of(custom);
      }
    }
    return of({ data: { total: 0, items: [] } });
  });
  const post = vi.fn((url: string) => {
    if (url.includes('aiContent/generate')) {
      return of({ data: { result: 'AI 结果, 标签A', tags: ['AI 结果', '标签A'] } });
    }
    if (url.includes('importMarkdown')) {
      return of({ data: { id: 'imported-1' } });
    }
    return of({ data: true });
  });
  return { get, post, put: vi.fn(() => of({ data: true })), delete: vi.fn(() => of({ data: true })) };
}

function setup<T>(
  factory: () => T,
  http: HttpMocks,
  extraProviders: unknown[] = []
): { component: T; message: { success: ReturnType<typeof vi.fn>; error: ReturnType<typeof vi.fn>; warning: ReturnType<typeof vi.fn> } } {
  TestBed.resetTestingModule();
  const message = { success: vi.fn(), error: vi.fn(), warning: vi.fn() };
  TestBed.configureTestingModule({
    providers: [
      { provide: HttpClient, useValue: http },
      { provide: NzMessageService, useValue: message },
      { provide: I18nService, useValue: { t: (key: string) => key, lang: () => 'zh' } },
      {
        provide: GlobalConfigService,
        useValue: { config: () => ({ pageSize: 10 }), update: vi.fn(), setLang: vi.fn(), openSettings: vi.fn() },
      },
      ...extraProviders,
    ],
  });
  const component = TestBed.runInInjectionContext(factory);
  return { component, message };
}

afterEach(() => {
  vi.restoreAllMocks();
});

describe('标签管理页', () => {
  it('加载、校验、新增、编辑与删除标签', () => {
    const http = createHttp((url) =>
      url.includes('getAllTagList')
        ? { data: [{ id: 't1', name: 'C#', color: '#2563eb', sort: 1, articleCount: 2 }] }
        : undefined
    );
    const { component, message } = setup(() => new TagComponent(), http);
    component.ngOnInit();
    expect(component.tags.length).toBe(1);

    component.openCreate();
    component.form.name = '  ';
    component.save();
    expect(message.warning).toHaveBeenCalled();

    component.form.name = '后端';
    component.save();
    expect(http.post).toHaveBeenCalledWith('tag/addTag', expect.objectContaining({ name: '后端' }), expect.anything());

    component.openEdit(component.tags[0]);
    expect(component.form.name).toBe('C#');
    component.form.name = 'DotNet';
    component.save();
    expect(http.put).toHaveBeenCalledWith('tag/editTag', expect.objectContaining({ id: 't1', name: 'DotNet' }), expect.anything());

    component.remove('t1');
    expect(http.delete).toHaveBeenCalledWith('tag/removeTag?id=t1', expect.anything());
  });

  it('空响应时标签列表回退为空数组', () => {
    const http = createHttp(() => ({ data: null }));
    const { component } = setup(() => new TagComponent(), http);
    component.ngOnInit();
    expect(component.tags).toEqual([]);
  });
});

describe('友链管理页', () => {
  it('加载、校验地址、新增、编辑与删除友链', () => {
    const http = createHttp((url) =>
      url.includes('getAllFriendLinkList')
        ? { data: [{ id: 'f1', name: '示例', url: 'https://example.com', sort: 1, isVisible: true }] }
        : undefined
    );
    const { component, message } = setup(() => new FriendLinkComponent(), http);
    component.ngOnInit();
    expect(component.links.length).toBe(1);

    component.openCreate();
    component.form.name = '';
    component.save();
    expect(message.warning).toHaveBeenCalled();

    component.form.name = '新站点';
    component.form.url = 'javascript:alert(1)';
    component.save();
    expect(message.warning).toHaveBeenCalledTimes(2);

    component.form.url = 'https://new.example.com';
    component.save();
    expect(http.post).toHaveBeenCalledWith('friendLink/addFriendLink', expect.objectContaining({ name: '新站点' }), expect.anything());

    component.openEdit(component.links[0]);
    expect(component.form.url).toBe('https://example.com');
    component.save();
    expect(http.put).toHaveBeenCalledWith('friendLink/editFriendLink', expect.objectContaining({ id: 'f1' }), expect.anything());

    component.remove('f1');
    expect(http.delete).toHaveBeenCalledWith('friendLink/removeFriendLink?id=f1', expect.anything());
  });

  it('空响应时友链列表回退为空数组', () => {
    const http = createHttp(() => ({ data: { total: 0, items: [] } }));
    const { component } = setup(() => new FriendLinkComponent(), http);
    component.ngOnInit();
    expect(component.links).toEqual([]);
  });
});

describe('文章页新功能', () => {
  it('加载标签、状态展示、AI 生成、导出与定时发布校验', async () => {
    Object.defineProperty(URL, 'createObjectURL', { value: vi.fn(() => 'blob:mock'), configurable: true });
    Object.defineProperty(URL, 'revokeObjectURL', { value: vi.fn(), configurable: true });
    vi.spyOn(HTMLAnchorElement.prototype, 'click').mockImplementation(() => undefined);
    const http = createHttp((url) => {
      if (url.includes('getArticleTypes')) {
        return { data: [{ id: 'type-1', name: '技术' }] };
      }
      if (url.includes('getAllTagList')) {
        return { data: [{ id: 't1', name: 'C#' }] };
      }
      if (url.includes('getArticleList')) {
        return {
          data: {
            total: 1,
            items: [
              {
                id: 'a1',
                title: '文章一',
                articleTypeID: 'type-1',
                articleTypeName: '技术',
                heat: 2,
                status: 1,
                isPinned: true,
                publishTime: '2026-01-01T10:00:00',
                tags: [{ id: 't1', name: 'C#' }],
              },
            ],
          },
        };
      }
      if (url.includes('getArticleDetail')) {
        return {
          data: {
            title: '文章一',
            content: '正文',
            status: 2,
            isPinned: true,
            publishTime: '2026-01-02T10:00:00',
            summary: '摘要',
            seoDescription: 'SEO',
            tags: [{ id: 't1', name: 'C#' }],
          },
        };
      }
      if (url.includes('exportMarkdown')) {
        return { data: { fileName: '文章一.md', markdown: '# 文章一' } };
      }
      return undefined;
    });
    const { component, message } = setup(() => new ArticleComponent(), http);
    component.ngOnInit();
    expect(component.articles.length).toBe(1);
    expect(component.tagOptions).toEqual(['C#']);
    expect(component.statusLabel(0)).toBe('article.statusDraft');
    expect(component.statusLabel(2)).toBe('article.statusScheduled');
    expect(component.statusLabel(1)).toBe('article.statusPublished');
    expect(component.statusClass(0)).toContain('draft');
    expect(component.statusClass(2)).toContain('scheduled');
    expect(component.statusClass(1)).toContain('published');

    component.statusFilter = 1;
    component.load(1);
    expect(http.get).toHaveBeenCalledWith('article/getArticleList', expect.objectContaining({
      params: expect.objectContaining({ status: 1 }),
    }));

    component.openEdit(component.articles[0]);
    expect(component.form.status).toBe(2);
    expect(component.form.tagNames).toEqual(['C#']);
    component.exportMarkdown();
    expect(http.get).toHaveBeenCalledWith('article/exportMarkdown?id=a1', expect.anything());

    component.form.title = '';
    component.form.content = '';
    component.generateAi('summary');
    expect(message.warning).toHaveBeenCalled();

    component.form.title = 'AI 标题';
    component.form.content = '正文';
    component.generateAi('summary');
    expect(component.form.summary).toBe('AI 结果, 标签A');
    component.generateAi('seo');
    expect(component.form.seoDescription).toBe('AI 结果, 标签A');
    component.generateAi('tags');
    expect(component.form.tagNames).toContain('标签A');

    component.openCreate();
    component.form.title = '定时文章';
    component.form.status = 2;
    component.form.publishTime = '';
    component.save();
    expect(message.warning).toHaveBeenCalled();
    component.form.publishTime = '2026-12-31T10:00';
    component.save();
    expect(http.post).toHaveBeenCalledWith('article/addArticle', expect.objectContaining({ status: 2 }), expect.anything());

    component.handleImportFile({ target: { files: [], value: '' } } as unknown as Event);
    const bigFile = new File(['x'], 'big.md');
    Object.defineProperty(bigFile, 'size', { value: 600_000 });
    component.handleImportFile({ target: { files: [bigFile], value: '' } } as unknown as Event);
    expect(message.warning).toHaveBeenCalledTimes(3);

    const smallFile = new File(['# 导入标题'], 'small.md');
    Object.defineProperty(smallFile, 'text', { value: async () => '# 导入标题' });
    component.handleImportFile({ target: { files: [smallFile], value: '' } } as unknown as Event);
    await vi.waitFor(() => {
      expect(http.post).toHaveBeenCalledWith('article/importMarkdown', expect.objectContaining({ markdown: '# 导入标题' }), expect.anything());
    });
  });
});

describe('评论审核与访问统计', () => {
  it('评论状态展示、审核通过与拒绝', () => {
    const http = createHttp((url) =>
      url.includes('getCommentList')
        ? { data: { total: 1, items: [{ id: 'c1', commentContent: '待审核', level: 1, isAnonymity: false, status: 0 }] } }
        : undefined
    );
    const { component } = setup(() => new CommentComponent(), http);
    component.ngOnInit();
    expect(component.comments.length).toBe(1);
    expect(component.statusLabel(0)).toBe('comment.statusPending');
    expect(component.statusLabel(1)).toBe('comment.statusApproved');
    expect(component.statusLabel(2)).toBe('comment.statusRejected');
    expect(component.statusClass(0)).toContain('pending');
    expect(component.statusClass(2)).toContain('rejected');
    expect(component.authorLabel(component.comments[0])).toBe('-');

    component.statusFilter = 0;
    component.load();
    expect(http.get).toHaveBeenCalledWith('comment/getCommentList', expect.objectContaining({
      params: expect.objectContaining({ status: 0 }),
    }));

    component.approve('c1');
    expect(http.put).toHaveBeenCalledWith('comment/approveComment?id=c1', null, expect.anything());
    component.reject('c1');
    expect(http.put).toHaveBeenCalledWith('comment/rejectComment?id=c1', null, expect.anything());
  });

  it('数据洞察页计算访问列表最大值并兼容空数据', () => {
    const analyticsService = {
      getOverview: vi.fn(() =>
        of({
          data: {
            generatedAt: '',
            kpis: {
              articles: 1,
              comments: 2,
              diaries: 3,
              users: 4,
              pictures: 5,
              totalHeat: 6,
              todayArticles: 1,
              todayComments: 1,
              weekComments: 2,
              pv: 10,
              uv: 4,
              todayPv: 2,
              todayUv: 1,
            },
            trend: [],
            visitTrend: [{ date: '2026-01-01', pv: 10, uv: 4 }],
            topPages: [{ path: '/blog', count: 6 }],
            referrers: [{ name: 'direct', count: 3 }],
            devices: [{ name: 'desktop', count: 5 }],
            topArticles: [],
            types: [{ name: '技术', value: 2 }],
          },
        })
      ),
    };
    const { component } = setup(() => new AnalyticsComponent(), createHttp(), [
      { provide: AnalyticsService, useValue: analyticsService },
    ]);
    component.load(7);
    expect(component.overview?.kpis.pv).toBe(10);
    expect(component.maxVisitCount(component.overview?.topPages)).toBe(6);
    expect(component.maxVisitCount()).toBe(1);
    component.onResize();
    component.ngOnDestroy();
  });
});
