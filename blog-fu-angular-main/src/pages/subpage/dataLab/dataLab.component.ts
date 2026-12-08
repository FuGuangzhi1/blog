import { Component, OnInit, inject } from '@angular/core';
import { saveBlob } from 'src/shared/uilts/url';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { TranslatePipe } from 'src/shared/i18n/translate.pipe';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzWaveDirective } from 'ng-zorro-antd/core/wave';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzCardComponent } from 'ng-zorro-antd/card';
import { NzInputDirective } from 'ng-zorro-antd/input';
import { FormsModule } from '@angular/forms';
import { NzSelectComponent, NzOptionComponent } from 'ng-zorro-antd/select';
import { NgFor, DecimalPipe, DatePipe } from '@angular/common';
import { CdkVirtualScrollViewport, CdkFixedSizeVirtualScroll, CdkVirtualForOf } from '@angular/cdk/scrolling';

interface DataEvent {
  id: number;
  time: string;
  region: string;
  channel: string;
  device: string;
  action: string;
  duration: number;
  status: number;
}

interface Bucket {
  name: string;
  count: number;
}

// 新增人：fgz
// 新增时间：2026-12-05 10:00
// 新增内容：数据实验室。浏览器端生成 10 万条模拟访问事件，演示虚拟滚动、
//           实时筛选/排序、聚合统计与 CSV 导出，作为“大数据操作”示例。
@Component({
    selector: 'app-data-lab',
    templateUrl: './dataLab.component.html',
    styleUrls: ['./dataLab.component.scss'],
    imports: [
        NzSpaceCompactItemDirective,
        NzButtonComponent,
        NzWaveDirective,
        ɵNzTransitionPatchDirective,
        NzCardComponent,
        NzInputDirective,
        FormsModule,
        NzSelectComponent,
        NgFor,
        NzOptionComponent,
        CdkVirtualScrollViewport,
        CdkFixedSizeVirtualScroll,
        CdkVirtualForOf,
        DecimalPipe,
        DatePipe,
        TranslatePipe,
    ],
})
export class DataLabComponent implements OnInit {
  private readonly i18n = inject(I18nService);
  private seed = 20261205;
  // 修改人：fgz 修改时间：2026-12-08 13:30
  // 修改内容：模板需要遍历选项并翻译显示，regions/channels 改为 public；
  //           内部仍用中文值做筛选与导出，仅显示层翻译。
  public readonly regions = ['华东', '华北', '华南', '西南', '海外'];
  public readonly channels = ['搜索引擎', '直接访问', '社交媒体', '邮件订阅', '外链'];
  private readonly devices = ['桌面端', '移动端', '平板'];
  private readonly actions = ['阅读文章', '查看评论', '搜索内容', '打开图库', '订阅 RSS'];
  private readonly statuses = [200, 200, 200, 200, 201, 301, 404, 500];
  // 新增人：fgz 新增时间：2026-12-08 13:30
  // 新增内容：模拟数据的中文取值到 i18n key 的映射，界面上按当前语言显示。
  private readonly labelKeys: Record<string, string> = {
    华东: 'dataLab.region.east',
    华北: 'dataLab.region.north',
    华南: 'dataLab.region.south',
    西南: 'dataLab.region.southwest',
    海外: 'dataLab.region.overseas',
    搜索引擎: 'dataLab.channel.search',
    直接访问: 'dataLab.channel.direct',
    社交媒体: 'dataLab.channel.social',
    邮件订阅: 'dataLab.channel.email',
    外链: 'dataLab.channel.backlink',
    桌面端: 'dataLab.device.desktop',
    移动端: 'dataLab.device.mobile',
    平板: 'dataLab.device.tablet',
    阅读文章: 'dataLab.action.readArticle',
    查看评论: 'dataLab.action.viewComment',
    搜索内容: 'dataLab.action.searchContent',
    打开图库: 'dataLab.action.openGallery',
    '订阅 RSS': 'dataLab.action.subscribeRss',
  };

  public rows: DataEvent[] = [];
  public filtered: DataEvent[] = [];
  public keyword = '';
  public region = '';
  public channel = '';
  public sortBy: 'none' | 'duration' | 'time' = 'none';
  public generationMs = 0;
  public filterMs = 0;
  public generating = false;
  public exporting = false;
  public byRegion: Bucket[] = [];
  public byChannel: Bucket[] = [];
  public averageDuration = 0;

  public ngOnInit(): void {
    this.generate();
  }

  public generate(count = 100000): void {
    this.generating = true;
    setTimeout(() => {
      const started = performance.now();
      this.seed = 20261205;
      const now = Date.now();
      const rows: DataEvent[] = new Array(count);
      for (let i = 0; i < count; i++) {
        rows[i] = {
          id: i + 1,
          time: new Date(now - Math.floor(this.random() * 30 * 24 * 3600 * 1000)).toISOString(),
          region: this.regions[Math.floor(this.random() * this.regions.length)],
          channel: this.channels[Math.floor(this.random() * this.channels.length)],
          device: this.devices[Math.floor(this.random() * this.devices.length)],
          action: this.actions[Math.floor(this.random() * this.actions.length)],
          duration: Math.floor(20 + this.random() * 2980),
          status: this.statuses[Math.floor(this.random() * this.statuses.length)],
        };
      }
      this.rows = rows;
      this.generationMs = performance.now() - started;
      this.generating = false;
      this.applyFilters();
    }, 30);
  }

  public applyFilters(): void {
    const started = performance.now();
    const keyword = this.keyword.trim().toLowerCase();
    let result = this.rows.filter((row) => {
      if (this.region && row.region !== this.region) return false;
      if (this.channel && row.channel !== this.channel) return false;
      if (!keyword) return true;
      // 修改人：fgz 修改时间：2026-12-08 13:30
      // 修改内容：除原始中文值外也匹配当前语言显示文案，切换语言后搜索仍然可用。
      return (
        row.action.toLowerCase().includes(keyword) ||
        this.valueLabel(row.action).toLowerCase().includes(keyword) ||
        row.region.toLowerCase().includes(keyword) ||
        this.valueLabel(row.region).toLowerCase().includes(keyword) ||
        row.channel.toLowerCase().includes(keyword) ||
        this.valueLabel(row.channel).toLowerCase().includes(keyword) ||
        row.device.toLowerCase().includes(keyword) ||
        this.valueLabel(row.device).toLowerCase().includes(keyword) ||
        String(row.status).includes(keyword)
      );
    });

    if (this.sortBy === 'duration') {
      result = [...result].sort((a, b) => b.duration - a.duration);
    } else if (this.sortBy === 'time') {
      result = [...result].sort((a, b) => b.time.localeCompare(a.time));
    }

    this.filtered = result;
    this.filterMs = performance.now() - started;
    this.aggregate(result);
  }

  public reset(): void {
    this.keyword = '';
    this.region = '';
    this.channel = '';
    this.sortBy = 'none';
    this.applyFilters();
  }

  public exportCsv(): void {
    if (this.exporting || this.filtered.length === 0) return;
    this.exporting = true;
    setTimeout(() => {
      const header = 'id,time,region,channel,device,action,duration_ms,status\n';
      const lines = new Array<string>(this.filtered.length);
      for (let i = 0; i < this.filtered.length; i++) {
        const row = this.filtered[i];
        lines[i] = `${row.id},${row.time},${row.region},${row.channel},${row.device},${row.action},${row.duration},${row.status}`;
      }
      const blob = new Blob(['\uFEFF' + header + lines.join('\n')], {
        type: 'text/csv;charset=utf-8',
      });
      saveBlob(blob, `blog-events-${this.filtered.length}.csv`);
      this.exporting = false;
    }, 30);
  }

  public trackById = (_index: number, row: DataEvent): number => row.id;

  // 新增人：fgz 新增时间：2026-12-08 13:30
  // 新增内容：把模拟数据里的中文取值翻译为当前语言，找不到映射时原样返回。
  public valueLabel(value: string): string {
    const key = this.labelKeys[value];
    return key ? this.i18n.t(key, value) : value;
  }

  public maxBucket(buckets: Bucket[]): number {
    return Math.max(...buckets.map((x) => x.count), 1);
  }

  private aggregate(rows: DataEvent[]): void {
    const regionMap = new Map<string, number>();
    const channelMap = new Map<string, number>();
    let totalDuration = 0;
    for (const row of rows) {
      regionMap.set(row.region, (regionMap.get(row.region) ?? 0) + 1);
      channelMap.set(row.channel, (channelMap.get(row.channel) ?? 0) + 1);
      totalDuration += row.duration;
    }
    this.byRegion = [...regionMap.entries()]
      .map(([name, count]) => ({ name, count }))
      .sort((a, b) => b.count - a.count);
    this.byChannel = [...channelMap.entries()]
      .map(([name, count]) => ({ name, count }))
      .sort((a, b) => b.count - a.count);
    this.averageDuration = rows.length > 0 ? Math.round(totalDuration / rows.length) : 0;
  }

  private random(): number {
    this.seed = (this.seed * 1664525 + 1013904223) >>> 0;
    return this.seed / 4294967296;
  }
}
