import { Injectable, inject } from '@angular/core';
import { ENVIRONMENT_CONFIG } from './environment.config';

@Injectable({ providedIn: 'root' })
export class EnvironmentService {
  private readonly env = inject(ENVIRONMENT_CONFIG);

  get production(): boolean {
    return this.env.production;
  }

  get apiBaseUrl(): string {
    return this.env.apiBaseUrl.replace(/\/$/, '');
  }

  buildApiUrl(path: string): string {
    return `${this.apiBaseUrl}/${path.replace(/^\//, '')}`;
  }
}
