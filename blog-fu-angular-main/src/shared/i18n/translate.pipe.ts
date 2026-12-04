import { Pipe, PipeTransform } from '@angular/core';
import { I18nService } from './i18n.service';

// 新增人：fgz
// 新增时间：2026-12-04 01:26
// 新增内容：模板翻译管道，用法：{{ 'article.title' | t }}。
@Pipe({
  standalone: false,
  name: 't',
  pure: false,
})
export class TranslatePipe implements PipeTransform {
  public constructor(private readonly i18n: I18nService) {}

  public transform(key: string): string {
    return this.i18n.t(key);
  }
}
