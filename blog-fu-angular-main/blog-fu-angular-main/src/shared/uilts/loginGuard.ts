import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { NzMessageService } from 'ng-zorro-antd/message';
import { timer } from 'rxjs';
import { get } from './localStorage';

@Injectable({
  providedIn: 'root',
})
export class LoginGuard {
  constructor(private router: Router, private message: NzMessageService) {}
  canActivate() {
    let loggedIn: boolean = get('token') !== '';
    if (!loggedIn) {
      this.message.warning('请登录');
      const source$ = timer(1000);
      source$.subscribe(() => {
        this.router.navigate(['/index']);
      });
    }
    return loggedIn;
  }
}
