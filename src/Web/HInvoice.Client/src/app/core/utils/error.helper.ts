import { HttpErrorResponse } from '@angular/common/http';

interface ProblemDetails {
  title?: string;
  detail?: string;
  errors?: Record<string, string[] | string>;
}

function isProblemDetails(value: unknown): value is ProblemDetails {
  return typeof value === 'object' && value !== null;
}

export function extractValidationErrors(err: HttpErrorResponse): string[] {
  if (!err) return ['Beklenmeyen bir hata oluştu.'];

  const body = err.error;

  if (typeof body === 'string' && body.trim()) {
    return [body];
  }

  if (isProblemDetails(body)) {

    if ((err.status === 400 || err.status === 422) && body.errors) {
      const messages = Object.values(body.errors)
        .flatMap(v => Array.isArray(v) ? v : [v])
        .filter(Boolean);

      if (messages.length) return messages;
    }

    if (body.detail) return [body.detail];
    if (body.title) return [body.title];

    if ((body as any).message) {
      return [(body as any).message];
    }
  }

  return [err.message || 'Beklenmeyen bir hata oluştu.'];
}
