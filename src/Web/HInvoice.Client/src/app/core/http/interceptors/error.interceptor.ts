import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { ToastrService } from 'ngx-toastr';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const toastr = inject(ToastrService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {

      switch (error.status) {
        case 403:
          if (!router.url.includes('/errors/unauthorized')) {
             router.navigate(['/errors/unauthorized']);
             toastr.warning('Bu işlem için yetkiniz bulunmuyor.');
          }
          break;

        case 400:
        case 422:
          const validationErrors = error.error?.errors;
          if (validationErrors) {
            Object.keys(validationErrors).forEach((key) => {
              const messages = validationErrors[key];
              if (Array.isArray(messages)) {
                messages.forEach((msg) => toastr.error(msg, 'Doğrulama Hatası'));
              }
            });
          } else {
            toastr.error(error.error?.detail || error.error?.message || 'Geçersiz istek.');
          }
          break;

        case 500:
          toastr.error('Sunucu tarafında teknik bir sorun oluştu.', 'Sistem Hatası');
          break;

        default:
          if (error.status >= 400) {
            toastr.error(error.error?.detail || error.error?.message || 'Beklenmedik bir hata oluştu.');
          }
      }

      return throwError(() => error);
    })
  );
};
