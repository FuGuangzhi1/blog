import { HttpClient } from '@angular/common/http';
import { Component, OnInit, ViewChild, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzFormatEmitEvent, NzTreeComponent, NzTreeNodeOptions } from 'ng-zorro-antd/tree';
import { ResponseResult } from 'src/shared/utils/entities';
import { isError } from 'src/shared/utils/httpContextToken';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { NzTabsComponent, NzTabComponent } from 'ng-zorro-antd/tabs';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzWaveDirective } from 'ng-zorro-antd/core/wave';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzIconDirective } from 'ng-zorro-antd/icon';
import { NzSpinComponent } from 'ng-zorro-antd/spin';
import { NgIf, NgFor } from '@angular/common';
import { NzPopconfirmDirective } from 'ng-zorro-antd/popconfirm';
import { NzEmptyComponent } from 'ng-zorro-antd/empty';
import { NzSelectComponent, NzOptionComponent } from 'ng-zorro-antd/select';
import { FormsModule } from '@angular/forms';
import { NzModalComponent, NzModalContentDirective } from 'ng-zorro-antd/modal';
import { NzRowDirective, NzColDirective } from 'ng-zorro-antd/grid';
import { NzFormItemComponent, NzFormLabelComponent, NzFormControlComponent } from 'ng-zorro-antd/form';
import { NzInputDirective } from 'ng-zorro-antd/input';
import { NzInputNumberComponent } from 'ng-zorro-antd/input-number';
import { TranslatePipe } from '../../../shared/i18n/translate.pipe';

// 新增人：fgz
// 新增时间：2026-12-04 11:45
// 新增内容：权限管理页。原来只有 “Permissions works!”，现分为：
//           1) 菜单资源维护：树形增删改（resource/*）；
//           2) 角色授权：勾选角色可见的菜单资源（roleResource/*）。
interface ResourceRow {
  id: string;
  resourceName: string;
  parentID?: string | null;
  path?: string;
  level: number;
  icon?: string;
  sort: number;
  children?: ResourceRow[];
}

interface RoleRow {
  id: string;
  roleName?: string;
}

@Component({
    selector: 'app-permissions',
    templateUrl: './permissions.component.html',
    styleUrls: ['./permissions.component.scss'],
    imports: [
        NzTabsComponent,
        NzTabComponent,
        NzSpaceCompactItemDirective,
        NzButtonComponent,
        NzWaveDirective,
        ɵNzTransitionPatchDirective,
        NzIconDirective,
        NzSpinComponent,
        NzTreeComponent,
        NgIf,
        NzPopconfirmDirective,
        NzEmptyComponent,
        NzSelectComponent,
        FormsModule,
        NgFor,
        NzOptionComponent,
        NzModalComponent,
        NzModalContentDirective,
        NzRowDirective,
        NzFormItemComponent,
        NzColDirective,
        NzFormLabelComponent,
        NzFormControlComponent,
        NzInputDirective,
        NzInputNumberComponent,
        TranslatePipe,
    ],
})
export class PermissionsComponent implements OnInit {
  @ViewChild('roleTree') private roleTree?: NzTreeComponent;

  private readonly http = inject(HttpClient);
  private readonly message = inject(NzMessageService);
  private readonly i18n = inject(I18nService);

  public loading = false;
  public saving = false;
  public resources: ResourceRow[] = [];
  public resourceNodes: NzTreeNodeOptions[] = [];
  public roleNodes: NzTreeNodeOptions[] = [];
  public roles: RoleRow[] = [];
  public selectedRoleId = '';
  public modalVisible = false;
  public editingId = '';
  public selectedResource: ResourceRow | null = null;
  public form = {
    resourceName: '',
    parentID: '' as string | null,
    path: '',
    icon: 'bars',
    sort: 0,
    level: 0,
  };

  public ngOnInit(): void {
    this.loadResources();
    this.loadRoles();
  }

  public loadResources(): void {
    this.loading = true;
    this.http
      .get<ResponseResult<ResourceRow[]>>('resource/getAllResources', { ...isError })
      .pipe(finalize(() => (this.loading = false)))
      .subscribe({
        next: ({ data }) => {
          this.resources = (data ?? []).filter((item) => item.resourceName);
          this.resourceNodes = this.buildNodes(this.resources, null, false);
          this.roleNodes = this.buildNodes(this.resources, null, true);
        },
        error: () => {
          this.resources = [];
          this.resourceNodes = [];
          this.roleNodes = [];
        },
      });
  }

  public loadRoles(): void {
    this.http
      .get<ResponseResult<RoleRow[]>>('role/queryAll', { ...isError })
      .subscribe({
        next: ({ data }) => {
          this.roles = data ?? [];
          if (!this.selectedRoleId && this.roles.length > 0) {
            this.selectedRoleId = this.roles[0].id;
            this.loadRoleResources();
          }
        },
        error: () => (this.roles = []),
      });
  }

  public loadRoleResources(): void {
    if (!this.selectedRoleId) {
      return;
    }
    this.loading = true;
    this.http
      .get<ResponseResult<string[]>>('roleResource/getRoleResourceIds', {
        params: { roleID: this.selectedRoleId },
        ...isError,
      })
      .pipe(finalize(() => (this.loading = false)))
      .subscribe({
        next: ({ data }) => {
          const granted = new Set((data ?? []).map((id) => id.toLowerCase()));
          this.roleNodes = this.buildNodes(this.resources, null, true, granted);
        },
        error: () => (this.roleNodes = this.buildNodes(this.resources, null, true)),
      });
  }

  public onNodeClick(event: NzFormatEmitEvent): void {
    // nz-tree 会把传入的节点配置再包一层：node.origin 是 NzTreeNodeOptions，node.origin.origin 才是 ResourceRow。
    // 修改人：fgz 修改时间：2026-12-05 17:51
    // 修改内容：用 NzTreeNodeOptions 交叉类型替代 as any，保留节点包装层的真实结构。
    const origin = event.node?.origin as (ResourceRow & { origin?: ResourceRow }) | undefined;
    this.selectedResource = origin?.origin ?? origin ?? null;
  }

  /**
   * 从树节点中取出原始资源数据
   */
  public dataOf(node: NzTreeNodeOptions): ResourceRow {
    const origin = (node as NzTreeNodeOptions & { origin?: ResourceRow & { origin?: ResourceRow } }).origin;
    return (origin?.origin ?? origin) as ResourceRow;
  }

  public openAdd(parent: ResourceRow | null): void {
    this.editingId = '';
    this.form = {
      resourceName: '',
      parentID: parent?.id ?? null,
      path: '',
      icon: 'bars',
      sort: 0,
      level: parent ? parent.level + 1 : 0,
    };
    this.modalVisible = true;
  }

  public openEdit(row: ResourceRow): void {
    this.editingId = row.id;
    this.form = {
      resourceName: row.resourceName,
      parentID: row.parentID ?? null,
      path: row.path ?? '',
      icon: row.icon ?? 'bars',
      sort: row.sort ?? 0,
      level: row.level ?? 0,
    };
    this.modalVisible = true;
  }

  public save(): void {
    if (!this.form.resourceName.trim()) {
      this.message.warning(this.i18n.t('permissions.nameRequired'));
      return;
    }

    this.saving = true;
    const body = {
      resourceName: this.form.resourceName.trim(),
      parentID: this.form.parentID,
      path: this.form.path.trim(),
      icon: this.form.icon.trim() || 'bars',
      sort: Number(this.form.sort) || 0,
      level: this.form.level,
    };
    const request$ = this.editingId
      ? this.http.put<ResponseResult<boolean>>('resource/edit', { id: this.editingId, ...body }, { ...isError })
      : this.http.post<ResponseResult<boolean>>('resource/add', body, { ...isError });

    request$.pipe(finalize(() => (this.saving = false))).subscribe({
      next: () => {
        this.message.success(this.i18n.t('common.saveSuccess'));
        this.modalVisible = false;
        this.loadResources();
      },
    });
  }

  public remove(row: ResourceRow): void {
    if (row.children && row.children.length > 0) {
      this.message.warning(this.i18n.t('permissions.hasChildren'));
      return;
    }

    this.http
      .delete<ResponseResult<boolean>>('resource/remove', {
        params: { id: row.id },
        ...isError,
      })
      .subscribe({
        next: () => {
          this.message.success(this.i18n.t('common.deleteSuccess'));
          this.loadResources();
        },
      });
  }

  public saveRoleResources(): void {
    if (!this.selectedRoleId) {
      this.message.warning(this.i18n.t('permissions.selectRole'));
      return;
    }

    const checkedKeys = (this.roleTree?.getCheckedNodeList() ?? []).map((node) => node.key);
    const resourceIDs = this.withAncestors(checkedKeys);

    this.saving = true;
    this.http
      .post<ResponseResult<boolean>>(
        'roleResource/saveRoleResources',
        { roleID: this.selectedRoleId, resourceIDs },
        { ...isError }
      )
      .pipe(finalize(() => (this.saving = false)))
      .subscribe({
        next: () => this.message.success(this.i18n.t('common.saveSuccess')),
      });
  }

  /**
   * 勾选子菜单时自动补上父级，否则左侧菜单树无法从根节点向下渲染。
   */
  private withAncestors(checkedKeys: string[]): string[] {
    const byId = new Map(this.resources.map((item) => [item.id.toLowerCase(), item]));
    const result = new Set(checkedKeys.map((key) => key.toLowerCase()));

    for (const key of [...result]) {
      let current = byId.get(key);
      while (current?.parentID) {
        const parent = byId.get(current.parentID.toLowerCase());
        if (!parent) {
          break;
        }
        result.add(parent.id.toLowerCase());
        current = parent;
      }
    }

    return [...result];
  }

  /**
   * 资源列表转树节点
   */
  private buildNodes(
    rows: ResourceRow[],
    parentID: string | null,
    checkable: boolean,
    granted?: Set<string>
  ): NzTreeNodeOptions[] {
    return rows
      .filter((row) => (row.parentID ?? null) === parentID)
      .sort((a, b) => (a.sort ?? 0) - (b.sort ?? 0))
      .map((row) => {
        const children = this.buildNodes(rows, row.id, checkable, granted);
        const node: NzTreeNodeOptions = {
          key: row.id,
          title: row.resourceName,
          expanded: true,
          isLeaf: children.length === 0,
          origin: row,
          children,
        };
        if (checkable) {
          node.checked = granted ? granted.has(row.id.toLowerCase()) : false;
        }
        return node;
      });
  }
}
