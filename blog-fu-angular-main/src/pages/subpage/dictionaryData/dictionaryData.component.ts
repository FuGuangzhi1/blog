// 修改人：fgz 修改时间：2026-12-08 13:30 修改内容：模板接入 TranslatePipe。
import { Component, OnInit } from '@angular/core';
import { DictionaryDataService } from 'src/shared/services/dictionaryData.service';
import { NzTreeComponent } from 'ng-zorro-antd/tree';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzIconDirective } from 'ng-zorro-antd/icon';
import { NzPopconfirmDirective } from 'ng-zorro-antd/popconfirm';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NzFormDirective, NzFormItemComponent, NzFormLabelComponent, NzFormControlComponent } from 'ng-zorro-antd/form';
import { NzRowDirective, NzColDirective } from 'ng-zorro-antd/grid';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzInputDirective } from 'ng-zorro-antd/input';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzWaveDirective } from 'ng-zorro-antd/core/wave';
import { TranslatePipe } from 'src/shared/i18n/translate.pipe';
@Component({
    selector: 'app-dictionaryData',
    templateUrl: './dictionaryData.component.html',
    styleUrls: ['./dictionaryData.component.scss'],
    imports: [
        NzTreeComponent,
        ɵNzTransitionPatchDirective,
        NzIconDirective,
        NzPopconfirmDirective,
        FormsModule,
        NzFormDirective,
        ReactiveFormsModule,
        NzRowDirective,
        NzFormItemComponent,
        NzColDirective,
        NzFormLabelComponent,
        NzFormControlComponent,
        NzSpaceCompactItemDirective,
        NzInputDirective,
        NzButtonComponent,
        NzWaveDirective,
        TranslatePipe,
    ],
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
