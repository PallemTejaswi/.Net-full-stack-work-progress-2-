
import { Directive, ElementRef, HostListener, Renderer2 } from '@angular/core';

@Directive({
  selector: '[appMovieHighlight]',
  standalone: true
})
export class MovieHighlight {

  private originalColor: string;

  constructor(
    private element: ElementRef,
    private renderer: Renderer2
  ) {
    this.originalColor =
      this.element.nativeElement.style.backgroundColor;
  }

  @HostListener('mouseenter')
  onMouseEnter() {
    this.renderer.setStyle(
      this.element.nativeElement,
      'background-color',
      '#fff3cd'
    );
  }

  @HostListener('mouseleave')
  onMouseLeave() {
    this.renderer.setStyle(
      this.element.nativeElement,
      'background-color',
      this.originalColor
    );
  }

}
