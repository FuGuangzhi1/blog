import { lazy, Suspense } from "react";
import { Spin } from "antd";
import { useRoutes } from "react-router-dom";
import { NotFound } from "../components/404/NotFound";
import Home from "../components/home/Home";
import Main from "../components/main/Main";
import { RequireAuth } from "../auth/RequireAuth";
import { useI18n } from "../i18n/I18nContext";

// 新增人：fgz
// 新增时间：2026-12-07 11:30
// 新增内容：文章列表、创作中心、登录页改为路由懒加载，把 antd 的 Table/Form/Select/Pagination
//           从首屏主包移到对应路由 chunk，降低公开首页的初始下载量。
const BlogPage = lazy(() =>
  import("../components/blog/Blog").then((module) => ({ default: module.Blog }))
);
const CreationPage = lazy(() => import("../components/creation/Creation"));
const LoginPage = lazy(() => import("../components/login/Login"));
const ForgotPasswordPage = lazy(() => import("../components/login/ForgotPassword"));

// 新增人：fgz
// 新增时间：2026-12-04 10:28
// 新增内容：Markdown 编辑器体积较大，按路由懒加载，避免公开页面首屏加载编辑器代码。
const ArticleEditor = lazy(() => import("../components/creation/ArticleEditor"));

// 新增人：fgz
// 新增时间：2026-12-04 11:25
// 新增内容：公开日记、相册、关于页按路由懒加载。
const DiaryPage = lazy(() => import("../components/diary/Diary"));
const GalleryPage = lazy(() => import("../components/gallery/Gallery"));
const AboutPage = lazy(() => import("../components/about/About"));
const ArticleDetailPage = lazy(() => import("../components/blog/ArticleDetail"));

// 新增人：fgz
// 新增时间：2026-12-05 16:35
// 新增内容：彩蛋页改为路由懒加载，qrcode/rxjs 等依赖不再进入首屏主包。
const EggsPage = lazy(() => import("../components/eggs/Eggs"));
const WhackAMolePage = lazy(() => import("../components/ikun/WhackAMole"));

// 新增人：fgz
// 新增时间：2026-12-21 18:10
// 新增内容：收藏夹、阅读历史、友情链接页按路由懒加载。
const FavoritesPage = lazy(() => import("../components/blog/Favorites"));
const ReadingHistoryPage = lazy(() => import("../components/blog/ReadingHistory"));
const FriendLinksPage = lazy(() => import("../components/blog/FriendLinks"));
// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：生活助手（待办 + 习惯打卡）按路由懒加载。
const LifePage = lazy(() => import("../components/life/Life"));
// 新增人：fgz
// 新增时间：2026-12-25 09:30
// 新增内容：聊天室与好友私聊页按路由懒加载。
const ChatPage = lazy(() => import("../components/chat/Chat"));

const EditorFallback = () => {
  const { t } = useI18n();
  return (
    <div
      role="status"
      aria-live="polite"
      aria-label={t("common.loading")}
      style={{ padding: "80px 0", textAlign: "center" }}
    >
      <Spin size="large" />
      <span className="sr-only">{t("common.loading")}</span>
    </div>
  );
};

// 修改人：fgz
// 修改时间：2026-12-04 10:28
// 修改内容：1) 新增登录页路由；2) 创作中心、写文章、编辑文章加登录守卫；
//           3) 路由元素统一改成 JSX，避免每个组件都被当成普通函数调用。
export default function Route() {
  return useRoutes([
    {
      path: "/",
      element: <Home />,
      children: [
        {
          path: "/",
          element: <Main />,
        },
        {
          path: "main",
          element: <Main />,
        },
        {
          path: "blog",
          element: (
            <Suspense fallback={<EditorFallback />}>
              <BlogPage />
            </Suspense>
          ),
        },
        // 新增人：fgz 新增时间：2026-12-05 16:35 新增内容：文章独立详情路由，便于分享与 SEO。
        {
          path: "blog/:id",
          element: (
            <Suspense fallback={<EditorFallback />}>
              <ArticleDetailPage />
            </Suspense>
          ),
        },
        {
          path: "diary",
          element: (
            <Suspense fallback={<EditorFallback />}>
              <DiaryPage />
            </Suspense>
          ),
        },
        {
          path: "gallery",
          element: (
            <Suspense fallback={<EditorFallback />}>
              <GalleryPage />
            </Suspense>
          ),
        },
        {
          path: "about",
          element: (
            <Suspense fallback={<EditorFallback />}>
              <AboutPage />
            </Suspense>
          ),
        },
        // 新增人：fgz
        // 新增时间：2026-12-21 18:10
        // 新增内容：友情链接页公开访问；收藏夹与阅读历史需要登录。
        {
          path: "links",
          element: (
            <Suspense fallback={<EditorFallback />}>
              <FriendLinksPage />
            </Suspense>
          ),
        },
        {
          path: "favorites",
          element: (
            <RequireAuth>
              <Suspense fallback={<EditorFallback />}>
                <FavoritesPage />
              </Suspense>
            </RequireAuth>
          ),
        },
        {
          path: "history",
          element: (
            <RequireAuth>
              <Suspense fallback={<EditorFallback />}>
                <ReadingHistoryPage />
              </Suspense>
            </RequireAuth>
          ),
        },
        // 新增人：fgz
        // 新增时间：2026-12-24 11:00
        // 新增内容：生活助手页面，需要登录访问。
        {
          path: "life",
          element: (
            <RequireAuth>
              <Suspense fallback={<EditorFallback />}>
                <LifePage />
              </Suspense>
            </RequireAuth>
          ),
        },
        // 新增人：fgz
        // 新增时间：2026-12-25 09:30
        // 新增内容：聊天页面，需要登录访问。
        {
          path: "chat",
          element: (
            <RequireAuth>
              <Suspense fallback={<EditorFallback />}>
                <ChatPage />
              </Suspense>
            </RequireAuth>
          ),
        },
        {
          path: "creation",
          element: (
            <RequireAuth>
              <Suspense fallback={<EditorFallback />}>
                <CreationPage />
              </Suspense>
            </RequireAuth>
          ),
        },
        {
          path: "creation/new",
          element: (
            <RequireAuth>
              <Suspense fallback={<EditorFallback />}>
                <ArticleEditor />
              </Suspense>
            </RequireAuth>
          ),
        },
        {
          path: "creation/edit/:id",
          element: (
            <RequireAuth>
              <Suspense fallback={<EditorFallback />}>
                <ArticleEditor />
              </Suspense>
            </RequireAuth>
          ),
        },
        {
          path: "eggs",
          element: (
            <Suspense fallback={<EditorFallback />}>
              <EggsPage />
            </Suspense>
          ),
        },
        {
          path: "whackAMole",
          element: (
            <Suspense fallback={<EditorFallback />}>
              <WhackAMolePage />
            </Suspense>
          ),
        },
      ],
    },
    {
      path: "/login",
      element: (
        <Suspense fallback={<EditorFallback />}>
          <LoginPage />
        </Suspense>
      ),
    },
    {
      path: "/forgot-password",
      element: (
        <Suspense fallback={<EditorFallback />}>
          <ForgotPasswordPage />
        </Suspense>
      ),
    },
    { path: "*", element: <NotFound /> },
  ]);
}
