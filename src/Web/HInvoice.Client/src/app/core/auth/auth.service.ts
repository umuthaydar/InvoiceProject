import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, throwError, catchError, map, tap, finalize, BehaviorSubject, filter, take } from 'rxjs';
import { decodeJwt, normalizeClaim } from './jwt.utils';
import { StorageService } from '../storage';
import { AuthTokens, LoginRequest, LoginResponse, User } from './auth.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly storage = inject(StorageService);

  private readonly STORAGE_KEY = 'auth_tokens';
  private readonly API_PATH = 'auth';

  private readonly _tokens = signal<AuthTokens | null>(null);
  private readonly _user = signal<User | null>(null);

  private isRefreshing = false;
  private refreshTokenSubject: BehaviorSubject<string | null> = new BehaviorSubject<string | null>(null);

  readonly user = computed(() => this._user());
  readonly roles = computed(() => this._user()?.roles ?? []);
  readonly permissions = computed(() => this._user()?.permissions ?? []);
  readonly accessToken = computed(() => this._tokens()?.accessToken ?? null);

  readonly isAuthenticated = computed(() => {
    const t = this._tokens();
    if (!t?.accessToken || !t.expiresAt) return false;
    return t.expiresAt > Date.now() + 30000;
  });

  initialize(): void {
    const tokens = this.storage.get<AuthTokens>(this.STORAGE_KEY, 'local', true);

    if (!tokens || !tokens.accessToken || tokens.expiresAt <= Date.now()) {
      this.clearSession();
      return;
    }
    this.setSession(tokens);
  }

  login(payload: LoginRequest): Observable<User> {
    return this.http.post<LoginResponse>(`${this.API_PATH}/login`, payload).pipe(
      map(res => {
        const tokens = this.mapTokens(res);
        this.setSession(tokens);
        return this.mapUser(tokens.accessToken);
      }),
      catchError(err => {
        this.clearSession();
        return throwError(() => err);
      })
    );
  }

  refreshTokenSilent(): Observable<string> {
    const currentTokens = this._tokens();

    if (this.isRefreshing) {
      return this.refreshTokenSubject.pipe(
        filter(t => t !== null),
        take(1),
        map(t => t!)
      );
    }

    if (!currentTokens?.refreshToken) {
      this.logout();
      return throwError(() => new Error('Refresh token bulunamadı.'));
    }

    this.isRefreshing = true;
    this.refreshTokenSubject.next(null);

    return this.http.post<LoginResponse>(`${this.API_PATH}/refresh-token`, {
      refreshToken: currentTokens.refreshToken
    }).pipe(
      tap(res => {
        const newTokens = this.mapTokens(res);
        this.setSession(newTokens);
        this.refreshTokenSubject.next(newTokens.accessToken);
      }),
      map(res => res.accessToken),
      catchError(err => {
        this.logout();
        return throwError(() => err);
      }),
      finalize(() => this.isRefreshing = false)
    );
  }

  logout(): void {
    this.clearSession();
    this.router.navigate(['/auth/login'], { replaceUrl: true });
  }

  hasRole = (role: string) => this.roles().includes(role);
  hasPermission = (p: string) => this.permissions().includes(p);
  hasAnyRole(requiredRoles: string[]): boolean {
    if (!requiredRoles || requiredRoles.length === 0) return true;

    const userRoles = this.roles();
    return requiredRoles.some(role => userRoles.includes(role));
  }

  hasAnyPermission(requiredPermissions: string[] | string): boolean {
    if (!requiredPermissions || requiredPermissions.length === 0) return true;

    const perms = Array.isArray(requiredPermissions) ? requiredPermissions : [requiredPermissions];
    const userPerms = this.permissions();
    return perms.some(p => userPerms.includes(p));
  }

  private setSession(tokens: AuthTokens): void {
    try {
      const user = this.mapUser(tokens.accessToken);
      this._tokens.set(tokens);
      this._user.set(user);
      this.storage.set(this.STORAGE_KEY, tokens, 'local', true);
    } catch (e) {
      this.clearSession();
    }
  }

  private clearSession(): void {
    this._tokens.set(null);
    this._user.set(null);
    this.storage.remove(this.STORAGE_KEY, 'local');
  }

  private mapTokens(res: LoginResponse): AuthTokens {
    const expiresInSeconds = res.expiresIn && res.expiresIn > 0 ? res.expiresIn : 3600;
    return {
      accessToken: res.accessToken,
      refreshToken: res.refreshToken,
      expiresAt: Date.now() + (expiresInSeconds * 1000),
      tokenType: res.tokenType ?? 'Bearer',
    };
  }

  private mapUser(token: string): User {
    const payload = decodeJwt(token);
    return {
      id: payload.sub,
      email: payload.email,
      userName: (payload.name || payload['unique_name'] || '') as string,
      fullName: (payload.name || '') as string,
      roles: normalizeClaim(payload.role),
      permissions: normalizeClaim(payload.permission),
      isActive: true,
    };
  }
}
