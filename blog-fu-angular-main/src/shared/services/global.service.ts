import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class GlobalService {
  // 修改人：fgz
  // 修改时间：2026-12-10 17:39
  // 修改内容：布尔值改为计数器，两个并发请求时先完成的 finalize 不会提前隐藏全局加载遮罩。
  private loadingCount = 0;

  /**
   * Global Loading
   */
  public get isLoading(): boolean {
    return this.loadingCount > 0;
  }

  public beginLoading(): void {
    this.loadingCount += 1;
  }

  public endLoading(): void {
    this.loadingCount = Math.max(0, this.loadingCount - 1);
  }

  constructor() {}
}
