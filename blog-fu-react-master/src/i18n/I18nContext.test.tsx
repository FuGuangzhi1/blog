import { expect, it } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { I18nProvider, useI18n, DICTIONARY } from './I18nContext';

// 新增人：fgz 新增时间：2026-12-04 21:00
// 新增内容：国际化上下文单测，覆盖默认中文与切换英文。
function Probe() {
  const { t, setLang } = useI18n();
  return (
    <div>
      <span>{t('nav.blog')}</span>
      <button type="button" onClick={() => setLang('en')}>en</button>
    </div>
  );
}

it('默认中文，切换后显示英文', async () => {
  render(
    <I18nProvider>
      <Probe />
    </I18nProvider>
  );
  expect(screen.getByText('文章')).toBeTruthy();
  await userEvent.click(screen.getByRole('button', { name: 'en' }));
  expect(screen.getByText('Articles')).toBeTruthy();
  // 新增人：fgz 新增时间：2026-12-07 11:47 新增内容：切换语言时同步 html lang，读屏与搜索引擎可识别。
  expect(document.documentElement.lang).toBe('en');
});


it('支持德语和日语核心文案', async () => {
  function LangProbe() {
    const { t, setLang } = useI18n();
    return (
      <div>
        <span>{t('common.loading')}</span>
        <button type="button" onClick={() => setLang('de')}>de</button>
        <button type="button" onClick={() => setLang('ja')}>ja</button>
      </div>
    );
  }
  render(
    <I18nProvider>
      <LangProbe />
    </I18nProvider>
  );
  await userEvent.click(screen.getByRole('button', { name: 'de' }));
  expect(screen.getByText('Wird geladen...')).toBeTruthy();
  await userEvent.click(screen.getByRole('button', { name: 'ja' }));
  expect(screen.getByText('読み込み中...')).toBeTruthy();
});

// 新增人：fgz
// 新增时间：2026-12-08 13:30
// 新增内容：四种语言的词典键集合必须完全一致，防止后续新增文案漏补德/日语。
it('zh/en/de/ja 词典键集合完全一致', () => {
  const zhKeys = Object.keys(DICTIONARY.zh).sort();
  expect(Object.keys(DICTIONARY.en).sort()).toEqual(zhKeys);
  expect(Object.keys(DICTIONARY.de).sort()).toEqual(zhKeys);
  expect(Object.keys(DICTIONARY.ja).sort()).toEqual(zhKeys);
  expect(zhKeys.length).toBeGreaterThan(0);
});
