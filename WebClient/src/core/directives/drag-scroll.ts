import { Directive, ElementRef, HostListener, Renderer2 } from '@angular/core';

@Directive({
  selector: '[appDragScroll]'
})
export class DragScroll {
  private isDown = false;
  private startX = 0;
  private scrollLeft = 0;

  constructor(private el: ElementRef, private renderer: Renderer2) {}

  @HostListener('mousedown', ['$event'])
  onMouseDown(event: MouseEvent) {
    this.isDown = true;
    this.startX = event.pageX - this.el.nativeElement.offsetLeft;
    this.scrollLeft = this.el.nativeElement.scrollLeft;
    this.renderer.addClass(this.el.nativeElement, 'cursor-grabbing');
  }

  @HostListener('mouseleave')
  onMouseLeave() {
    this.isDown = false;
    this.renderer.removeClass(this.el.nativeElement, 'cursor-grabbing');
  }

  @HostListener('mouseup')
  onMouseUp() {
    this.isDown = false;
    this.renderer.removeClass(this.el.nativeElement, 'cursor-grabbing');
  }

  @HostListener('mousemove', ['$event'])
  onMouseMove(event: MouseEvent) {
    if (!this.isDown) return;
    event.preventDefault();
    const x = event.pageX - this.el.nativeElement.offsetLeft;
    const walk = (x - this.startX) * 1.5;
    this.el.nativeElement.scrollLeft = this.scrollLeft - walk;
  }

}
