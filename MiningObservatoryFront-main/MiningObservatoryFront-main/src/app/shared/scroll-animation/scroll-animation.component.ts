import { Component, ElementRef, HostListener, ViewChild } from '@angular/core';

@Component({
  selector: 'app-scroll-animation',
  standalone: true,
  imports: [],
  templateUrl: './scroll-animation.component.html',
  styleUrl: './scroll-animation.component.scss'
})
export class ScrollAnimationComponent {
  @ViewChild('fadeInElement') fadeInElement!: ElementRef;

  @HostListener('window:scroll', ['$event'])
  onScroll(event: Event): void {
    this.checkVisibility();
  }

  checkVisibility(): void {
    const rect = this.fadeInElement.nativeElement.getBoundingClientRect();
    const windowHeight = window.innerHeight;

    if (rect.top <= windowHeight - 100) { // Adjust the threshold as needed
      this.fadeInElement.nativeElement.classList.add('opacity-100');
    }
  }
}
