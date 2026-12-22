import {
  AfterViewInit,
  Component,
  ElementRef,
  HostListener,
  OnDestroy,
  OnInit,
  ViewChild,
  inject,
} from '@angular/core';
import * as echarts from 'echarts/core';
import { BarChart, LineChart, PieChart } from 'echarts/charts';
import {
  GridComponent,
  LegendComponent,
  TooltipComponent,
} from 'echarts/components';
import { CanvasRenderer } from 'echarts/renderers';
import { AnalyticsOverview, AnalyticsService } from 'src/shared/services/analytics.service';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { TranslatePipe } from 'src/shared/i18n/translate.pipe';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzSelectComponent, NzOptionComponent } from 'ng-zorro-antd/select';
import { FormsModule } from '@angular/forms';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzWaveDirective } from 'ng-zorro-antd/core/wave';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzSpinComponent } from 'ng-zorro-antd/spin';
import { NgFor, NgClass, NgIf } from '@angular/common';
import { NzCardComponent } from 'ng-zorro-antd/card';
import { NzIconDirective } from 'ng-zorro-antd/icon';
import { NzEmptyComponent } from 'ng-zorro-antd/empty';

// 新增人：fgz
// 新增时间：2026-12-07 12:18
// 新增内容：ECharts 改为按需注册折线/饼图/柱状图 + 网格/提示/图例 + Canvas 渲染器，
//           数据洞察路由的懒加载 chunk 从约 1.15MB 降到按需体积。
echarts.use([
  BarChart,
  LineChart,
  PieChart,
  GridComponent,
  LegendComponent,
  TooltipComponent,
  CanvasRenderer,
]);

// 新增人：fgz
// 新增时间：2026-12-05 10:00
// 新增内容：数据洞察页。用 ECharts 展示真实文章/评论趋势、热度排行与类型分布。
@Component({
    selector: 'app-analytics',
    templateUrl: './analytics.component.html',
    styleUrls: ['./analytics.component.scss'],
    imports: [
        NzSpaceCompactItemDirective,
        NzSelectComponent,
        FormsModule,
        NzOptionComponent,
        NzButtonComponent,
        NzWaveDirective,
        ɵNzTransitionPatchDirective,
        NzSpinComponent,
        NgFor,
        NzCardComponent,
        NgClass,
        NzIconDirective,
        NgIf,
        NzEmptyComponent,
        TranslatePipe,
    ],
})
export class AnalyticsComponent implements OnInit, AfterViewInit, OnDestroy {
  private readonly analyticsService = inject(AnalyticsService);
  // 新增人：fgz 新增时间：2026-12-08 13:30 新增内容：图表图例与系列名按当前语言显示。
  private readonly i18n = inject(I18nService);

  @ViewChild('trendChart') private trendChartEl?: ElementRef<HTMLElement>;
  @ViewChild('typeChart') private typeChartEl?: ElementRef<HTMLElement>;
  @ViewChild('topChart') private topChartEl?: ElementRef<HTMLElement>;
  // 新增人：fgz
  // 新增时间：2026-12-21 18:20
  // 新增内容：访问趋势图表容器（PV/UV）。
  @ViewChild('visitChart') private visitChartEl?: ElementRef<HTMLElement>;

  public loading = false;
  public days = 14;
  public overview: AnalyticsOverview | null = null;

  private trendChart?: echarts.ECharts;
  private typeChart?: echarts.ECharts;
  private topChart?: echarts.ECharts;
  private visitChart?: echarts.ECharts;
  private initialized = false;

  public ngOnInit(): void {
    this.load();
  }

  public ngAfterViewInit(): void {
    this.initialized = true;
    this.renderCharts();
  }

  public ngOnDestroy(): void {
    this.trendChart?.dispose();
    this.typeChart?.dispose();
    this.topChart?.dispose();
    this.visitChart?.dispose();
  }

  @HostListener('window:resize')
  public onResize(): void {
    this.trendChart?.resize();
    this.typeChart?.resize();
    this.topChart?.resize();
    this.visitChart?.resize();
  }

  public load(days = this.days): void {
    this.days = days;
    this.loading = true;
    this.analyticsService.getOverview(days).subscribe({
      next: ({ data }) => {
        this.loading = false;
        this.overview = data ?? null;
        setTimeout(() => this.renderCharts(), 0);
      },
      error: () => {
        this.loading = false;
        this.overview = null;
      },
    });
  }

  public maxTypeValue(): number {
    return Math.max(...(this.overview?.types.map((x) => x.value) ?? [1]), 1);
  }

  // 新增人：fgz
  // 新增时间：2026-12-21 18:20
  // 新增内容：访问来源/页面/设备列表条形宽度计算。
  public maxVisitCount(list?: Array<{ count: number }>): number {
    return Math.max(...(list?.map((item) => item.count) ?? [1]), 1);
  }

  private renderCharts(): void {
    if (!this.initialized || !this.overview) {
      return;
    }
    this.renderTrend();
    this.renderVisitTrend();
    this.renderTypes();
    this.renderTopArticles();
  }

  private renderTrend(): void {
    if (!this.trendChartEl) return;
    this.trendChart ??= echarts.init(this.trendChartEl.nativeElement);
    const trend = this.overview?.trend ?? [];
    this.trendChart.setOption({
      tooltip: { trigger: 'axis' },
      legend: { data: [this.i18n.t('analytics.chartArticles'), this.i18n.t('analytics.chartComments')], top: 0, textStyle: { color: '#8a97aa' } },
      grid: { left: 36, right: 16, top: 38, bottom: 28 },
      xAxis: {
        type: 'category',
        data: trend.map((x) => x.date.slice(5)),
        axisLine: { lineStyle: { color: '#dfe6f0' } },
        axisLabel: { color: '#8a97aa', fontSize: 11 },
      },
      yAxis: {
        type: 'value',
        minInterval: 1,
        splitLine: { lineStyle: { color: '#eef2f8' } },
        axisLabel: { color: '#8a97aa', fontSize: 11 },
      },
      series: [
        {
          name: this.i18n.t('analytics.chartArticles'),
          type: 'line',
          smooth: true,
          symbolSize: 6,
          data: trend.map((x) => x.articles),
          lineStyle: { width: 3, color: '#2563eb' },
          itemStyle: { color: '#2563eb' },
          areaStyle: {
            color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
              { offset: 0, color: 'rgba(37,99,235,.24)' },
              { offset: 1, color: 'rgba(37,99,235,0)' },
            ]),
          },
        },
        {
          name: this.i18n.t('analytics.chartComments'),
          type: 'line',
          smooth: true,
          symbolSize: 6,
          data: trend.map((x) => x.comments),
          lineStyle: { width: 3, color: '#06b6d4' },
          itemStyle: { color: '#06b6d4' },
        },
      ],
    });
  }

  // 新增人：fgz
  // 新增时间：2026-12-21 18:20
  // 新增内容：访问趋势折线图：按天展示 PV 与 UV。
  private renderVisitTrend(): void {
    if (!this.visitChartEl) return;
    this.visitChart ??= echarts.init(this.visitChartEl.nativeElement);
    const trend = this.overview?.visitTrend ?? [];
    this.visitChart.setOption({
      tooltip: { trigger: 'axis' },
      legend: {
        data: [this.i18n.t('analytics.chartPv'), this.i18n.t('analytics.chartUv')],
        top: 0,
        textStyle: { color: '#8a97aa' },
      },
      grid: { left: 36, right: 16, top: 38, bottom: 28 },
      xAxis: {
        type: 'category',
        data: trend.map((x) => x.date.slice(5)),
        axisLine: { lineStyle: { color: '#dfe6f0' } },
        axisLabel: { color: '#8a97aa', fontSize: 11 },
      },
      yAxis: {
        type: 'value',
        minInterval: 1,
        splitLine: { lineStyle: { color: '#eef2f8' } },
        axisLabel: { color: '#8a97aa', fontSize: 11 },
      },
      series: [
        {
          name: this.i18n.t('analytics.chartPv'),
          type: 'line',
          smooth: true,
          symbolSize: 6,
          data: trend.map((x) => x.pv),
          lineStyle: { width: 3, color: '#f59e0b' },
          itemStyle: { color: '#f59e0b' },
        },
        {
          name: this.i18n.t('analytics.chartUv'),
          type: 'line',
          smooth: true,
          symbolSize: 6,
          data: trend.map((x) => x.uv),
          lineStyle: { width: 3, color: '#10b981' },
          itemStyle: { color: '#10b981' },
        },
      ],
    });
  }

  private renderTypes(): void {
    if (!this.typeChartEl) return;
    this.typeChart ??= echarts.init(this.typeChartEl.nativeElement);
    this.typeChart.setOption({
      tooltip: { trigger: 'item' },
      legend: { bottom: 0, textStyle: { color: '#8a97aa' } },
      color: ['#2563eb', '#06b6d4', '#f59e0b', '#8b5cf6', '#10b981', '#ef4444'],
      series: [
        {
          type: 'pie',
          radius: ['48%', '70%'],
          center: ['50%', '44%'],
          avoidLabelOverlap: true,
          itemStyle: { borderColor: '#fff', borderWidth: 3, borderRadius: 6 },
          label: { color: '#64748b', fontSize: 11 },
          data: this.overview?.types ?? [],
        },
      ],
    });
  }

  private renderTopArticles(): void {
    if (!this.topChartEl) return;
    this.topChart ??= echarts.init(this.topChartEl.nativeElement);
    const items = [...(this.overview?.topArticles ?? [])].reverse();
    this.topChart.setOption({
      tooltip: { trigger: 'axis', axisPointer: { type: 'shadow' } },
      grid: { left: 8, right: 26, top: 10, bottom: 8, containLabel: true },
      xAxis: {
        type: 'value',
        splitLine: { lineStyle: { color: '#eef2f8' } },
        axisLabel: { color: '#8a97aa', fontSize: 11 },
      },
      yAxis: {
        type: 'category',
        data: items.map((x) => (x.title ?? '').slice(0, 14)),
        axisLine: { show: false },
        axisTick: { show: false },
        axisLabel: { color: '#64748b', fontSize: 11 },
      },
      series: [
        {
          type: 'bar',
          data: items.map((x) => x.heat),
          barWidth: 14,
          itemStyle: {
            borderRadius: [0, 8, 8, 0],
            color: new echarts.graphic.LinearGradient(0, 0, 1, 0, [
              { offset: 0, color: '#2563eb' },
              { offset: 1, color: '#06b6d4' },
            ]),
          },
        },
      ],
    });
  }
}
