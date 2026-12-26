import { Component, OnInit } from '@angular/core';
import { NavigationEnd, Router, RouterModule, RouterOutlet } from '@angular/router';
import { NavComponent } from './shared/nav/nav.component';
import { SideBarComponent } from './shared/side-bar/side-bar.component';
import { AuthService } from './services/auth.service';
import { authUser } from './models/auth.models';
import { FooterComponent } from './shared/footer/footer.component';
import maplibregl from 'maplibre-gl';
import { TranslateModule } from '@ngx-translate/core';
import { DirectionService } from './services/direction.service';
import { CommonModule } from '@angular/common';
import { SignalRNotificationService } from './services/signalr.service';

// Import with type assertion
// import rtlTextPlugin from '@mapbox/mapbox-gl-rtl-text';


@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, NavComponent, CommonModule, TranslateModule, SideBarComponent, RouterModule, FooterComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss',

})
export class AppComponent implements OnInit {
  user!: authUser;
  dir: 'rtl' | 'ltr';
  constructor(
    private authService: AuthService,
    private router: Router,
    private dirService: DirectionService,
    private signalRService: SignalRNotificationService
  ) {
    this.router.events.subscribe(event => {
      if (event instanceof NavigationEnd) {
        window.scrollTo(0, 0); // Scroll to top on navigation
      }
    });
  }
  ngOnInit(): void {
    this.setCurrentUser();
    if (maplibregl.getRTLTextPluginStatus() === 'unavailable') {
      maplibregl.setRTLTextPlugin('/js/mapbox-gl-rtl-text.js', false);
    }
    this.authService.authBufferSub$.subscribe((authUser) => {
      this.user = authUser;
    });

    this.dirService.direction$.subscribe((dir) => {

      this.dir = dir;
    });

    const token = this.authService.getToken();

    if (token) {
      // تحقق من صحة التوكن (يمكنك تحسين ذلك أكثر بتصديقه من السيرفر أو التحقق من انتهائه)
      this.signalRService.startConnection();
      // this.signalRService.registerHandlers();
    }
  }
  setCurrentUser() {
    const auth = typeof localStorage.getItem('authUser') == "string" ? localStorage.getItem('authUser') : null
    if (auth) {
      try {
        let authUser: authUser = JSON.parse(auth);
        this.authService.setCurrentUser(authUser);
      } catch (error) {
        // Invalid JSON in localStorage, clear it
        localStorage.removeItem('authUser');
        console.error('Error parsing authUser from localStorage:', error);
      }
    }
  };

}

