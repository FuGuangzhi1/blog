// nzx-antd-config.service.ts

import { Injectable } from '@angular/core';
import { NzxAntdService } from '@xmagic/nzx-antd';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root',
})
export class NzxAntdConfigService extends NzxAntdService {
  override basePath = environment.baseURL;
  override response = { data: 'data' };
  constructor() {
    super();
  }
}
