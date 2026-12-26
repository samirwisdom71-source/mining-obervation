import { inject } from '@angular/core';
import { ResolveFn } from '@angular/router';
import { SectionService } from '../services/section.service';
import { PageMappingService } from '../services/page-mapping-service.service';
import { forkJoin } from 'rxjs';
export const facilitiesResolver: ResolveFn<any> = (route, state) => {
  const sectionService = inject(SectionService);
  const pageMappingServiceService = inject(PageMappingService);
  return forkJoin({
    pageheader: sectionService.getPageHeaderUI(pageMappingServiceService.getPageStaticId("FacilityManagement")),
    MiningFacilityData: sectionService.getSectionDataUI(pageMappingServiceService.getStaticId('MiningFacilityData')),
    MiningfacilitiesByActivityData: sectionService.getSectionDataUI(pageMappingServiceService.getStaticId('MiningfacilitiesByActivityId')),
    MiningSectorWorkforceSectionData: sectionService.GetNumberSectionUI(pageMappingServiceService.getStaticId('MiningSectorWorkforceSectionId'))
  })
};
