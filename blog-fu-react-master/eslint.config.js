import js from "@eslint/js";
import { defineConfig } from "eslint/config";
import reactHooks from "eslint-plugin-react-hooks";
import tseslint from "typescript-eslint";

// 修改人：fgz
// 修改时间：2026-12-10 22:50
// 修改内容：ESLint 8 升级到 10 的 flat config，移除已 EOL 的旧配置与依赖链漏洞。
export default defineConfig([
  {
    ignores: ["build/", "coverage/", "node_modules/", "playwright-report/", "test-results/"],
  },
  {
    files: ["**/*.{ts,tsx}"],
    extends: [js.configs.recommended, ...tseslint.configs.recommended, reactHooks.configs.flat.recommended],
    rules: {
      // TypeScript 已负责标识符检查；浏览器全局变量不再逐个声明。
      "no-undef": "off",
      // 现有页面在 effect 中先置 loading 再请求，属于该规则的建议范围而非缺陷；保留为技术债。
      "react-hooks/set-state-in-effect": "off",
      // 现有 tRef 同步与事件回调中的 Date.now 是成熟写法；React Compiler 规则暂不启用。
      "react-hooks/refs": "off",
      "react-hooks/purity": "off",
      "react-hooks/preserve-manual-memoization": "off",
      "no-console": ["warn", { allow: ["warn", "error"] }],
      "@typescript-eslint/no-explicit-any": "warn",
      "@typescript-eslint/no-unused-vars": [
        "warn",
        { argsIgnorePattern: "^_", varsIgnorePattern: "^_" },
      ],
    },
  },
]);
