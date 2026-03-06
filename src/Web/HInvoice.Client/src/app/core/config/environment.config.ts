import { InjectionToken } from '@angular/core';
import { environment } from '../../../environments/environment';

export interface EnvironmentConfig {
  production: boolean;
  apiBaseUrl: string;
  logLevel: 'debug' | 'info' | 'warn' | 'error';
}

export const ENVIRONMENT_CONFIG = new InjectionToken<EnvironmentConfig>(
  'ENVIRONMENT_CONFIG',
  {
    providedIn: 'root',
    factory: () => environment,
  }
);
