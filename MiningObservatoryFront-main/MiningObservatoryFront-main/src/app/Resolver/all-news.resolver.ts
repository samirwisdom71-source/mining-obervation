import { ResolveFn } from '@angular/router';
import { NewsService } from '../services/news.service';
import { inject } from '@angular/core';

export const allNewsResolver: ResolveFn<any> = (route, state) => {
  const newsService = inject(NewsService);
  return newsService.GetPagedApprovedNews(1, 4)
};
