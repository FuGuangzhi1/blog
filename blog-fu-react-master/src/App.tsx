import './App.scss';
import './theme/theme.scss';
import { useEffect, type ReactNode } from 'react';
import { BrowserRouter, useNavigate } from 'react-router-dom';
import { ConfigProvider } from 'antd';
import zhCN from 'antd/locale/zh_CN';
import enUS from 'antd/locale/en_US';
import deDE from 'antd/locale/de_DE';
import jaJP from 'antd/locale/ja_JP';
import RouteConfig from './route/Route';
import { I18nProvider, useI18n } from './i18n/I18nContext';
import { AuthProvider } from './auth/AuthContext';
import { ThemeProvider } from './theme/ThemeContext';
import { LayoutProvider } from './layout/LayoutContext';
import { ErrorBoundary } from './components/error/ErrorBoundary';

// 修改人：fgz 修改时间：2026-12-04 02:04
// 修改内容：应用根部包一层 I18nProvider，全站可切换中英文。
// 修改人：fgz 修改时间：2026-12-04 10:21
// 修改内容：再包一层 AuthProvider，登录态供顶栏、路由守卫和创作中心共享。
// 修改人：fgz 修改时间：2026-12-04 10:54
// 修改内容：接入 ThemeProvider（浅色/深色/跟随系统 + 主题色），并让 antd 组件跟随中英文语言包。
// 修改人：fgz 修改时间：2026-12-04 11:48
// 修改内容：接入 LayoutProvider，提供顶部/侧边/混合三种导航布局与宽度、圆角、密度等动态配置。
function AntdLocaleProvider({ children }: { children: ReactNode }) {
  const { lang } = useI18n();
  return (
    <ConfigProvider
      locale={lang === 'zh' ? zhCN : lang === 'de' ? deDE : lang === 'ja' ? jaJP : enUS}
    >
      {children}
    </ConfigProvider>
  );
}

// 新增人：fgz
// 新增时间：2026-12-05 16:35
// 新增内容：HashRouter 迁移到 BrowserRouter 后，旧版 #/blog?articleId=xxx 链接自动跳转到
//           /blog/xxx，避免已分享的链接失效。
function LegacyHashRedirect() {
  const navigate = useNavigate();

  useEffect(() => {
    const hash = window.location.hash;
    if (!hash.startsWith('#/')) {
      return;
    }
    const raw = hash.slice(1);
    const url = new URL(raw, window.location.origin);
    const articleId = url.searchParams.get('articleId');
    url.searchParams.delete('articleId');
    const path = articleId ? `/blog/${articleId}` : url.pathname;
    const search = url.searchParams.toString();
    const target = `${path}${search ? `?${search}` : ''}`;
    window.history.replaceState(null, '', target);
    navigate(target, { replace: true });
  }, [navigate]);

  return null;
}

export default function App() {
  return (
    <ThemeProvider>
      <LayoutProvider>
        <I18nProvider>
          <AntdLocaleProvider>
            <AuthProvider>
              <BrowserRouter>
                <LegacyHashRedirect />
                <ErrorBoundary>
                  <RouteConfig />
                </ErrorBoundary>
              </BrowserRouter>
            </AuthProvider>
          </AntdLocaleProvider>
        </I18nProvider>
      </LayoutProvider>
    </ThemeProvider>
  );
}
