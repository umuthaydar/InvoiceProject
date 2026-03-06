import { APP_INITIALIZER, EnvironmentProviders, makeEnvironmentProviders, inject } from '@angular/core';
import { provideHttpClient, withFetch, withInterceptors } from '@angular/common/http';
import { AuthService } from './auth/auth.service';
import { authInterceptor } from './auth/auth.interceptor';
import { errorInterceptor } from './http/interceptors/error.interceptor';
import { loadingInterceptor } from './http/interceptors/loading.interceptor';
import { ENVIRONMENT_CONFIG, EnvironmentConfig } from './config/environment.config';
import { APP_CONFIG, AppConfig } from './config/app.config';
import { apiBaseUrlInterceptor } from './http';

export interface CoreOptions {
  environment?: Partial<EnvironmentConfig>;
  appConfig?: Partial<AppConfig>;
}

function initializeApp(authService: AuthService) {
  return () => {
    authService.initialize();
    return Promise.resolve();
  };
}

export function provideCore(options?: CoreOptions): EnvironmentProviders {
  return makeEnvironmentProviders([
    { 
      provide: ENVIRONMENT_CONFIG, 
      useValue: { ...options?.environment } 
    },
    { 
      provide: APP_CONFIG, 
      useValue: { ...options?.appConfig } 
    },

    {
      provide: APP_INITIALIZER,
      useFactory: initializeApp,
      deps: [AuthService],
      multi: true,
    },

    provideHttpClient(
      withFetch(),
      withInterceptors([
        apiBaseUrlInterceptor,
        loadingInterceptor,
        authInterceptor,
        errorInterceptor,
      ])
    ),
  ]);
}

export function provideCoreForTesting(): EnvironmentProviders {
  return makeEnvironmentProviders([
    provideHttpClient(withFetch()),
  ]);
}