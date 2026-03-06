import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { PaginatedList } from '../../core/models/pagination.model';
import { buildQueryParams } from '../../core/utils/query.util';
import {
  Invoice,
  InvoiceDetail,
  CreateInvoiceRequest,
  UpdateInvoiceRequest
} from './invoice.model';

export interface InvoiceListParams {
  pageNumber?: number;
  pageSize?: number;
  searchText?: string;
  customerId?: string;
  fromDate?: string;
  toDate?: string;
}

@Injectable({ providedIn: 'root' })
export class InvoiceService {
  private readonly http = inject(HttpClient);
  private readonly endpoint = 'invoices';

  getAll(params?: InvoiceListParams): Observable<PaginatedList<Invoice>> {
    return this.http.get<PaginatedList<Invoice>>(this.endpoint, {
      params: buildQueryParams({
        pageNumber: params?.pageNumber ?? 1,
        pageSize: params?.pageSize ?? 10,
        searchText: params?.searchText,
        customerId: params?.customerId,
        fromDate: params?.fromDate,
        toDate: params?.toDate,
      }),
    });
  }

  getById(id: string): Observable<InvoiceDetail> {
    return this.http.get<InvoiceDetail>(`${this.endpoint}/${id}`);
  }

  create(request: CreateInvoiceRequest): Observable<string> {
    return this.http.post<string>(this.endpoint, request);
  }

  update(id: string, request: UpdateInvoiceRequest): Observable<void> {
    return this.http.put<void>(`${this.endpoint}/${id}`, request);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.endpoint}/${id}`);
  }
}