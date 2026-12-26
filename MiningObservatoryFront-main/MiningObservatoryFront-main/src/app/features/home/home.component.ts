import { Component, HostListener, Renderer2, OnInit, OnDestroy } from '@angular/core';
import { HeroSectionComponent } from './hero-section/hero-section.component';
import { MiningFacilitiesComponent } from '../../shared/mining-installations/mining-installations.component';
import { LogisticsCompaniesComponent } from '../../shared/logistics-companies/logistics-companies.component';
import { IndustrialActivitiesComponent } from '../../shared/industrial-activities/industrial-activities.component';
import { LatestNewsComponent } from '../../shared/latest-news/latest-news.component';
import { NumbersComponent } from '../../shared/citizen-counter/numbers.component';
import { FooterComponent } from '../../shared/footer/footer.component';
import { WhyTheObservatoryComponentComponent } from './why-the-observatory-component/why-the-observatory-component.component';
import { ResearchAndLessonsComponent } from './research-and-lessons/research-and-lessons.component';
import { AnimateOnScrollModule } from 'primeng/animateonscroll';
import { MiningAreasComponent } from '../material-data/mining-areas/mining-areas.component';
import { NewsService } from '../../services/news.service';
import { MetricGeneralMangmentComponent } from '../../shared/metric-general-mangment/metric-general-mangment.component';
import { authUser } from '../../models/auth.models';
import { CommonModule } from '@angular/common';
import { FadeInDirectiveDirective } from '../../directives/fade-in-directive.directive';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    HeroSectionComponent,
    MiningFacilitiesComponent,
    LogisticsCompaniesComponent,
    IndustrialActivitiesComponent,
    LatestNewsComponent,
    NumbersComponent,
    FooterComponent,
    WhyTheObservatoryComponentComponent,
    ResearchAndLessonsComponent,
    AnimateOnScrollModule,
    MiningAreasComponent,
    MetricGeneralMangmentComponent,
    CommonModule,
    FadeInDirectiveDirective,
    RouterModule

  ],

  templateUrl: './home.component.html',
  styleUrl: './home.component.scss'
})
export class HomeComponent implements OnInit, OnDestroy {
  // news = [] as any[]
  isAllowedToEdit = false;
  user: authUser | null = null;
  private scrollListener!: () => void;
  private observer: IntersectionObserver;

  constructor(private renderer: Renderer2, private newsService: NewsService, private authService: AuthService) { }

  ngOnInit(): void {
    // this.getLatestNews();
    this.authService.hasRole(['Admin', 'DataEntry']).subscribe(isAllowed => {
      this.isAllowedToEdit = isAllowed;
    });

    this.observer = new IntersectionObserver((entries) => {
      entries.forEach(entry => {
        if (entry.isIntersecting) {
          // Add visible class only once
          entry.target.classList.add('visible');
          // Unobserve after animation to prevent re-triggering
          this.observer.unobserve(entry.target);
        }
      });
    }, {
      threshold: 0.2, // Trigger when 20% of the element is visible
      rootMargin: '0px'
    });

    // Observe all elements with animate-on-scroll class
    document.querySelectorAll('.animate-on-scroll').forEach((element) => {
      this.observer.observe(element);
    });
  }

  ngOnDestroy(): void {
    // Clean up the scroll listener to avoid memory leaks
    if (this.scrollListener) {
      this.scrollListener();
    }
    if (this.observer) {
      this.observer.disconnect();
    }
  }


  isShowScrollToTop = false; // Button visibility flag
  private scrollThreshold = 200; // Show button after scrolling 200px

  // Listen to window scroll events
  @HostListener('window:scroll', [])
  onWindowScroll(): void {
    const scrollTop = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop || 0;
    this.isShowScrollToTop = scrollTop > this.scrollThreshold;
  }

  // Scroll to the top of the page
  scrollToTop(): void {
    window.scrollTo({
      top: 0,
      behavior: 'smooth'
    });
  }










}
