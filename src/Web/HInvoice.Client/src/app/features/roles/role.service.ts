import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { PaginatedList, ListParams } from '../../core/models/pagination.model';
import { buildListParams } from '../../core/utils/pagination.util';
import {
  Role,
  RolePermission,
  CreateRoleRequest,
  UpdateRoleRequest,
  AssignPermissionsRequest
} from './role.model';

@Injectable({ providedIn: 'root' })
export class RoleService {
  private readonly http = inject(HttpClient);
  private readonly endpoint = 'roles';

  getAll(params?: ListParams): Observable<PaginatedList<Role>> {
    return this.http.get<PaginatedList<Role>>(this.endpoint, {
      params: buildListParams(params),
    });
  }

  getById(id: string): Observable<Role> {
    return this.http.get<Role>(`${this.endpoint}/${id}`);
  }

  getPermissions(id: string): Observable<RolePermission[]> {
    return this.http.get<RolePermission[]>(`${this.endpoint}/${id}/permissions`);
  }

  create(request: CreateRoleRequest): Observable<string> {
    return this.http.post<string>(this.endpoint, request);
  }

  update(id: string, request: UpdateRoleRequest): Observable<void> {
    return this.http.put<void>(`${this.endpoint}/${id}`, request);
  }

  assignPermissions(id: string, request: AssignPermissionsRequest): Observable<void> {
    return this.http.put<void>(`${this.endpoint}/${id}/permissions`, request);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.endpoint}/${id}`);
  }
}