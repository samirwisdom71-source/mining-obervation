import { inject } from '@angular/core';
import { ResolveFn } from '@angular/router';
import { PageTitleServiceService } from '../services/page-title-service.service';

export const routeTitelResolver: ResolveFn<any> = (route, state) => {
  const pageTitleService = inject(PageTitleServiceService);
  return pageTitleService.getPageTitle(route.data['pageName']);
};
