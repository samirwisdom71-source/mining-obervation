import { inject } from '@angular/core';
import { ResolveFn, Router } from '@angular/router';
import { StudyService } from '../services/study.service';
import { catchError, throwError } from 'rxjs';

export const getStudyDetailsResolver: ResolveFn<boolean> = (route, state) => {
  const studyService = inject(StudyService);
  const router = inject(Router);
  return studyService.getStudyDetailsUI(parseInt(route.params['id'])).pipe(catchError((error) => {
    if (error.status === 404) {
      router.navigate(['**']);
    }
    return throwError(() => error); // Pass the error back to the subscriber
  }));
};
