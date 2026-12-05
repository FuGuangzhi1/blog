import { Component, OnInit } from '@angular/core';

// 修改人：fgz
// 修改时间：2026-12-05 15:55
// 修改内容：组件原来标记 standalone:false 却未在任何 NgModule 声明，访问未知路由会报错；
//           改为 standalone:true，Angular 21 路由可直接使用。
@Component({
  standalone: true,
  selector: 'app-notFound',
  templateUrl: './notFound.component.html',
  styleUrls: ['./notFound.component.scss']
})
export class NotFoundComponent implements OnInit {

  constructor() { }

  ngOnInit() {
  }

}
