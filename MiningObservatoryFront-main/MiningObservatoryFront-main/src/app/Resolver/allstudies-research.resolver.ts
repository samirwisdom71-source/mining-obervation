import { ResolveFn } from '@angular/router';
import { StudyService } from '../services/study.service';
import { inject } from '@angular/core';
import { forkJoin } from 'rxjs';
import { PageMappingService } from '../services/page-mapping-service.service';
import { SectionService } from '../services/section.service';

export const allstudiesResearchResolver: ResolveFn<any> = (route, state) => {
  const studyService = inject(StudyService)
  const pageMappingService = inject(PageMappingService)
  const sectionService = inject(SectionService)

  const pageId = pageMappingService.getPageStaticId("studiesAndResearch");


  return forkJoin({
    studies: studyService.GetPagedApprovedStudies(1, 4),
    headerData: sectionService.getPageHeaderUI(pageId)
  })

};
