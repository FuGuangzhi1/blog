import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { NzMessageService } from 'ng-zorro-antd/message';
import { DemoItem, DemoService } from 'src/shared/services/demo.service';
import { I18nService } from 'src/shared/i18n/i18n.service';

// 新增人：fgz
// 新增时间：2026-12-08 10:30
// 新增内容：功能演示页。展示列表分页、搜索、新增/编辑弹窗、删除确认、文件上传，
//           并与 docs/development-guide.md 的规范逐项对应。
@Component({
  standalone: false,
  selector: 'app-demo',
  templateUrl: './demo.component.html',
  styleUrls: ['./demo.component.scss'],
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
      error: (error: Error) => {
        this.loading = false;
        this.message.error(error.message);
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
      error: (error: Error) => {
        this.saving = false;
        this.message.error(error.message);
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
      error: (error: Error) => this.message.error(error.message),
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
      error: (error: Error) => {
        this.uploading = false;
        this.message.error(error.message);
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
