import { beforeAll, expect, test, vi } from 'vitest';
import { fireEvent, render, screen } from '@testing-library/react';
import { Blog } from './Blog';
import { I18nProvider } from '../../i18n/I18nContext';
import { AuthProvider } from '../../auth/AuthContext';
import { MemoryRouter } from 'react-router-dom';

// 新增人：fgz 新增时间：2026-12-04 21:04
// 新增内容：文章列表单测，mock 接口返回并验证标题渲染。
beforeAll(() => {
  window.matchMedia = window.matchMedia || ((query: string) => ({
    matches: false, media: query, onchange: null,
    addListener: () => undefined, removeListener: () => undefined,
    addEventListener: () => undefined, removeEventListener: () => undefined,
    dispatchEvent: () => false,
  })) as unknown as typeof window.matchMedia;
});

test('加载并展示文章标题', async () => {
  const fetchMock = vi.spyOn(globalThis, 'fetch').mockImplementation(async (input: RequestInfo | URL) => {
    const url = String(input);
    const body = url.includes('getArticleTypes') || url.includes('getArticleArchive')
      ? { data: [] }
      : url.includes('getCommentList') || url.includes('getRelatedArticles')
        ? { data: { total: 0, items: [] } }
        : {
            data: {
              total: 1,
              items: [
                {
                  id: '1',
                  title: '单元测试文章',
                  heat: 3,
                  articleTypeName: '技术',
                  createTime: '2026-12-04T10:00:00',
                },
              ],
            },
          };
    return {
      ok: true,
      status: 200,
      headers: new Headers({ 'Content-Type': 'application/json' }),
      json: async () => body,
    } as Response;
  });

  render(
    <I18nProvider>
      <AuthProvider>
        <MemoryRouter>
          <Blog />
        </MemoryRouter>
      </AuthProvider>
    </I18nProvider>
  );

  expect(await screen.findByText('单元测试文章')).toBeTruthy();
  fetchMock.mockRestore();
});

test('搜索、归档与分页交互', async () => {
  const fetchMock = vi.spyOn(globalThis, 'fetch').mockImplementation(async (input: RequestInfo | URL) => {
    const url = String(input);
    let body: unknown = { data: { total: 0, items: [] } };
    if (url.includes('getArticleTypes')) {
      body = { data: [{ id: 't1', name: '技术' }] };
    } else if (url.includes('getArticleArchive')) {
      body = { data: [{ year: 2026, month: 1, count: 2 }] };
    } else if (url.includes('getArticleList')) {
      body = {
        data: {
          total: 20,
          items: [
            { id: 'a1', title: '交互文章', heat: 1, articleTypeName: '技术', createTime: '2026-01-01T00:00:00' },
          ],
        },
      };
    }
    return {
      ok: true,
      status: 200,
      headers: new Headers({ 'Content-Type': 'application/json' }),
      json: async () => body,
      text: async () => JSON.stringify(body),
      blob: async () => new Blob([JSON.stringify(body)]),
    } as Response;
  });

  const { container } = render(
    <I18nProvider>
      <AuthProvider>
        <MemoryRouter>
          <Blog />
        </MemoryRouter>
      </AuthProvider>
    </I18nProvider>
  );

  expect(await screen.findByText('交互文章')).toBeTruthy();
  const search = container.querySelector('.blog-search input') as HTMLInputElement;
  fireEvent.change(search, { target: { value: '交互' } });
  fireEvent.keyDown(search, { key: 'Enter', code: 'Enter', keyCode: 13 });

  fireEvent.click(screen.getByText(/归档/));
  expect(await screen.findByText('2026-01')).toBeTruthy();
  fireEvent.click(screen.getByText('2026-01'));

  const pageButton = container.querySelector('.ant-pagination-item-2') as HTMLElement;
  fireEvent.click(pageButton);
  fetchMock.mockRestore();
});
