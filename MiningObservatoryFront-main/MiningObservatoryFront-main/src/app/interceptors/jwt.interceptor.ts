import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { take } from 'rxjs';
import { authUser } from '../models/auth.models';

export const jwtInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);

  let user = {} as authUser

  authService.authBufferSub$.pipe(take(1)).subscribe(
    (authUser) => {
      return user = authUser ?? {} as authUser;
    }
  );
  if (user) {
    let modifiedReq = req.clone({
      headers: req.headers.set(
        'Authorization', `Bearer ${(user as authUser).token}`)
    });
    return next(modifiedReq);
  }
  return next(req);
};
