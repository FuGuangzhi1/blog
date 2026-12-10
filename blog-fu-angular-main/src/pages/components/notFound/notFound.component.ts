import { Component, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { I18nService } from 'src/shared/i18n/i18n.service';

// 修改人：fgz
// 修改时间：2026-12-05 15:55
// 修改内容：组件原来标记 standalone:false 却未在任何 NgModule 声明，访问未知路由会报错；
//           改为 standalone:true，Angular 21 路由可直接使用。
// 修改人：fgz
// 修改时间：2026-12-07 12:25
// 修改内容：补一级标题与返回首页链接，并接入 I18nService，404 页不再只有一行纯文本。
@Component({
  standalone: true,
  selector: 'app-notFound',
  imports: [RouterModule],
  templateUrl: './notFound.component.html',
  styleUrls: ['./notFound.component.scss']
})
export class NotFoundComponent implements OnInit {

  public constructor(public readonly i18n: I18nService) { }

  ngOnInit() {
  }

}
