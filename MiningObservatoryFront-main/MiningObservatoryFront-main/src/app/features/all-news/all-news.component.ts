import { Component, HostListener, OnDestroy, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { NewsService } from '../../services/news.service';
import { BehaviorSubject, filter, switchMap, tap, catchError, fromEvent, debounceTime, Subject, takeUntil, of } from 'rxjs';
import { environment } from '../../../environments/environment.development';
import { CommonModule } from '@angular/common';
import { SubstringPipe } from '../../pipes/substring.pipe';
import { SkeletonModule } from 'primeng/skeleton';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-all-news',
  standalone: true,
  imports: [RouterModule, SkeletonModule, TranslateModule, CommonModule, SubstringPipe],
  templateUrl: './all-news.component.html',
  styleUrl: './all-news.component.scss'
})
export class AllNewsComponent implements OnInit, OnDestroy {
  apiUrl = environment.base_url;
  newsData: any[] = [];
  pageNumber: number = 1;
  pageSize: number = 3;
  isLoading$ = new BehaviorSubject<boolean>(false); // BehaviorSubject to track loading state
  loadNewsTrigger$ = new BehaviorSubject<void>(undefined); // Trigger for the news loading
  isLoading = false;
  totalRecords = 0;

  private destroy$ = new Subject<void>(); // Subject to manage unsubscription
  constructor(private nesService: NewsService) { }
  ngOnInit(): void {
    this.loadNews(); // Load the first page of news initially

    // Subscribe to the load news trigger observable
    fromEvent(window, 'scroll')
      .pipe(debounceTime(200), takeUntil(this.destroy$)) // Unsubscribe on destroy
      .subscribe(() => this.checkScrollPosition());

    this.loadNewsTrigger$
      .pipe(
        filter(() => !this.isLoading$.value), // Only trigger if not already loading
        switchMap(() => {
          this.isLoading$.next(true);

          return this.nesService.GetPagedApprovedNews(this.pageNumber, this.pageSize)
            .pipe(
              tap((data) => {
                this.totalRecords = data.totalRecords;
                this.isLoading = false;
                this.newsData = [...this.newsData, ...data.data]; // Append new data to existing data
                this.pageNumber++; // Increment page number for next request
              }),
              catchError((error) => {
                console.error('Error fetching news:', error);
                return of([]); // Return an empty array to continue the flow
              }),
              tap(() => this.isLoading$.next(false)) // Reset loading state after request completes
            );
        }),
        takeUntil(this.destroy$) // Unsubscribe on destroy
      )
      .subscribe();
  }

  // Method to trigger the loading of more news
  loadNews(): void {
    this.loadNewsTrigger$.next(); // Trigger the load news action
  }
  checkScrollPosition(): void {
    if (this.newsData.length >= this.totalRecords) {
      // Do not trigger loadNews if all records are already loaded
      return;
    }

    const scrollPosition = window.scrollY + window.innerHeight;
    const documentHeight = document.documentElement.scrollHeight;

    if (scrollPosition >= documentHeight - 200) { // Trigger when near the bottom
      this.isLoading = true;
      this.loadNews(); // Call the method to fetch more news
    }
  }
  ngOnDestroy(): void {
    this.destroy$.next(); // Emit value to unsubscribe all
    this.destroy$.complete(); // Complete the subject
  }
}
