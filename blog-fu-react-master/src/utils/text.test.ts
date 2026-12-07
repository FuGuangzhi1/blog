import { describe, expect, it } from "vitest";
import { stripMarkdown } from "./text";

// 新增人：fgz
// 新增时间：2026-12-05 17:51
// 新增内容：Markdown 摘要工具单测，确保列表卡片与 SEO description 不出现标记符号。
describe("stripMarkdown", () => {
  it("移除代码块、行内代码、图片与链接标记", () => {
    const markdown = [
      "# 标题",
      "",
      "```ts",
      "const a = 1;",
      "```",
      "正文 `inline` 内容，[链接](https://example.com)，![图片](/a.png)",
    ].join("\n");

    const text = stripMarkdown(markdown);

    expect(text).not.toContain("```");
    expect(text).not.toContain("`");
    expect(text).not.toContain("https://example.com");
    expect(text).not.toContain("/a.png");
    expect(text).toContain("链接");
    expect(text).toContain("正文");
  });

  it("压缩多余空白并去掉首尾空格", () => {
    expect(stripMarkdown("  **加粗**   文本 \n\n 末尾 ")).toBe("加粗 文本 末尾");
  });

  it("空内容返回空字符串", () => {
    expect(stripMarkdown()).toBe("");
    expect(stripMarkdown("")).toBe("");
  });
});
