import { ResolveFn, Router } from '@angular/router';
import { MineralsService } from '../services/minerals.service';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';

export const materialsDetailsResolver: ResolveFn<any> = (route, state) => {
  var mineralsService = inject(MineralsService)
  var router = inject(Router)
  return mineralsService.getMineralLocal(route.params['id']).pipe(catchError((error) => {
    if (error.status === 404) {
      router.navigate(['**']);
    }
    return throwError(() => error); // Pass the error back to the subscriber
  }));
};
