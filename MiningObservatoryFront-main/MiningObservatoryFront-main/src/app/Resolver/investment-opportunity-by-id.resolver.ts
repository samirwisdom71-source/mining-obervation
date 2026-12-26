import { inject } from '@angular/core';
import { ResolveFn } from '@angular/router';
import { CompanyService } from '../services/company.service';

export const investmentOpportunityByIdResolver: ResolveFn<any> = (route, state) => {
  const companyService = inject(CompanyService);
  return companyService.getByIdInvestmentOpportunitiesUI(route.params['id']);
};
