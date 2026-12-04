import { Component, OnInit } from '@angular/core';
import { DictionaryDataService } from 'src/shared/services/dictionaryData.service';
@Component({
  standalone: false,
  selector: 'app-dictionaryData',
  templateUrl: './dictionaryData.component.html',
  styleUrls: ['./dictionaryData.component.scss'],
})
export class DictionaryDataComponent implements OnInit {
  public constructor(protected dictionaryDataService: DictionaryDataService) {}

  public ngOnInit() {
    if (
      this.dictionaryDataService.data &&
      this.dictionaryDataService.data.length > 0
    )
      return;
    this.dictionaryDataService.initData();
  }
}
