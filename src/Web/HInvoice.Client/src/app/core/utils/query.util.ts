import { HttpParams } from '@angular/common/http';

export function buildQueryParams(obj: Record<string, any>): HttpParams {
  let params = new HttpParams();

  Object.entries(obj)
    .filter(([_, value]) => value !== undefined && value !== null && value !== '')
    .forEach(([key, value]) => {
      params = params.set(key, String(value));
    });

  return params;
}