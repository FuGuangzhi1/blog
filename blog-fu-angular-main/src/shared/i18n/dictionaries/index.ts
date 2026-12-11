// 新增人：fgz
// 新增时间：2026-12-10 18:15
// 新增内容：汇总四种语言词典，供 I18nService 与单测使用。
import { zh } from "./zh";
import { en } from "./en";
import { de } from "./de";
import { ja } from "./ja";

export const dictionaries = { zh, en, de, ja };
