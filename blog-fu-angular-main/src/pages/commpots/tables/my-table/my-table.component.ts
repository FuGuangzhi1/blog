import { Component, Input, OnInit } from '@angular/core';

@Component({
  selector: 'app-my-table',
  templateUrl: './my-table.component.html',
  styleUrls: ['./my-table.component.css']
})
export class MyTableComponent implements OnInit {
  scrollValue: any = { y: 0, x: 0 };
  @Input() dataTable: Array<any> = []
  @Input() titleTabel: any = []
  constructor() { }

  ngOnInit() {
    const innerContent = document.querySelector('.inner-content') as HTMLDivElement
    this.scrollValue.y = (innerContent.clientHeight - 200) + 'px';
    this.scrollValue.x = (innerContent.offsetWidth * 0.8) + 'px';
  }

}
