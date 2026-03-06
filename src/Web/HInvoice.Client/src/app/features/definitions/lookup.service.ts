import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { UnitType, Currency, CreateUnitTypeRequest, CreateCurrencyRequest } from './lookup.model';

@Injectable({ providedIn: 'root' })
export class LookupService {
  private readonly http = inject(HttpClient);

  getUnitTypes(): Observable<UnitType[]> {
    return this.http.get<UnitType[]>('lookup/unit-types');
  }

  createUnitType(request: CreateUnitTypeRequest): Observable<string> {
    return this.http.post<string>('lookup/unit-types', request);
  }

  deleteUnitType(id: string): Observable<void> {
    return this.http.delete<void>(`lookup/unit-types/${id}`);
  }

  getCurrencies(): Observable<Currency[]> {
    return this.http.get<Currency[]>('lookup/currencies');
  }

  createCurrency(request: CreateCurrencyRequest): Observable<string> {
    return this.http.post<string>('lookup/currencies', request);
  }

  deleteCurrency(id: string): Observable<void> {
    return this.http.delete<void>(`lookup/currencies/${id}`);
  }
}
