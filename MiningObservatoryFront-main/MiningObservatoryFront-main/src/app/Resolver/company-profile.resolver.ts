import { inject, } from '@angular/core';
import { ResolveFn } from '@angular/router';
import { CompanyService } from '../services/company.service';

export const companyProfileResolver: ResolveFn<any> = (route, state) => {
  var companyProfileService = inject(CompanyService)
  return companyProfileService.getCompanyProfileUIByUserId(route.params['companyAccountId']);

};
