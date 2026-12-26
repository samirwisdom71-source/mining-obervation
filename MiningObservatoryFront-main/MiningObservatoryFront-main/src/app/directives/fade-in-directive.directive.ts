import { Directive, ElementRef, HostListener, Input, Renderer2 } from '@angular/core';

@Directive({
  selector: '[appFadeInDirective]',
  standalone: true
})
export class FadeInDirectiveDirective {
  constructor(private element: ElementRef) { }

  @Input() myClassToAdd: string;
  @Input('addAttributeOn') elementIdToReach: string;

  @HostListener('window:scroll', [])
  onWindowScroll() {
    const elementOffsetTop = document.getElementById('toReach').offsetTop;
    if (elementOffsetTop <= window.pageYOffset) {
      this.element.nativeElement.classList.add(this.myClassToAdd);
    } else {
      this.element.nativeElement.classList.remove(this.myClassToAdd);
    }
  }

}
