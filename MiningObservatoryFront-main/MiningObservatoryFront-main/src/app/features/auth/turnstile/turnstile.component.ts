import { Component, ElementRef, EventEmitter, Input, NgZone, OnDestroy, OnInit, Output, inject } from '@angular/core';

declare global {
  interface Window {
    turnstile: any;
  }
}

@Component({
  selector: 'app-turnstile',
  standalone: true,
  templateUrl: './turnstile.component.html',
  styleUrl: './turnstile.component.scss'
})
export class TurnstileComponent implements OnInit, OnDestroy {
  @Input({ required: true }) siteKey!: string;
  @Output() token = new EventEmitter<string>();
  private widgetId: string | null = null;
  private readonly el = inject(ElementRef);
  private readonly zone = inject(NgZone);

  ngOnInit(): void {
    this.zone.runOutsideAngular(() => {
      const renderWidget = () => {
        if (window.turnstile) {
          this.widgetId = window.turnstile.render(this.el.nativeElement.querySelector('#turnstile-widget'), {
            sitekey: this.siteKey,
            callback: (token: string) => this.zone.run(() => this.token.emit(token)),
            'error-callback': () => this.zone.run(() => this.token.emit('')),
            theme: 'light'
          });
        } else {
          setTimeout(renderWidget, 100);
        }
      };
      renderWidget();
    });
  }

  ngOnDestroy(): void {
    if (window.turnstile && this.widgetId) {
      window.turnstile.remove(this.widgetId);
    }
  }
}