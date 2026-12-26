import { ResolveFn } from '@angular/router';
import { SectionService } from '../services/section.service';
import { inject } from '@angular/core';
import { CompanyService } from '../services/company.service';
import { forkJoin } from 'rxjs';

export const bussnessSectorResolver: ResolveFn<any> = (route, state) => {
  const sectionService = inject(SectionService);
  const companyService = inject(CompanyService);



  return forkJoin({
    headerData: sectionService.getPageHeaderUI('BusinessSectorPageHeaderId'),
    companies: companyService.GetPagedApprovedCompanyProfiles(1, 10),
    investmentOpportunities: companyService.GetPagedApprovedInvestmentOpportunities(1, 10)
  })
};
