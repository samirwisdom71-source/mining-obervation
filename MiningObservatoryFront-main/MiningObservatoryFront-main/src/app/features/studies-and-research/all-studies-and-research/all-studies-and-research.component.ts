import { Component, HostListener } from '@angular/core';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';
import { ActivatedRoute, RouterLink, RouterModule } from '@angular/router';
import { BehaviorSubject, filter, switchMap, tap, catchError } from 'rxjs';
import { StudyService } from '../../../services/study.service';
import { CommonModule } from '@angular/common';
import { environment } from '../../../../environments/environment.development';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-all-studies-and-research',
  standalone: true,
  imports: [PageHeaderComponent, RouterModule, CommonModule, TranslateModule],
  templateUrl: './all-studies-and-research.component.html',
  styleUrl: './all-studies-and-research.component.scss'
})
export class AllStudiesAndResearchComponent {
  apiUrl = environment.base_url;
  constructor(private studyService: StudyService, private route: ActivatedRoute) {
  }
  studties = [] as any[]
  pageNumber: number = 1;
  pageSize: number = 4;
  isLoading$ = new BehaviorSubject<boolean>(false); // BehaviorSubject to track loading state
  loadNewsTrigger$ = new BehaviorSubject<void>(undefined); // Trigger for the news loading
  ngOnInit(): void {
    this.loadNews(); // Load the first page of news initially

    // Subscribe to the load news trigger observable
    this.loadNewsTrigger$
      .pipe(
        filter(() => !this.isLoading$.value),  // Only trigger if not already loading
        switchMap(() => {
          this.isLoading$.next(true);  // Set loading to true
          return this.studyService.GetPagedForCategorieyStudies(this.route.snapshot.params['categoryId'], this.pageNumber, this.pageSize)
            .pipe(
              tap((data) => {
                this.studties = [...this.studties, ...data.data]; // Append new data to existing data

                this.pageNumber++; // Increment page number for next request
              }),
              catchError((error) => {
                console.error('Error fetching news:', error);
                return []; // Return an empty array to continue the flow
              }),
              tap(() => this.isLoading$.next(false))  // Reset loading state after request completes
            );
        })
      )
      .subscribe();
  }

  // Method to trigger the loading of more news
  loadNews(): void {
    this.loadNewsTrigger$.next();  // Trigger the load news action
  }

  // Scroll event listener
  @HostListener('window:scroll', [])
  onWindowScroll(): void {
    const scrollPosition = window.scrollY + window.innerHeight;
    const documentHeight = document.documentElement.scrollHeight;
    // Check if the user has scrolled to the bottom of the page
    if (scrollPosition >= documentHeight - 200) {  // Trigger when within 200px of the bottom
      this.loadNews(); // Call the method to fetch more news
    }
  }

}
