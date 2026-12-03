import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ChildrenOutletContexts, Router } from '@angular/router';
import { ThemeService } from 'src/shared/services/theme.service';
import { FormControl } from '@angular/forms';
import { deleteByIndex } from '../uilts';
import { STRING_EMPTY } from '../uilts/entities';
import { set } from '../uilts/localStorage';
import { isError } from '../uilts/httpContextToken';

@Injectable({
  providedIn: 'root',
})
export class HomeService {
  public isCollapsed: boolean = false;
  public visible: boolean = false;
  public color: FormControl = new FormControl(STRING_EMPTY);
  public logo: string = ' 博客后台管理';
  public navigationStairName: string = '首页';
  public navigationFoxbaseName: string = STRING_EMPTY;
  public menuData: Array<Menu> = [];
  public tabs: Array<Tab> = [
    { menuName: '首页', path: '/home/welcome', parentName: '首页' },
  ];
  public constructor(
    private http: HttpClient,
    private themeService: ThemeService,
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
  public open(): void {
    this.visible = true;
  }

  public close = (): void => {
    this.visible = false;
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
  public cut(): void {
    this.themeService.onChangeConfig(this.color.value ?? STRING_EMPTY);
  }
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
