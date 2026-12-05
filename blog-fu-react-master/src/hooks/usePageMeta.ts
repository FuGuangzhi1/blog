import { useEffect } from "react";

// 新增人：fgz
// 新增时间：2026-12-05 16:30
// 新增内容：页面级 SEO meta 管理。按路由更新 title、description、canonical 与 Open Graph，
//           配合 BrowserRouter 让文章详情拥有可分享、可被抓取的真实 URL。
const SITE_NAME = "Blog-小付同学";

export interface PageMeta {
  title?: string;
  description?: string;
  type?: "website" | "article";
}

function upsertMeta(attr: "name" | "property", key: string, content?: string): void {
  const selector = `meta[${attr}="${key}"]`;
  let element = document.head.querySelector<HTMLMetaElement>(selector);
  if (!content) {
    element?.remove();
    return;
  }
  if (!element) {
    element = document.createElement("meta");
    element.setAttribute(attr, key);
    document.head.appendChild(element);
  }
  element.setAttribute("content", content);
}

function upsertCanonical(url: string): void {
  let link = document.head.querySelector<HTMLLinkElement>('link[rel="canonical"]');
  if (!link) {
    link = document.createElement("link");
    link.rel = "canonical";
    document.head.appendChild(link);
  }
  link.href = url;
}

export function usePageMeta({ title, description, type = "website" }: PageMeta): void {
  useEffect(() => {
    const fullTitle = title ? `${title} | ${SITE_NAME}` : SITE_NAME;
    const url = window.location.href;
    document.title = fullTitle;
    upsertMeta("name", "description", description);
    upsertMeta("property", "og:type", type);
    upsertMeta("property", "og:title", fullTitle);
    upsertMeta("property", "og:description", description);
    upsertMeta("property", "og:url", url);
    upsertCanonical(url);
  }, [title, description, type]);
}
