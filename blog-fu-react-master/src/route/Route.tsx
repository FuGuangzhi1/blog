import { lazy, Suspense } from "react";
import { Spin } from "antd";
import { useRoutes } from "react-router-dom";
import { NotFound } from "../components/404/NotFound";
import { Blog } from "../components/blog/Blog";
import Home from "../components/home/Home";
import Main from "../components/main/Main";
import Creation from "../components/creation/Creation";
import Eggs from "../components/eggs/Eggs";
import WhackAMole from "../components/ikun/WhackAMole";
import Login from "../components/login/Login";
import { RequireAuth } from "../auth/RequireAuth";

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

const EditorFallback = () => (
  <div style={{ padding: "80px 0", textAlign: "center" }}>
    <Spin size="large" />
  </div>
);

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
          element: <Blog />,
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
        {
          path: "creation",
          element: (
            <RequireAuth>
              <Creation />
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
          element: <Eggs />,
        },
        {
          path: "whackAMole",
          element: <WhackAMole />,
        },
      ],
    },
    {
      path: "/login",
      element: <Login />,
    },
    { path: "*", element: <NotFound /> },
  ]);
}
