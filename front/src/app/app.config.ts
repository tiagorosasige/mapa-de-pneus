import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';

// Sem roteador do Angular: quem cuida dos endereços é o Razor.
export const appConfig: ApplicationConfig = {
  providers: [provideBrowserGlobalErrorListeners()],
};
