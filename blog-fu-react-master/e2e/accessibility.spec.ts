import AxeBuilder from "@axe-core/playwright";
import { expect, test } from "@playwright/test";
import { rewriteLocalPort } from "./rewriteLocalPort";

// 新增人：fgz
// 新增时间：2026-12-10 22:20
// 新增内容：React 首页/文章页与 Angular 登录页的 axe 无障碍扫描，阻断 critical/serious 问题。
async function expectNoSeriousViolations(page: Parameters<typeof AxeBuilder>[0]["page"], tags: string[]) {
  const results = await new AxeBuilder({ page }).withTags(tags).analyze();
  const serious = results.violations.filter(
    (violation) => violation.impact === "critical" || violation.impact === "serious"
  );
  expect(serious, serious.map((item) => `${item.id}: ${item.help}`).join("\n")).toEqual([]);
}

// 新增人：fgz 新增时间：2026-12-10 22:30 新增内容：无障碍扫描同样把 API 请求转发到 E2E 专用端口。
test.beforeEach(async ({ page }) => {
  const port = process.env.E2E_API_PORT;
  if (!port) return;
  // 修改人：fgz
  // 修改时间：2026-12-22 09:40
  // 修改内容：端口重写收敛到仅处理 localhost 的辅助函数。
  await page.route("http://localhost:1000/**", (route) => {
    const incoming = route.request().url();
    return route.continue({ url: rewriteLocalPort(incoming, "1000", port) });
  });
});

test.describe("无障碍扫描", () => {
  test("React 首页无 critical/serious 问题", async ({ page }) => {
    await page.goto("/main");
    await page.waitForLoadState("networkidle");
    await expectNoSeriousViolations(page, ["wcag2a", "wcag2aa"]);
  });

  test("Angular 登录页无 critical/serious 问题", async ({ page }) => {
    await page.goto("http://localhost:4200/#/index");
    await page.waitForLoadState("networkidle");
    await expectNoSeriousViolations(page, ["wcag2a", "wcag2aa"]);
  });
});
