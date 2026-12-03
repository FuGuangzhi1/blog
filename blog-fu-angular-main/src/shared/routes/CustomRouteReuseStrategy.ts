import {
  ActivatedRouteSnapshot,
  DetachedRouteHandle,
  RouteReuseStrategy,
} from '@angular/router';

export class CustomRouteReuseStrategy implements RouteReuseStrategy {
  shouldDetach(route: ActivatedRouteSnapshot): boolean {
    throw new Error('Method not implemented.');
  }
  store(
    route: ActivatedRouteSnapshot,
    handle: DetachedRouteHandle | null
  ): void {
    throw new Error('Method not implemented.');
  }
  shouldAttach(route: ActivatedRouteSnapshot): boolean {
    throw new Error('Method not implemented.');
  }
  retrieve(route: ActivatedRouteSnapshot): DetachedRouteHandle | null {
    throw new Error('Method not implemented.');
  }
  shouldReuseRoute() {
    return false; // 禁用路由复用
  }
}
