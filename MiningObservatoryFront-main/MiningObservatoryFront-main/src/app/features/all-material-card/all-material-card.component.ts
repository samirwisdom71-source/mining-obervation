import { Component, HostListener, Input } from '@angular/core';
import { MaterialCardComponent } from '../../shared/material-card/material-card.component';
import { PageHeaderComponent } from '../../shared/page-header/page-header.component';
import { RouterModule } from '@angular/router';
import { BehaviorSubject, catchError, filter, of, switchMap, tap } from 'rxjs';
import type { Observable } from 'rxjs';
import { MineralsService } from '../../services/minerals.service';
import { environment } from '../../../environments/environment.development';
import { FormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-all-material-card',
  standalone: true,
  imports: [MaterialCardComponent, TranslateModule, PageHeaderComponent, RouterModule, FormsModule],
  templateUrl: './all-material-card.component.html',
  styleUrl: './all-material-card.component.scss'
})
export class AllMaterialCardComponent {
  private _searchQuery = ""
  set searchQuery(query: string) {
    this._searchQuery = query;
    if (query) {
      
      this.filterdMineralData = this.mineralData.filter(mineral => mineral.name.toLowerCase().includes(query.toLowerCase()));
    } else {
      this.filterdMineralData = this.mineralData;
    }
  }
  get searchQuery(): string {
    return this._searchQuery;
  }
  apiUrl = environment.base_url;
  mineralData: any[] = [];
  filterdMineralData: any[] = [];
  pageNumber: number = 1;
  pageSize: number = 4;
  isLoading$ = new BehaviorSubject<boolean>(false); // BehaviorSubject to track loading state
  loadNewsTrigger$ = new BehaviorSubject<void>(undefined); // Trigger for the news loading

  constructor(private mineralService: MineralsService) { }

  ngOnInit(): void {
    this.loadNews(); // Load the first page of news initially

    // Subscribe to the load news trigger observable
    this.loadNewsTrigger$
      .pipe(
        filter(() => !this.isLoading$.value),  // Only trigger if not already loading
        switchMap(() => {
          this.isLoading$.next(true);  // Set loading to true
          return this.mineralService.GetPagedMinerals(this.pageNumber, this.pageSize)
            .pipe(
              tap((data) => {
                this.mineralData = [...this.mineralData, ...data.data];
                if (!this.searchQuery) {
                  this.filterdMineralData = this.mineralData;

                }
                // Append new data to existing data
                this.pageNumber++; // Increment page number for next request
              }),
              catchError((error): Observable<any[]> => {
                console.error('Error fetching news:', error);
                return of([]);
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
