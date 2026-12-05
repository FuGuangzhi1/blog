import { Component, OnInit } from '@angular/core';
import { saveBlob } from 'src/shared/uilts/url';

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
  standalone: false,
  selector: 'app-data-lab',
  templateUrl: './dataLab.component.html',
  styleUrls: ['./dataLab.component.scss'],
})
export class DataLabComponent implements OnInit {
  private seed = 20261205;
  private readonly regions = ['华东', '华北', '华南', '西南', '海外'];
  private readonly channels = ['搜索引擎', '直接访问', '社交媒体', '邮件订阅', '外链'];
  private readonly devices = ['桌面端', '移动端', '平板'];
  private readonly actions = ['阅读文章', '查看评论', '搜索内容', '打开图库', '订阅 RSS'];
  private readonly statuses = [200, 200, 200, 200, 201, 301, 404, 500];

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
      return (
        row.action.toLowerCase().includes(keyword) ||
        row.region.toLowerCase().includes(keyword) ||
        row.channel.toLowerCase().includes(keyword) ||
        row.device.toLowerCase().includes(keyword) ||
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
