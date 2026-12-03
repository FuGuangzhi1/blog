import {
  Directive,
  ElementRef,
  Renderer2,
  Output,
  EventEmitter,
} from '@angular/core';

/**
 * To prevent a bubble
 */
@Directive({
  selector: '[click.Stop]',
})
export class ClickStopDirective {
  constructor(private element: ElementRef, private renderer: Renderer2) {}
  @Output('click.Stop')
  stopPropEvent = new EventEmitter();
  unsubscribe!: () => void;

  ngOnInit() {
    this.unsubscribe = this.renderer.listen(
      this.element.nativeElement,
      'click',
      (event) => {
        event.stopPropagation();
        this.stopPropEvent.emit(event);
      }
    );
  }

  ngOnDestroy() {
    this.unsubscribe();
  }
}
