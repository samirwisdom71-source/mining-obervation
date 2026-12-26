import { Component, OnInit } from '@angular/core';
import { PageHeaderComponent } from '../../shared/page-header/page-header.component';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { StudyService } from '../../services/study.service';
import { BehaviorSubject, filter, switchMap, tap, catchError, fromEvent, debounceTime, Subscription, of } from 'rxjs';
import { environment } from '../../../environments/environment.development';;
import { PageHeaderDto } from '../../models/static.model';
import { CommonModule } from '@angular/common';
import { SubstringPipe } from '../../pipes/substring.pipe';
import { AuthService } from '../../services/auth.service';
import { FooterComponent } from '../../shared/footer/footer.component';
import { FormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-studies-and-research',
  standalone: true,
  imports: [PageHeaderComponent, RouterModule, TranslateModule, CommonModule, FormsModule, SubstringPipe, FooterComponent],
  templateUrl: './studies-and-research.component.html',
  styleUrl: './studies-and-research.component.scss'
})
export class StudiesAndResearchComponent implements OnInit {
  studiesList = [] as any[]
  pageId = ''
  apiurl = environment.base_url
  pageHeader = {} as PageHeaderDto;
  isAllowedToEdit = false;
  private scrollSubscription: Subscription;
  private loadNewsSubscription: Subscription;
  private authSubscription: Subscription;
  constructor(
    private studyService: StudyService,
    private authService: AuthService,
    private route: ActivatedRoute,
  ) {
  }


  apiUrl = environment.base_url;
  newsData: any[] = [];
  pageNumber: number = 2;
  pageSize: number = 4;
  isLoading$ = new BehaviorSubject<boolean>(false); // BehaviorSubject to track loading state
  loadNewsTrigger$ = new BehaviorSubject<void>(undefined); // Trigger for the news loading
  filterdstudiesList = [] as any[]
  _searchQuery = '';

  set searchQuery(query: string) {
    this._searchQuery = query;
    if (query) {
      this.filterdstudiesList = this.studiesList.filter(study => study.studyName.toLowerCase().includes(query.toLowerCase().trim()));
    } else {
      this.filterdstudiesList = this.studiesList;
    }
  }

  ngOnInit(): void {
    this.route.data.subscribe((data) => {
      const viewData = data['viewData'] || {};
      this.studiesList = viewData.studies?.data || [];
      this.pageHeader = viewData.headerData?.result || {} as PageHeaderDto;
    })
    // this.loadStudies(); // Load the first page of news initially

    // Scroll event subscription
    this.scrollSubscription = fromEvent(window, 'scroll')
      .pipe(debounceTime(100)) // Adjust debounce time as needed
      .subscribe(() => this.checkScrollPosition());


    // Subscribe to load news trigger observable
    this.loadNewsSubscription = this.loadNewsTrigger$
      .pipe(
        filter(() => !this.isLoading$.value),  // Only trigger if not already loading
        switchMap(() => {
          this.isLoading$.next(true);  // Set loading to true
          return this.studyService.GetPagedApprovedStudies(this.pageNumber, this.pageSize)
            .pipe(
              tap((data) => {
                this.studiesList = [...this.studiesList, ...data.data];
                if (!this._searchQuery) {
                  this.filterdstudiesList = [...this.studiesList];
                }
                this.pageNumber++;
              }),
              catchError((error: any) => {
                console.error('Error fetching news:', error);
                return of([]); // Return an empty array to continue the flow
              }),
              tap(() => this.isLoading$.next(false))  // Reset loading state after request completes
            );
        })
      )
      .subscribe();
    // Role-based access subscription
    this.authSubscription = this.authService.hasRole(['Admin', 'DataEntry']).subscribe(isAllowed => {
      this.isAllowedToEdit = isAllowed;
    });
  }

  // Method to trigger the loading of more news
  loadStudies(): void {
    this.loadNewsTrigger$.next();  // Trigger the load news action
  }


  checkScrollPosition(): void {
    const scrollPosition = window.scrollY + window.innerHeight;
    const documentHeight = document.documentElement.scrollHeight;
    if (scrollPosition >= documentHeight - 800) { // Trigger when near the bottom
      this.loadStudies(); // Call the method to fetch more news
    }
  }

  ngOnDestroy(): void {
    // Unsubscribe from all subscriptions to avoid memory leaks
    if (this.scrollSubscription) {
      this.scrollSubscription.unsubscribe();
    }
    if (this.loadNewsSubscription) {
      this.loadNewsSubscription.unsubscribe();
    }
    if (this.authSubscription) {
      this.authSubscription.unsubscribe();
    }
  }
}
