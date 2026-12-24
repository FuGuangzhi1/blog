import { DatePipe, NgClass, NgIf } from '@angular/common';
import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzSpinComponent } from 'ng-zorro-antd/spin';
import { SystemStatus, SystemStatusService } from 'src/shared/services/system-status.service';
import { TranslatePipe } from '../../../shared/i18n/translate.pipe';

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：系统状态监控页。展示运行时长、内存/GC、数据库延迟、业务数据量、
//           AI/邮件配置与定时发布任务最近运行情况，支持手动刷新与每 30 秒自动刷新。
@Component({
  selector: 'app-system-status',
  templateUrl: './systemStatus.component.html',
  styleUrls: ['./systemStatus.component.scss'],
  imports: [DatePipe, NgClass, NgIf, NzButtonComponent, NzSpinComponent, TranslatePipe],
})
export class SystemStatusComponent implements OnInit, OnDestroy {
  private readonly statusService = inject(SystemStatusService);
  private timer: ReturnType<typeof setInterval> | null = null;

  public loading = false;
  public status: SystemStatus | null = null;
  public lastLoaded: Date | null = null;

  public ngOnInit(): void {
    this.load();
    this.timer = setInterval(() => this.load(), 30_000);
  }

  public ngOnDestroy(): void {
    if (this.timer !== null) {
      clearInterval(this.timer);
      this.timer = null;
    }
  }

  public load(): void {
    this.loading = true;
    this.statusService
      .getStatus()
      .pipe(finalize(() => (this.loading = false)))
      .subscribe({
        next: ({ data }) => {
          this.status = data ?? null;
          this.lastLoaded = new Date();
        },
        error: () => (this.status = null),
      });
  }

  public formatUptime(totalSeconds?: number): string {
    const seconds = Math.max(0, Math.floor(totalSeconds ?? 0));
    const days = Math.floor(seconds / 86400);
    const hours = Math.floor((seconds % 86400) / 3600);
    const minutes = Math.floor((seconds % 3600) / 60);
    const secs = seconds % 60;
    const pad = (value: number): string => String(value).padStart(2, '0');
    const clock = `${pad(hours)}:${pad(minutes)}:${pad(secs)}`;
    return days > 0 ? `${days}d ${clock}` : clock;
  }
}
