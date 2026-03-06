import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { EnvironmentService } from '../../config/environment.service';

export const apiBaseUrlInterceptor: HttpInterceptorFn = (req, next) => {
  if (req.url.startsWith('http')) {
    return next(req);
  }

  const env = inject(EnvironmentService);

  return next(
    req.clone({
      url: env.buildApiUrl(req.url),
    })
  );
};
