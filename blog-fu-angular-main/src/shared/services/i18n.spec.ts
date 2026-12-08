import { beforeEach, describe, expect, it } from 'vitest';
import { DICTIONARY, I18nService, Lang } from '../i18n/i18n.service';

// 新增人：fgz 新增时间：2026-12-04 20:48
// 新增内容：国际化服务单测，覆盖中英文切换、回退与语言持久化。
describe('I18nService', () => {
  beforeEach(() => {
    window.localStorage.clear();
  });

  it('默认使用中文', () => {
    const i18n = new I18nService();
    expect(i18n.lang()).toBe('zh');
    expect(i18n.t('layout.logout')).toBe('退出登录');
  });

  it('切换到英文后返回英文文案并持久化', () => {
    const i18n = new I18nService();
    i18n.setLang('en');
    expect(i18n.t('layout.logout')).toBe('Sign out');
    expect(window.localStorage.getItem('lang')).toBe('en');
    expect(document.documentElement.lang).toBe('en');
  });

  it('未知 key 回退到 fallback 或 key 本身', () => {
    const i18n = new I18nService();
    expect(i18n.t('not.exists', 'fallback')).toBe('fallback');
    expect(i18n.t('not.exists')).toBe('not.exists');
  });

  // 新增人：fgz 新增时间：2026-12-08 13:30
  // 新增内容：键覆盖测试，确保 zh/en/de/ja 四份词典键集合完全一致，避免机翻漏键。
  it('四种语言的键集合完全一致', () => {
    const languages: Lang[] = ['zh', 'en', 'de', 'ja'];
    const reference = Object.keys(DICTIONARY.zh).sort();
    expect(reference.length).toBeGreaterThan(0);
    for (const lang of languages) {
      expect(Object.keys(DICTIONARY[lang]).sort()).toEqual(reference);
    }
  });
});


it('德语/日语核心文案可用', () => {
  const i18n = new I18nService();
  i18n.setLang('de');
  expect(i18n.t('common.loading')).toBe('Wird geladen...');
  i18n.setLang('ja');
  expect(i18n.t('common.loading')).toBe('読み込み中...');
  i18n.setLang('zh');
});
