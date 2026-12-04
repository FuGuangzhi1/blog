import { expect, it } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { I18nProvider, useI18n } from './I18nContext';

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
});
