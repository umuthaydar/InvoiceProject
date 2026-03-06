import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { PaginatedList, ListParams } from '../../core/models/pagination.model';
import { buildListParams } from '../../core/utils/pagination.util';
import {
  Customer,
  CreateCustomerRequest,
  UpdateCustomerRequest
} from './customer.model';

@Injectable({ providedIn: 'root' })
export class CustomerService {
  private readonly http = inject(HttpClient);
  private readonly endpoint = 'customers';

  getAll(params?: ListParams): Observable<PaginatedList<Customer>> {
    return this.http.get<PaginatedList<Customer>>(this.endpoint, {
      params: buildListParams(params),
    });
  }

  getById(id: string): Observable<Customer> {
    return this.http.get<Customer>(`${this.endpoint}/${id}`);
  }

  create(request: CreateCustomerRequest): Observable<string> {
    return this.http.post<string>(this.endpoint, request);
  }

  update(id: string, request: UpdateCustomerRequest): Observable<void> {
    return this.http.put<void>(`${this.endpoint}/${id}`, request);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.endpoint}/${id}`);
  }
}