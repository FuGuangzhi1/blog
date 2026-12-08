import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NzMessageService } from 'ng-zorro-antd/message';
import { DemoItem, DemoService } from 'src/shared/services/demo.service';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { NzCardComponent } from 'ng-zorro-antd/card';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzInputDirective } from 'ng-zorro-antd/input';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzWaveDirective } from 'ng-zorro-antd/core/wave';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzTableComponent, NzTheadComponent, NzTrDirective, NzTableCellDirective, NzThMeasureDirective, NzTbodyComponent } from 'ng-zorro-antd/table';
import { NgFor, NgIf, DatePipe } from '@angular/common';
import { NzTagComponent } from 'ng-zorro-antd/tag';
import { NzPopconfirmDirective } from 'ng-zorro-antd/popconfirm';
import { NzModalComponent, NzModalContentDirective } from 'ng-zorro-antd/modal';
import { NzFormDirective, NzFormItemComponent, NzFormLabelComponent, NzFormControlComponent } from 'ng-zorro-antd/form';
import { NzRowDirective, NzColDirective } from 'ng-zorro-antd/grid';
import { NzSwitchComponent } from 'ng-zorro-antd/switch';
import { TranslatePipe } from '../../../shared/i18n/translate.pipe';

// 新增人：fgz
// 新增时间：2026-12-08 10:30
// 新增内容：功能演示页。展示列表分页、搜索、新增/编辑弹窗、删除确认、文件上传，
//           并与 docs/development-guide.md 的规范逐项对应。
@Component({
    selector: 'app-demo',
    templateUrl: './demo.component.html',
    styleUrls: ['./demo.component.scss'],
    imports: [
        NzCardComponent,
        NzSpaceCompactItemDirective,
        NzInputDirective,
        FormsModule,
        NzButtonComponent,
        NzWaveDirective,
        ɵNzTransitionPatchDirective,
        NzTableComponent,
        NzTheadComponent,
        NzTrDirective,
        NzTableCellDirective,
        NzThMeasureDirective,
        NzTbodyComponent,
        NgFor,
        NzTagComponent,
        NgIf,
        NzPopconfirmDirective,
        NzModalComponent,
        NzModalContentDirective,
        NzFormDirective,
        ReactiveFormsModule,
        NzRowDirective,
        NzFormItemComponent,
        NzColDirective,
        NzFormLabelComponent,
        NzFormControlComponent,
        NzSwitchComponent,
        DatePipe,
        TranslatePipe,
    ],
})
export class DemoComponent implements OnInit {
  private readonly demoService = inject(DemoService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  private readonly i18n = inject(I18nService);

  public readonly form: FormGroup = this.formBuilder.group({
    title: ['', [Validators.required, Validators.maxLength(120)]],
    content: ['', [Validators.maxLength(1000)]],
    isEnabled: [true],
    attachmentUrl: [''],
    attachmentName: [''],
  });

  public items: DemoItem[] = [];
  public total = 0;
  public page = 1;
  public size = 10;
  public keyword = '';
  public loading = false;
  public modalVisible = false;
  public saving = false;
  public uploading = false;
  public editing: DemoItem | null = null;

  public ngOnInit(): void {
    this.load();
  }

  public load(): void {
    this.loading = true;
    this.demoService.list(this.page, this.size, this.keyword).subscribe({
      next: (response) => {
        this.items = response.data?.items ?? [];
        this.total = response.data?.total ?? 0;
        this.loading = false;
      },
      // 修改人：fgz
      // 修改时间：2026-12-08 10:30
      // 修改内容：失败提示由拦截器统一弹出，这里只恢复 loading，避免同一次失败弹两条。
      error: () => {
        this.loading = false;
      },
    });
  }

  public search(): void {
    this.page = 1;
    this.load();
  }

  public resetSearch(): void {
    this.keyword = '';
    this.page = 1;
    this.load();
  }

  public openCreate(): void {
    this.editing = null;
    this.form.reset({ isEnabled: true });
    this.modalVisible = true;
  }

  public openEdit(item: DemoItem): void {
    this.editing = item;
    this.form.reset({
      title: item.title ?? '',
      content: item.content ?? '',
      isEnabled: item.isEnabled,
      attachmentUrl: item.attachmentUrl ?? '',
      attachmentName: item.attachmentName ?? '',
    });
    this.modalVisible = true;
  }

  public save(): void {
    if (this.form.invalid) {
      Object.values(this.form.controls).forEach((control) => control.markAsDirty());
      return;
    }
    this.saving = true;
    const value = this.form.getRawValue();
    const request = this.editing
      ? this.demoService.update(this.editing.id, value)
      : this.demoService.create(value);
    request.subscribe({
      next: () => {
        this.saving = false;
        this.modalVisible = false;
        this.message.success(this.i18n.t(this.editing ? 'demo.updated' : 'demo.created'));
        this.load();
      },
      // 修改人：fgz
      // 修改时间：2026-12-08 10:30
      // 修改内容：失败提示由拦截器统一弹出，这里只恢复 saving，避免重复提示。
      error: () => {
        this.saving = false;
      },
    });
  }

  public remove(item: DemoItem): void {
    this.demoService.remove(item.id).subscribe({
      next: () => {
        this.message.success(this.i18n.t('demo.deleted'));
        if (this.items.length === 1 && this.page > 1) {
          this.page--;
        }
        this.load();
      },
      // 修改人：fgz
      // 修改时间：2026-12-08 10:30
      // 修改内容：失败提示由拦截器统一弹出，删除失败不再由页面重复提示。
      error: () => undefined,
    });
  }

  public onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    input.value = '';
    if (!file) {
      return;
    }
    if (file.size > 5 * 1024 * 1024) {
      this.message.warning(this.i18n.t('demo.fileTooLarge'));
      return;
    }

    this.uploading = true;
    this.demoService.upload(file).subscribe({
      next: (response) => {
        this.uploading = false;
        this.form.patchValue({
          attachmentUrl: response.data?.url ?? '',
          attachmentName: response.data?.fileName ?? file.name,
        });
        this.message.success(this.i18n.t('demo.uploaded'));
      },
      // 修改人：fgz
      // 修改时间：2026-12-08 10:30
      // 修改内容：失败提示由拦截器统一弹出，这里只恢复 uploading，避免同一次失败弹两条。
      error: () => {
        this.uploading = false;
      },
    });
  }

  public pageIndexChange(page: number): void {
    this.page = page;
    this.load();
  }

  public pageSizeChange(size: number): void {
    this.size = size;
    this.page = 1;
    this.load();
  }
}
