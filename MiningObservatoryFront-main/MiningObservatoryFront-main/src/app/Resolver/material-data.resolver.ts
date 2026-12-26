import { inject } from '@angular/core';
import { ResolveFn } from '@angular/router';
import { SectionService } from '../services/section.service';
import { PageMappingService } from '../services/page-mapping-service.service';
import { forkJoin } from 'rxjs';
import { MineralsService } from '../services/minerals.service';

export const materialDataResolver: ResolveFn<any> = (route, state) => {
  const sectionService = inject(SectionService);
  const pageMappingService = inject(PageMappingService);
  const mineralsService = inject(MineralsService);
  return forkJoin({
    pageheader: sectionService.getPageHeaderUI(pageMappingService.getPageStaticId("Mineralsmanagement")),
    RawMaterialsData: sectionService.getSectionDataUI(pageMappingService.getStaticId('RawMaterialsId')),
    MineralsData: mineralsService.GetPagedMineralsLang(1, 10)
  })





};
