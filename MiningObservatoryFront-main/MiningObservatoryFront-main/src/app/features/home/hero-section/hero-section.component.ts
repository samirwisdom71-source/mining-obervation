import { animate, state, style, transition, trigger, query, stagger } from '@angular/animations';
import { CommonModule } from '@angular/common';
import { AfterViewInit, Component, NgZone, OnInit, OnDestroy } from '@angular/core';
import { environment } from '../../../../environments/environment.development';
import { InstantSearchServiceService } from '../../../services/instant-search-service.service';
import { BaseHit } from 'instantsearch.js';
import { connectHits, connectSearchBox } from 'instantsearch.js/es/connectors';
import { Router, RouterModule } from '@angular/router';
import { debounceTime, skip, Subject } from 'rxjs';
import { HostListener } from '@angular/core';

import { SubstringPipe } from '../../../pipes/substring.pipe';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonService } from '../../../services/common.service';
import { ToastrService } from 'ngx-toastr';
import { TranslateModule } from '@ngx-translate/core';
import { DirectionService } from '../../../services/direction.service';

@Component({
  selector: 'app-hero-section',
  standalone: true,
  imports: [CommonModule, TranslateModule, RouterModule, SubstringPipe, ReactiveFormsModule],
  templateUrl: './hero-section.component.html',
  styleUrl: './hero-section.component.scss',
  animations: [
    trigger('fade', [
      state('void', style({ opacity: 0 })),
      transition('void <=> *', [animate('6s linear')]),
    ]),
    trigger('fadeInUp', [
      transition(':enter', [
        style({ opacity: 0, transform: 'translateY(20px)' }),
        animate('0.6s ease-out', style({ opacity: 1, transform: 'translateY(0)' }))
      ])
    ]),
    trigger('staggerFadeIn', [
      transition(':enter', [
        query('.stagger-item', [
          style({ opacity: 0, transform: 'translateY(20px)' }),
          stagger('0.2s', [
            animate('0.6s ease-out', style({ opacity: 1, transform: 'translateY(0)' }))
          ])
        ])
      ])
    ])
  ],
})
export class HeroSectionComponent implements OnInit, AfterViewInit, OnDestroy {
  apiurl = environment.base_url;

  images = ['images/hero-1.png', 'images/hero-2.png', 'images/hero-3.png'];
  currentImageIndex = 0;
  intervalId: any;

  public hits: BaseHit[] = [];
  public refine: (query: string) => void;
  public query: string = '';
  private searchQuery$ = new Subject<string>();
  direction: 'rtl' | 'ltr';
  isFocused = false;
  videoLoaded = false;

  public searchHistory: string[] = [];
  private readonly maxHistory = 5;

  isSubmitted = false;
  recommendForm = new FormGroup({
    title: new FormControl('', Validators.required),
    desc: new FormControl('', Validators.required),
    email: new FormControl('', [Validators.required, Validators.email]),
  });

  scrollParallax = 0;

  constructor(
    private InstantSearchService: InstantSearchServiceService,
    private zone: NgZone,
    private dirService: DirectionService,
    private commonService: CommonService,
    private router: Router,
    private toaster: ToastrService
  ) { }

  ngOnInit() {
    this.dirService.direction$.subscribe((direction) => {
      this.direction = direction;
    });

    const storedHistory = localStorage.getItem('searchHistory');
    if (storedHistory) {
      this.searchHistory = JSON.parse(storedHistory);
    }

    this.searchQuery$.pipe(debounceTime(200), skip(1)).subscribe((query) => {
      if (this.refine) {
        this.refine(query);
      }
    });

    this.InstantSearchService.addWidgets([
      connectSearchBox(({ refine }) => {
        this.refine = refine;
      })({
        placeholder: 'Search ...',
        showReset: true,
        showSubmit: true,
        autofocus: true,
      } as any),

      connectHits(({ hits }) => {
        this.zone.run(() => {
          this.hits = this.query?.trim().length > 0 ? hits.slice(0, 5) : [];

          // Save to history only if full query and results exist
          const trimmed = this.query?.trim();
          if (trimmed && trimmed.length > 2 && hits.length > 0) {
            this.addToSearchHistory(trimmed);
          }
        });
      })({}),
    ]);
  }

  ngAfterViewInit(): void {
    this.InstantSearchService.start();
  }

  ngOnDestroy() {
    clearInterval(this.intervalId);
  }

  startAutoSlide() {
    this.intervalId = setInterval(() => {
      this.nextImage();
    }, 6000);
  }

  nextImage() {
    this.currentImageIndex = (this.currentImageIndex + 1) % this.images.length;
  }

  public search(event: Event) {
    const query = (event.target as HTMLInputElement).value.trim();
    this.query = query;
    this.searchQuery$.next(query);
  }

  public onEnterKey() {
    const trimmed = this.query?.trim();
    if (trimmed && trimmed.length > 2) {
      this.addToSearchHistory(trimmed);
    }
  }

  public onFocus() {
    this.isFocused = true;
  }

  public onBlur() {
    this.isFocused = false;

    const trimmed = this.query?.trim();
    if (trimmed && trimmed.length > 2 && this.hits.length > 0) {
      this.addToSearchHistory(trimmed);
    }
  }

  private addToSearchHistory(query: string) {
    const existingIndex = this.searchHistory.findIndex((q) => q === query);
    if (existingIndex > -1) {
      this.searchHistory.splice(existingIndex, 1);
    }
    this.searchHistory.unshift(query);
    if (this.searchHistory.length > this.maxHistory) {
      this.searchHistory = this.searchHistory.slice(0, this.maxHistory);
    }

    localStorage.setItem('searchHistory', JSON.stringify(this.searchHistory));
  }

  public clearSearchHistory() {
    this.searchHistory = [];
    localStorage.removeItem('searchHistory');
  }

  public selectHistoryItem(historyItem: string) {
    this.query = historyItem;
    this.searchQuery$.next(historyItem);
    this.isFocused = true;
  }

  submit() {
    this.isSubmitted = true;
    if (this.recommendForm.valid) {
      const f = this.recommendForm;
      this.commonService
        .sendRecommendation({
          title: f.get('title')?.value ?? '',
          Description: f.get('desc')?.value ?? '',
          email: f.get('email')?.value ?? '',
        })
        .subscribe(
          () => {
            this.isSubmitted = false;
            this.toaster.success('تم الإرسال بنجاح');
            this.recommendForm.reset();
          },
          () => {
            this.toaster.error('حدث خطأ ما');
          }
        );
    }
  }

  goto(url: string) {
    this.router.navigateByUrl(url);
  }

  onVideoLoaded() {
    this.videoLoaded = true;
  }

  onVideoError() {
    this.videoLoaded = false;
  }

  @HostListener('window:scroll')
  onScroll() {
    this.scrollParallax = window.scrollY;
  }
}
