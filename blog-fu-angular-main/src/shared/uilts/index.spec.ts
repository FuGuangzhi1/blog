import { describe, expect, it } from 'vitest';
import {
  accurateAddition,
  accurateDivision,
  accurateMultiplication,
  accurateSubtraction,
  deleteByIndex,
  formatData,
} from './index';

// 新增人：fgz
// 新增时间：2026-12-05 17:51
// 新增内容：公共工具函数单测，覆盖精确运算的小数精度、数组原地删除与响应数据解包。
describe('accurate arithmetic', () => {
  it('加法消除浮点误差', () => {
    expect(accurateAddition(0.1, 0.2)).toBe(0.3);
    expect(accurateAddition(1.005, 2.01)).toBe(3.015);
  });

  it('减法消除浮点误差', () => {
    expect(accurateSubtraction(0.3, 0.1)).toBe(0.2);
    expect(accurateSubtraction(1, 0.9)).toBe(0.1);
  });

  it('乘法消除浮点误差', () => {
    expect(accurateMultiplication(0.1, 0.2)).toBe(0.02);
    expect(accurateMultiplication(1.5, 2)).toBe(3);
  });

  it('除法消除浮点误差', () => {
    expect(accurateDivision(0.3, 0.1)).toBe(3);
    expect(accurateDivision(1, 0.2)).toBe(5);
  });

  it('支持负数运算', () => {
    expect(accurateAddition(-0.1, 0.2)).toBe(0.1);
    expect(accurateSubtraction(-0.3, 0.1)).toBe(-0.4);
  });
});

describe('deleteByIndex', () => {
  it('删除中间元素后保持顺序并缩短数组', () => {
    const list = ['a', 'b', 'c', 'd'];
    deleteByIndex(list, 1);
    expect(list).toEqual(['a', 'c', 'd']);
  });

  it('删除最后一个元素', () => {
    const list = [1, 2, 3];
    deleteByIndex(list, 2);
    expect(list).toEqual([1, 2]);
  });
});

describe('formatData', () => {
  it('直接返回 ResponseResult.data', () => {
    expect(formatData({ message: 'ok', englishMessage: 'ok', total: 1, data: { id: 1 } })).toEqual({
      id: 1,
    });
  });
});
