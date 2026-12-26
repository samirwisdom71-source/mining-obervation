import { Component, HostListener, OnInit, OnDestroy } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { PageHeaderComponent } from '../../shared/page-header/page-header.component';
import { CompanyService } from '../../services/company.service';
import { tap } from 'rxjs/internal/operators/tap';
import { BehaviorSubject, filter, switchMap, catchError, Subject, takeUntil, of } from 'rxjs';
import { environment } from '../../../environments/environment.development';
import { TranslateModule } from '@ngx-translate/core';
@Component({
  selector: 'app-all-company-profile',
  standalone: true,
  imports: [RouterModule, PageHeaderComponent, TranslateModule, RouterModule],
  templateUrl: './all-company-profile.component.html',
  styleUrl: './all-company-profile.component.scss',
})
export class AllCompanyProfileComponent implements OnInit, OnDestroy {
  constructor(private companyService: CompanyService, private router: Router) { }

  apiUrl = environment.base_url;
  companiesList: any[] = [];
  pageNumber: number = 1;
  pageSize: number = 4;
  isLoading$ = new BehaviorSubject<boolean>(false); // BehaviorSubject to track loading state
  loadNewsTrigger$ = new BehaviorSubject<void>(undefined); // Trigger for the news loading
  hasMoreData: boolean = true; // Tracks if more data is available
  private destroy$ = new Subject<void>(); // Subject to track component destruction

  ngOnInit(): void {
    this.loadNews(); // Load the first page of data initially

    // Subscribe to the load news trigger observable
    this.loadNewsTrigger$
      .pipe(
        filter(() => !this.isLoading$.value && this.hasMoreData), // Trigger only if not loading and more data is available
        switchMap(() => {
          this.isLoading$.next(true); // Set loading to true
          return this.companyService.GetPagedApprovedCompanyProfiles(this.pageNumber, this.pageSize).pipe(
            tap((data: any) => {
              if (data.data.length > 0) {
                this.companiesList = [...this.companiesList, ...data.data]; // Append new data to existing data
                this.pageNumber++; // Increment page number for the next request
              } else {
                this.hasMoreData = false; // No more data available
              }
            }),
            catchError((error) => {
              console.error('Error fetching company profiles:', error);
              return of([]); // Return an empty array to continue the flow
            }),
            tap(() => this.isLoading$.next(false)) // Reset loading state after request completes
          );
        }),
        takeUntil(this.destroy$) // Automatically unsubscribe on component destroy
      )
      .subscribe();
  }

  // Method to trigger the loading of more data
  loadNews(): void {
    this.loadNewsTrigger$.next(); // Trigger the load news action
  }

  // Scroll event listener
  @HostListener('window:scroll', [])
  onWindowScroll(): void {
    const scrollPosition = window.scrollY + window.innerHeight;
    const documentHeight = document.documentElement.scrollHeight;

    // Check if the user has scrolled to the bottom of the page and there is more data
    if (scrollPosition >= documentHeight - 200 && this.hasMoreData) {
      this.loadNews(); // Trigger loading more data
    }
  }

  // Cleanup logic to unsubscribe from all observables
  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
