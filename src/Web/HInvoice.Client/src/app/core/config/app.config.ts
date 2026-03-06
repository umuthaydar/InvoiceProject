import { InjectionToken } from '@angular/core';

export interface AppConfig {
  appName: string;
  defaultLanguage: string;
  supportedLanguages: string[];
  pagination: {
    defaultPageSize: number;
    pageSizeOptions: number[];
  };
}

export const DEFAULT_APP_CONFIG: AppConfig = {
  appName: 'Hinvoice Dashboard',
  defaultLanguage: 'en',
  supportedLanguages: ['en', 'de', 'tr'],
  pagination: {
    defaultPageSize: 25,
    pageSizeOptions: [10, 25, 50, 100],
  },
};

export const APP_CONFIG = new InjectionToken<AppConfig>(
  'APP_CONFIG',
  {
    providedIn: 'root',
    factory: () => DEFAULT_APP_CONFIG,
  }
);
