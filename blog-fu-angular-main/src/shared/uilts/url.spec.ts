import { describe, expect, it } from 'vitest';
import { resolveFileUrl } from './url';

// 新增人：fgz
// 新增时间：2026-12-04 17:45
// 新增内容：文件地址解析单测。确保后端相对地址能补全为当前 API 地址，
//           绝对地址/blob/data 地址保持原样，避免切换环境后图片失效。
describe('resolveFileUrl', () => {
  it('空值返回空字符串', () => {
    expect(resolveFileUrl()).toBe('');
    expect(resolveFileUrl(null)).toBe('');
  });

  it('相对地址补全为 API 地址', () => {
    expect(resolveFileUrl('/picture/a.png')).toBe('http://localhost:1000/picture/a.png');
    expect(resolveFileUrl('avatar/b.png')).toBe('http://localhost:1000/avatar/b.png');
  });

  it('绝对地址和 blob/data 地址保持原样', () => {
    expect(resolveFileUrl('https://cdn.example.com/a.png')).toBe('https://cdn.example.com/a.png');
    expect(resolveFileUrl('blob:http://localhost/abc')).toBe('blob:http://localhost/abc');
    expect(resolveFileUrl('data:image/png;base64,AAAA')).toBe('data:image/png;base64,AAAA');
  });
});
