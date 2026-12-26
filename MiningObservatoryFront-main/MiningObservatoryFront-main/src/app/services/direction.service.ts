import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class DirectionService {

  private directionSubject: BehaviorSubject<'rtl' | 'ltr'>;
  direction$!: Observable<'rtl' | 'ltr'>;

  constructor() {
    const dir = localStorage.getItem('dir') || 'rtl';
    this.directionSubject = new BehaviorSubject<'ltr' | 'rtl'>(dir as 'rtl' | 'ltr');
    this.direction$ = this.directionSubject.asObservable();
    this.updateHtmlDir(dir as 'rtl' | 'ltr');
  }

  setCurrentDir() {
    const dir = localStorage.getItem('dir')
    this.directionSubject.next(dir || 'rtl' as any)
  }
  setDirection(direction: 'ltr' | 'rtl') {
    this.directionSubject.next(direction);
    localStorage.setItem('dir', direction);
    this.updateHtmlDir(direction);
  }


  private updateHtmlDir(direction: 'ltr' | 'rtl') {
    document.documentElement.setAttribute('dir', direction);
    document.body.setAttribute('dir', direction);
  }

}
