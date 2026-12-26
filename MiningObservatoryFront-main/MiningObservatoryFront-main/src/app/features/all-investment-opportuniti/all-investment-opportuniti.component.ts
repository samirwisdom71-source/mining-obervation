import { Component, OnDestroy } from '@angular/core';
import {
  BehaviorSubject,
  Subject,
  fromEvent,
  debounceTime,
  filter,
  switchMap,
  tap,
  catchError,
  takeUntil,
  of,
} from 'rxjs';
import { CompanyService } from '../../services/company.service';
import { environment } from '../../../environments/environment.development';
import { RouterModule } from '@angular/router';
import { SkeletonModule } from 'primeng/skeleton';
import { TooltipModule } from 'primeng/tooltip';
import { SubstringPipe } from '../../pipes/substring.pipe';
import { FormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';
import { SlicePipe } from '@angular/common';
import { DirectionService } from '../../services/direction.service';
@Component({
  selector: 'app-all-investment-opportuniti',
  standalone: true,
  imports: [RouterModule, SlicePipe, TranslateModule, FormsModule, SkeletonModule, TooltipModule, SubstringPipe],
  templateUrl: './all-investment-opportuniti.component.html',
  styleUrl: './all-investment-opportuniti.component.scss',
})
export class AllInvestmentOpportunitiComponent implements OnDestroy {
  apiUrl = environment.base_url;
  InvestmentOpportunitiesList: any[] = [];
  pageNumber: number = 1;
  pageSize: number = 3;
  isLoading$ = new BehaviorSubject<boolean>(false);
  loadInvestmentOpportunitiTrigger$ = new BehaviorSubject<void>(undefined);
  isLoading = false;
  hasMoreData: boolean = true; // Tracks if more data is available
  private destroy$ = new Subject<void>(); // Used to unsubscribe on component destroy
  _searchQuery = '';
  FilterdInvestmentOpportunitiesList = [] as any[]
  dir = 'rtl'
  set searchQuery(query: string) {
    this._searchQuery = query;
    if (query) {
      this.FilterdInvestmentOpportunitiesList = this.InvestmentOpportunitiesList.filter(InvestmentOpportunities => InvestmentOpportunities.title.toLowerCase().includes(query.toLowerCase().trim()));
    } else {
      this.FilterdInvestmentOpportunitiesList = this.InvestmentOpportunitiesList;
    }
  }

  constructor(private companyService: CompanyService, private directionService: DirectionService) { }

  ngOnInit(): void {
    this.loadloadInvestmentOpportunites();
    this.directionService.direction$.subscribe((dir: string) => {
      this.dir = dir;
    })
    fromEvent(window, 'scroll')
      .pipe(
        debounceTime(200),
        takeUntil(this.destroy$)
      )
      .subscribe(() => this.checkScrollPosition());

    this.loadInvestmentOpportunitiTrigger$
      .pipe(
        filter(() => !this.isLoading$.value && this.hasMoreData), // Ensure not loading and more data available
        switchMap(() => {
          this.isLoading$.next(true);
          return this.companyService
            .GetPagedApprovedInvestmentOpportunities(this.pageNumber, this.pageSize)
            .pipe(
              tap((data: any) => {
                if (data.data.length > 0) {
                  this.InvestmentOpportunitiesList = [
                    ...this.InvestmentOpportunitiesList,
                    ...data.data,
                  ];
                  if (!this.searchQuery) {
                    this.FilterdInvestmentOpportunitiesList = [...this.InvestmentOpportunitiesList];
                  }
                  this.pageNumber++;
                } else {
                  this.hasMoreData = false; // Stop further requests
                }
              }),
              catchError((error: any) => {
                console.error('Error fetching investment opportunities:', error);
                return of([]); // Return an empty array to continue the flow
              }),
              tap(() => this.isLoading$.next(false))
            );
        }),
        takeUntil(this.destroy$) // Automatically unsubscribe on destroy
      )
      .subscribe();
  }

  loadloadInvestmentOpportunites(): void {
    this.loadInvestmentOpportunitiTrigger$.next();
  }

  checkScrollPosition(): void {
    const scrollPosition = window.scrollY + window.innerHeight;
    const documentHeight = document.documentElement.scrollHeight;

    if (scrollPosition >= documentHeight - 200 && this.hasMoreData) {
      this.loadloadInvestmentOpportunites();
    }
  }

  ngOnDestroy(): void {
    // Clean up and unsubscribe from all subscriptions
    this.destroy$.next();
    this.destroy$.complete();
  }
}
