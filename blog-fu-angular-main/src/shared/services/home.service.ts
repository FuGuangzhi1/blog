import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ChildrenOutletContexts, Router } from '@angular/router';
import { deleteByIndex } from '../uilts';
import { STRING_EMPTY } from '../uilts/entities';
import { set } from '../uilts/localStorage';
import { isError } from '../uilts/httpContextToken';

// 修改人：fgz
// 修改时间：2026-12-04 15:40
// 修改内容：主题设置已迁移到 GlobalConfigService，移除旧主题抽屉相关的 visible/color/cut。
@Injectable({
  providedIn: 'root',
})
export class HomeService {
  public isCollapsed: boolean = false;
  public logo: string = ' 博客后台管理';
  public navigationStairName: string = '首页';
  public navigationFoxbaseName: string = STRING_EMPTY;
  public menuData: Array<Menu> = [];
  public tabs: Array<Tab> = [
    { menuName: '首页', path: '/home/welcome', parentName: '首页' },
  ];
  public constructor(
    private http: HttpClient,
    public router: Router,
    private contexts: ChildrenOutletContexts
  ) {}

  public initData = (): void => {
    this.http.get('Home/FindMenuDataById', { ...isError }).subscribe({
      next: (value: any) => {
        this.menuData = value.data;
      },
    });
  };
  /**
   *
   * @param data 关闭tab
   * @returns
   */
  public closeTab = (data: any) => {
    let index = data.index;
    if (this.tabs.length === 1) return;
    deleteByIndex(this.tabs, index);
    if (this.tabs.length > 1) index--;
    else index = 0;
    if (this.tabs[index].menuName === '首页') {
      this.router.navigate(['/home/welcome']);
      return;
    }
    this.navigationStairName = this.tabs[index].menuName;
    this.navigationFoxbaseName = this.tabs[index].parentName ?? STRING_EMPTY;
    this.router.navigate([`/home/${this.tabs[index].path}`]);
  };
  public toWelcome() {
    this.navigationFoxbaseName = STRING_EMPTY;
    this.router.navigate(['/home/welcome']);
    if (this.tabs.some((x) => x.menuName == '首页')) return;
    this.tabs.push({
      menuName: '首页',
      path: '/home/welcome',
      parentName: '首页',
    });
    set('tabMenu', JSON.stringify(this.tabs));
  }
  public getRouteAnimationData() {
    return this.contexts.getContext('primary')?.route?.snapshot?.data?.[
      'animation'
    ];
  }
  // /**
  //  *
  //  * @param menuData 左侧菜单一级点击事件
  //  */
  // public stair(menuData: Menu) {
  //   this.navigationStairName = menuData.menuName;
  //   this.tabs[this.tabs.length - 1].parentName = menuData.menuName;
  // }
  /**
   *
   * @param menuData 左侧菜单二级点击事件
   */
  public foxbase(menuData: Menu) {
    this.navigationFoxbaseName = menuData.menuName;
    if (this.tabs.some((x) => x.menuName == menuData.menuName)) return;
    const { menuName } =
      this.menuData.find(({ menuId }) => menuId == menuData.parentId) || {};
    this.tabs.push({
      menuName: menuData.menuName,
      path: menuData.path,
      parentName: menuName,
    });
    this.navigationStairName = menuName ?? '';
    set('tabMenu', JSON.stringify(this.tabs));
  }
  /**
   *
   * @param tab tab点击事件
   */
  public navigationTip = (tab: Tab) => {
    this.navigationStairName = tab.parentName ?? STRING_EMPTY;
    if (tab.menuName == '首页') this.navigationFoxbaseName = STRING_EMPTY;
    else this.navigationFoxbaseName = tab.menuName;
  };
}
interface Menu {
  level: number | null;
  menuName: string;
  icon: string;
  path: string;
  parentId: string | null;
  menuId: string | null;
  children?: Array<Menu>;
}
interface Tab {
  menuName: string;
  path: string;
  parentName?: string;
}
