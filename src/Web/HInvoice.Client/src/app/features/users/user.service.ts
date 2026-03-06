import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { PaginatedList, ListParams } from '../../core/models/pagination.model';
import { buildListParams } from '../../core/utils/pagination.util';
import {
  UserListItem,
  UpdateProfileRequest,
  UserDetail
} from './user.model';

@Injectable({ providedIn: 'root' })
export class UserService {
  private readonly http = inject(HttpClient);
  private readonly endpoint = 'users';

  getAll(params?: ListParams): Observable<PaginatedList<UserListItem>> {
    return this.http.get<PaginatedList<UserListItem>>(this.endpoint, {
      params: buildListParams(params),
    });
  }

  getById(userId: string): Observable<UserDetail> {
    return this.http.get<UserDetail>(`${this.endpoint}/${userId}`);
  }

  updateProfile(
    userId: string,
    request: UpdateProfileRequest
  ): Observable<void> {
    return this.http.put<void>(
      `${this.endpoint}/${userId}/profile`,
      request
    );
  }


  toggleStatus(userId: string, isActive: boolean): Observable<void> {
    return this.http.put<void>(
      `${this.endpoint}/${userId}/status`,
      { isActive }
    );
  }

  register(request: {
    userName: string;
    firstName: string;
    lastName: string;
    email: string;
    password: string;
  }): Observable<UserListItem> {
    return this.http.post<UserListItem>(
      `${this.endpoint}/register`,
      request
    );
  }

  delete(userId: string): Observable<void> {
    return this.http.delete<void>(`${this.endpoint}/${userId}`);
  }
}