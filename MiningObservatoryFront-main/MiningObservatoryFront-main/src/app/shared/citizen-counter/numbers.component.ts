import { Component, ElementRef, HostListener, ViewChild } from '@angular/core';
import { CountUpDirective } from '../../directives/count-up.directive';
import { SectionService } from '../../services/section.service';
import { AnimateOnScrollModule } from 'primeng/animateonscroll';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { ScrollAnimationComponent } from '../scroll-animation/scroll-animation.component';
import { animate, state, style, transition, trigger } from '@angular/animations';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-numbers',
  standalone: true,
  imports: [CountUpDirective, CommonModule, AnimateOnScrollModule, ScrollAnimationComponent, RouterModule],
  templateUrl: './numbers.component.html',
  styleUrl: './numbers.component.scss',
  animations: [
    trigger('fadeIn', [
      transition(':enter', [
        style({ opacity: 0 }),
        animate('1s ease-out', style({ opacity: 1 })),
      ]),
    ]),
  ]
})
export class NumbersComponent {
  staticId = "MiningSectorWorkforceHomeSectionId";
  sectiondata = {} as any;
  isAllowedToEdit = false;
  constructor(private sectionService: SectionService, private authService: AuthService) {
  }




  ngOnInit(): void {
    this.sectionService.GetNumberSectionUI(this.staticId).subscribe((res) => {
      this.sectiondata = res;
    })
    this.authService.hasRole(['Admin', 'DataEntry']).subscribe(isAllowed => {
      this.isAllowedToEdit = isAllowed;
    });
  }
}
