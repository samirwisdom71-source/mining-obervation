import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { AppComponent } from './app/app.component';
import { DOCUMENT } from '@angular/common';
import { Injector } from '@angular/core';


export function setBaseHrefFactory(inj: Injector) {
  return () => {
    const doc = inj.get(DOCUMENT) as Document;
    const b   = doc.querySelector('base');
    if (b) {
      b.href = `${window.location.origin}/`;
    }
  };
}


bootstrapApplication(AppComponent, appConfig)
  .catch((err) => console.error(err));

