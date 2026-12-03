import { Injectable } from '@angular/core';
import { NzConfigService } from 'ng-zorro-antd/core/config';
@Injectable({
  providedIn: 'root'
})
export class ThemeService {

  public constructor(
    private nzConfigService: NzConfigService) { }

  public onChangeConfig = (color: string) => {
    this.nzConfigService.set('theme', { primaryColor: color })
  }
}


