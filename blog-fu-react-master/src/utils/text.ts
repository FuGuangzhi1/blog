// 新增人：fgz
// 新增时间：2026-12-05 16:30
// 新增内容：Markdown 纯文本摘要工具，文章列表卡片与 SEO description 共用。
export function stripMarkdown(text?: string): string {
  if (!text) {
    return "";
  }
  return text
    .replace(/```[\s\S]*?```/g, " ")
    .replace(/`[^`]*`/g, " ")
    .replace(/!\[[^\]]*]\([^)]*\)/g, " ")
    .replace(/\[([^\]]*)]\([^)]*\)/g, "$1")
    .replace(/[#>*_~-]+/g, " ")
    .replace(/\s+/g, " ")
    .trim();
}
