import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { delay, finalize } from 'rxjs';
import { SpinnerService } from '../services/spinner.service';
//
export const SpinnerDisabledUrls: string[] = [
  'icons'
]
export const spinnerInterceptor: HttpInterceptorFn = (req, next) => {

  const spinnerService = inject(SpinnerService)
  spinnerService.startRequest();
  return next(req).pipe(finalize(() => {
    spinnerService.completeRequest();
  })
  );
};
