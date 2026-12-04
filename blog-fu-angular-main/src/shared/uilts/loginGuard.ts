import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { NzMessageService } from 'ng-zorro-antd/message';
import { Observable, map, timer } from 'rxjs';
import { AuthService } from '../services/auth.service';

// 修改人：fgz
// 修改时间：2026-12-04 20:10
// 修改内容：访问令牌只存内存，页面刷新后先调用刷新接口恢复会话，再决定是否放行。
@Injectable({
  providedIn: 'root',
})
export class LoginGuard {
  constructor(
    private router: Router,
    private message: NzMessageService,
    private auth: AuthService
  ) {}

  canActivate(): Observable<boolean> {
    return this.auth.ensureSession().pipe(
      map((loggedIn) => {
        if (!loggedIn) {
          this.message.warning('请登录');
          timer(800).subscribe(() => this.router.navigate(['/index']));
        }
        return loggedIn;
      })
    );
  }
}
