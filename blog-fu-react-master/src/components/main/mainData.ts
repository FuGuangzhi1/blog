import { Avatar } from "antd";

export const data = [
  {
    author: "黑小虎",
    avatar: Avatar,
    content: "蓝兔，我到底哪里不如虹猫",
  },
  {
    author: "双面龟",
    avatar: Avatar,
    content: "小美美，我是你的粉丝",
  },
  {
    author: "汤姆",
    avatar: Avatar,
    content: "杰瑞还好吗",
  },
];
export const click = (url: string) => {
  window.open(url);
};

