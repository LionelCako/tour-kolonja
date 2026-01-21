import { ApplicationConfig, provideAppInitializer, provideBrowserGlobalErrorListeners, provideZonelessChangeDetection, inject } from '@angular/core';
import { provideRouter, withViewTransitions } from '@angular/router';
import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { InitService } from '../core/services/init-service';
import { provideIcons } from '@ng-icons/core'; 
import { flagGb, flagDe, flagIt, flagEs, flagFr } from '@ng-icons/flag-icons';
import { errorInterceptor } from '../core/interceptors/error-interceptor';
import { jwtInterceptor } from '../core/interceptors/jwt-interceptor';
import { loadingInterceptor } from '../core/interceptors/loading-interceptor';
import { customAlbanianFlag } from './custom-icons/albania-flag';
import {provideTranslateService, provideTranslateLoader} from "@ngx-translate/core";
import {provideTranslateHttpLoader} from "@ngx-translate/http-loader";

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideZonelessChangeDetection(),
    provideRouter(routes, withViewTransitions()),
    provideHttpClient(withInterceptors([errorInterceptor, jwtInterceptor, loadingInterceptor])),
    provideAppInitializer(async () => {
      const initService = inject(InitService);
      try {
        await initService.init();
      } finally {
        const splash = document.getElementById('initial-splash');
        if (splash) splash.remove();
      }
    }),
    provideIcons({ 
        flagGb, flagDe, flagIt, flagEs, flagFr, 
        customAl: customAlbanianFlag 
    }),
    provideTranslateService({
      loader: provideTranslateHttpLoader({
        prefix: '/public/translations/',
        suffix: '.json'
      }),
      fallbackLang: 'en',
      lang: 'en'
    })
  ]
};
