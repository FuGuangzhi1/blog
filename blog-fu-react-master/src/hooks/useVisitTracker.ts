import { useEffect } from "react";
import { useLocation } from "react-router-dom";
import { trackVisit } from "../services/site";

// 新增人：fgz
// 新增时间：2026-12-21 18:10
// 新增内容：前台路由访问埋点。跳过创作中心与测试环境，失败静默不打扰用户。
export function useVisitTracker(): void {
  const location = useLocation();

  useEffect(() => {
    if (import.meta.env.MODE === "test") {
      return;
    }
    if (location.pathname.startsWith("/creation")) {
      return;
    }
    trackVisit(location.pathname);
  }, [location.pathname]);
}
