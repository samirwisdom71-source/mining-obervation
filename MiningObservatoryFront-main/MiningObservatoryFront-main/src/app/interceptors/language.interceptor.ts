import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { DirectionService } from '../services/direction.service';
import { switchMap, take } from 'rxjs';

// Language Interceptor: Adds 'Accept-Language' header based on app direction
export const languageInterceptor: HttpInterceptorFn = (req, next) => {
  const directionService = inject(DirectionService);

  return directionService.direction$.pipe(
    take(1), // Take the latest direction value and complete
    switchMap((direction: 'ltr' | 'rtl') => {
      const language = direction === 'rtl' ? 'ar' : 'en-us'; // Determine language
      const clonedRequest = req.clone({
        headers: req.headers.set('Accept-Language', language), // Set Accept-Language header
      });
      return next(clonedRequest); // Proceed with the cloned request
    })
  );
};
