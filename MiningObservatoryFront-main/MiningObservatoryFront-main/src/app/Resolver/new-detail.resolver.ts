import { inject } from '@angular/core';
import { ResolveFn } from '@angular/router';
import { NewsService } from '../services/news.service';

export const newDetailResolver: ResolveFn<any> = (route, state) => {
  const newsService = inject(NewsService);
  return newsService.getByIdForLang(route.params['id']);
};
