// @ts-check
const eslint = require("@eslint/js");
const { defineConfig } = require("eslint/config");
const tseslint = require("typescript-eslint");
const angular = require("angular-eslint");

// 修改人：fgz
// 修改时间：2026-12-04 20:30
// 修改内容：接入 Angular ESLint。项目里存在大量历史代码与旧模板写法，
//           迁移类/风格类规则先降为 warn 或关闭，保留真正的错误规则作为门禁。
module.exports = defineConfig([
  {
    files: ["**/*.ts"],
    extends: [
      eslint.configs.recommended,
      tseslint.configs.recommended,
      tseslint.configs.stylistic,
      angular.configs.tsRecommended,
    ],
    processor: angular.processInlineTemplates,
    rules: {
      // 修改人：fgz
      // 修改时间：2026-12-04 17:45
      // 修改内容：any 与 console 从“关闭”改为 warn，作为技术债清单显示但不阻塞构建；
      //           后续新增代码不应继续增加告警数量。
      "@typescript-eslint/no-explicit-any": "warn",
      "no-console": ["warn", { allow: ["warn", "error"] }],
      "@typescript-eslint/no-unused-vars": ["warn", { argsIgnorePattern: "^_", varsIgnorePattern: "^_", caughtErrorsIgnorePattern: "^_" }],
      "@typescript-eslint/no-empty-function": "off",
      "@typescript-eslint/no-inferrable-types": "off",
      "@typescript-eslint/array-type": "off",
      "@typescript-eslint/no-unused-expressions": "warn",
      "@typescript-eslint/consistent-indexed-object-style": "off",
      // Angular 迁移类建议不阻塞构建
      "@angular-eslint/prefer-standalone": "off",
      "@angular-eslint/prefer-inject": "off",
      "@angular-eslint/no-empty-lifecycle-method": "off",
      "@angular-eslint/component-selector": "warn",
      "@angular-eslint/directive-selector": "warn",
      // 代码风格类
      "no-useless-escape": "warn",
      "no-var": "warn",
      "no-useless-assignment": "off",
      "no-empty": ["warn", { allowEmptyCatch: true }],
    },
  },
  {
    files: ["**/*.html"],
    extends: [
      angular.configs.templateRecommended,
      angular.configs.templateAccessibility,
    ],
    rules: {
      "@angular-eslint/template/prefer-control-flow": "off",
      "@angular-eslint/template/click-events-have-key-events": "warn",
      "@angular-eslint/template/interactive-supports-focus": "warn",
      "@angular-eslint/template/label-has-associated-control": "warn",
      "@angular-eslint/template/alt-text": "warn",
    },
  },
]);
