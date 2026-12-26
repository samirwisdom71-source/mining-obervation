import { ResolveFn } from '@angular/router';
import { StudyService } from '../services/study.service';
import { inject } from '@angular/core';

export const studiesAndResearchCategoriesResolver: ResolveFn<boolean> = (route, state) => {
  const studyService = inject(StudyService);
  return studyService.getStudyCategories();
};

