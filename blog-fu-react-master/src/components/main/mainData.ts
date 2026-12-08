import { Avatar } from "antd";
import type { Translate } from "../../i18n/I18nContext";

// 修改人：fgz
// 修改时间：2026-12-08 13:30
// 修改内容：示例作者与留言改为 i18n key，通过传入的 t 生成，避免界面出现硬编码中文。
export function getGuestData(t: Translate) {
  return [
    {
      author: t("main.guest1Name"),
      avatar: Avatar,
      content: t("main.guest1Text"),
    },
    {
      author: t("main.guest2Name"),
      avatar: Avatar,
      content: t("main.guest2Text"),
    },
    {
      author: t("main.guest3Name"),
      avatar: Avatar,
      content: t("main.guest3Text"),
    },
  ];
}

export const click = (url: string) => {
  window.open(url);
};
