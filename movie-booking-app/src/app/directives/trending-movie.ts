
import { Directive, ElementRef, Input, Renderer2 } from '@angular/core';

@Directive({
  selector: '[appTrendingMovie]',
  standalone: true
})
export class TrendingMovie {

  @Input() set appTrendingMovie(rating: number) {

    if (rating >= 8.5) {

      this.renderer.setStyle(
        this.element.nativeElement,
        'border',
        '3px solid #ffc107'
      );

      this.renderer.setStyle(
        this.element.nativeElement,
        'box-shadow',
        '0 0 12px rgba(255, 193, 7, 0.5)'
      );

    } else {

      this.renderer.removeStyle(
        this.element.nativeElement,
        'border'
      );

      this.renderer.removeStyle(
        this.element.nativeElement,
        'box-shadow'
      );

    }

  }

  constructor(
    private element: ElementRef,
    private renderer: Renderer2
  ) {}

}
