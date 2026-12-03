//获取两个数之间的随机数
export const getRandom = (from: number, to: number) => Math.floor(Math.random() * (to - from + 1)) + from;

