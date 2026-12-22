import { useEffect } from "react";
import { translate } from "../i18n/I18nContext";

// 新增人：fgz
// 新增时间：2026-12-05 16:30
// 新增内容：页面级 SEO meta 管理。按路由更新 title、description、canonical 与 Open Graph，
//           配合 BrowserRouter 让文章详情拥有可分享、可被抓取的真实 URL。
// 修改人：fgz
// 修改时间：2026-12-08 13:30
// 修改内容：站点名后缀改为读取 i18n 词典，浏览器标签标题随当前语言变化。
// 修改人：fgz
// 修改时间：2026-12-21 18:10
// 修改内容：补充 OG 图片/站点名、Twitter Card、文章发布时间、关键词、canonical 与 JSON-LD 结构化数据。

export interface PageMeta {
  title?: string;
  description?: string;
  type?: "website" | "article";
  image?: string;
  publishedTime?: string;
  keywords?: string;
  jsonLd?: Record<string, unknown> | null;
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

function upsertJsonLd(jsonLd?: Record<string, unknown> | null): void {
  const selector = 'script#page-jsonld[type="application/ld+json"]';
  let script = document.head.querySelector<HTMLScriptElement>(selector);
  if (!jsonLd) {
    script?.remove();
    return;
  }
  if (!script) {
    script = document.createElement("script");
    script.id = "page-jsonld";
    script.type = "application/ld+json";
    document.head.appendChild(script);
  }
  script.textContent = JSON.stringify(jsonLd);
}

export function usePageMeta({
  title,
  description,
  type = "website",
  image,
  publishedTime,
  keywords,
  jsonLd,
}: PageMeta): void {
  const siteName = translate("site.name");
  const jsonLdText = jsonLd ? JSON.stringify(jsonLd) : "";
  useEffect(() => {
    const fullTitle = title ? `${title} | ${siteName}` : siteName;
    const url = window.location.href;
    document.title = fullTitle;
    upsertMeta("name", "description", description);
    upsertMeta("name", "keywords", keywords);
    upsertMeta("property", "og:type", type);
    upsertMeta("property", "og:site_name", siteName);
    upsertMeta("property", "og:title", fullTitle);
    upsertMeta("property", "og:description", description);
    upsertMeta("property", "og:url", url);
    upsertMeta("property", "og:image", image);
    upsertMeta("property", "article:published_time", type === "article" ? publishedTime : undefined);
    upsertMeta("name", "twitter:card", image ? "summary_large_image" : "summary");
    upsertMeta("name", "twitter:title", fullTitle);
    upsertMeta("name", "twitter:description", description);
    upsertCanonical(url);
    upsertJsonLd(jsonLdText ? (JSON.parse(jsonLdText) as Record<string, unknown>) : null);
  }, [title, description, type, image, publishedTime, keywords, siteName, jsonLdText]);
}
