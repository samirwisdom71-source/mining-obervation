import { APP_INITIALIZER, ApplicationConfig, importProvidersFrom, Injector, provideZoneChangeDetection } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async'
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { routes } from './app.routes';
import { HttpClient, HttpClientModule, provideHttpClient, withInterceptors } from '@angular/common/http';
import { jwtInterceptor } from './interceptors/jwt.interceptor';
import { provideToastr } from 'ngx-toastr';
import { spinnerInterceptor } from './interceptors/spinner.interceptor';
import { provideQuillConfig } from 'ngx-quill';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { TranslateHttpLoader } from '@ngx-translate/http-loader';
import { languageInterceptor } from './interceptors/language.interceptor';
import { setBaseHrefFactory } from '../main';


export function HttpLoaderFactory(http: HttpClient) {
  return new TranslateHttpLoader(http, '/i18n/', '.json');
}
const dir = localStorage.getItem('dir') || 'rtl'
export const provideTranslation = () => ({
  defaultLanguage: dir == 'rtl' ? 'ar' : 'en',
  loader: {
    provide: TranslateLoader,
    useFactory: HttpLoaderFactory,
    deps: [HttpClient],
  },
});
export const appConfig: ApplicationConfig = {

  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes
      ,),

    provideHttpClient(withInterceptors([jwtInterceptor, languageInterceptor, spinnerInterceptor])),
    provideHttpClient(),
    provideAnimationsAsync(),
    BrowserAnimationsModule,
    provideToastr(),
    importProvidersFrom([
      HttpClientModule,
      TranslateModule.forRoot(provideTranslation())
    ]),
    provideToastr({
      positionClass: 'toast-bottom-center',
      timeOut: 3000,
      progressBar: true,
      closeButton: true,
    }),
    {
      provide:    APP_INITIALIZER,
      useFactory: setBaseHrefFactory,
      deps:       [Injector],
      multi:      true
    },
    provideQuillConfig({
      modules: {
        syntax: true,
        container: [
          ['bold', 'italic', 'underline', 'strike'], // toggled buttons
          ['code-block'],
          [{ header: 1 }, { header: 2 }], // custom button values
          [{ list: 'ordered' }, { list: 'bullet' }],
          [{ script: 'sub' }, { script: 'super' }], // superscript/subscript
          [{ indent: '-1' }, { indent: '+1' }], // outdent/indent
          [{ direction: 'rtl' }], // text direction

          [{ size: ['small', false, 'large', 'huge'] }], // custom dropdown
          [{ header: [1, 2, 3, 4, 5, 6, false] }],

          [{ font: [] }],
          [{ align: [] }],

          ['clean'], // remove formatting button
          // ['link'],
          ['link', 'image', 'video']
        ],
      }
    })

  ]
};


