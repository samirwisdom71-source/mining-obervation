import { animate, state, style, transition, trigger } from '@angular/animations';
import { AfterViewInit, Component, OnInit, ElementRef, HostListener, ViewChild } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { fromEvent, map, throttleTime } from 'rxjs';
import { RippleModule } from 'primeng/ripple';
import { AuthService } from '../../services/auth.service';
import { authUser } from '../../models/auth.models';
import { CommonModule } from '@angular/common';
import { BreakpointObserver } from '@angular/cdk/layout';
import { ButtonModule } from 'primeng/button';
import { SpinnerService } from '../../services/spinner.service';
import { SubstringPipe } from '../../pipes/substring.pipe';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { DirectionService } from '../../services/direction.service';
import { SignalRNotificationService } from '../../services/signalr.service';
import { environment } from '../../../environments/environment.development';

@Component({
  selector: 'app-nav',
  standalone: true,
  imports: [RouterModule, TranslateModule, RippleModule, SubstringPipe, CommonModule, ButtonModule],
  animations: [
    trigger('underlineAnimation', [
      state('hover', style({
        transform: 'scale3d(1,1,1)',
        transformOrigin: '0 50%'
      })),
      state('normal', style({
        transform: 'scale3d(0,1,1)',
        transformOrigin: '100% 50%'
      })),
      transition('normal <=> hover', animate('0.5s ease'))
    ]),
    trigger('scrollProgress', [
      state('0', style({ width: '0%' })),
      state('100', style({ width: '100%' })),
      transition('* => *', animate('0.1s ease-out'))
    ])
  ],
  templateUrl: './nav.component.html',
  styleUrl: './nav.component.scss'
})
export class NavComponent implements OnInit, AfterViewInit {
  @ViewChild('userMenu') userMenu!: ElementRef;
  @ViewChild('notificationsMenu') notificationsMenu!: ElementRef;
  @ViewChild('headerBar') headerBar: ElementRef;
  user: authUser;
  scrollProgress = 0;
  isAllowedToEdit = false;
  notificationsOpen = false;
  notifications: any[] = [];
  displayedNotifications: any[] = [];
  private readonly ITEMS_PER_PAGE = 10;
  private currentPage = 1;
  totalNotifications = 0;
  isLoadingMore = false;
  private notificationsInitialized = false;
  isMobile = false;
  dir: 'rtl' | 'ltr';
  apiUrl = environment.base_url;
  currentLang = localStorage.getItem('dir') == 'rtl' ? 'ar' : 'en-US';
  menuOpen = false;
  isNavOpen = false;
  progress = 0;
  unreadCount = 0;
  private readonly INITIAL_NOTIFICATIONS_COUNT = 5;
  isAdminOrAccountManager = false;
  headerHeight = 0;
  constructor(
    private auth: AuthService,
    private authService: AuthService,
    private spinnerService: SpinnerService,
    private router: Router,
    private translate: TranslateService,
    private directionService: DirectionService,
    private observer: BreakpointObserver,
    private signalRService: SignalRNotificationService
  ) {

  }

  ngOnInit(): void {
    fromEvent(window, 'scroll')
      .pipe(throttleTime(20), map(() => (window.pageYOffset / (document.body.offsetHeight - window.innerHeight)) * 100))
      .subscribe(progress => this.scrollProgress = progress);

    this.observer.observe(['(max-width: 1000px)']).subscribe(screenSize => {
      this.isMobile = screenSize.matches;
      this.updateHeaderHeight();
    });

    this.spinnerService.progressSource$.subscribe(progress => {
      const final = progress * 100;
      this.progress = final > 100 ? 0 : final;
    });

    this.translate.onLangChange.subscribe(event => this.currentLang = event.lang);

    this.dir = localStorage.getItem('dir') as 'rtl' | 'ltr';
    if (!this.dir) {
      localStorage.setItem('dir', 'rtl');
      this.dir = 'rtl';
      this.currentLang = 'ar';
    }

    this.toggleDirection(this.dir, true);
    this.directionService.setCurrentDir();

    this.auth.authBufferSub$.subscribe(user => {
      this.isAdminOrAccountManager = user?.roles?.includes('Admin') || user?.roles?.includes('AccountManager');
      this.user = user;
      if (user && !this.notificationsInitialized&&this.isAdminOrAccountManager) {
        this.loadUnreadCount();
        this.loadUserStats();
    
        this.notificationsInitialized = true;
        this.initializeNotifications();
      } else {
        this.notifications = [];
        this.displayedNotifications = [];
        this.totalNotifications = 0;
        this.signalRService.stopConnection();
      }
    });

    this.authService.hasRole(['Admin', 'DataEntry']).subscribe(isAllowed => {
      this.isAllowedToEdit = isAllowed;
    });
   
  }

  ngAfterViewInit(): void {
    this.updateHeaderHeight();
  }

  updateHeaderHeight() {
    setTimeout(() => {
      this.headerHeight = this.headerBar?.nativeElement.offsetHeight ?? 0;
    });
  }

  loadUnreadCount() {
    this.signalRService.getUnreadCount().subscribe(({ count }) => {
      this.unreadCount = count;
    });
  }
  toggleLanguage(dir: any) {
    this.dir = dir == 'rtl' ? 'rtl' : 'ltr';
    this.translate.use(this.dir === 'rtl' ? 'ar' : 'en');
    this.currentLang = this.dir === 'rtl' ? 'ar' : 'en';
    this.toggleDirection(this.dir);
  }

  changeLanguage(lang: string) {
    this.translate.use(lang);
    this.toggleDirection(lang === 'ar' ? 'rtl' : 'ltr');
  }

  toggleDirection(dir: 'rtl' | 'ltr', isInit = false) {
    if (!isInit && localStorage.getItem('dir') !== dir) {
      location.reload();
    }
    this.directionService.setDirection(dir);
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    if (this.menuOpen && !this.userMenu.nativeElement.contains(event.target)) {
      this.menuOpen = false;
    }
    if (this.notificationsOpen && !this.notificationsMenu.nativeElement.contains(event.target)) {
      this.notificationsOpen = false;
    }
    if (this.isNavOpen && this.isMobile) {
      const target = event.target as HTMLElement;
      if (!target.closest('.mobile-nav-container') && !target.closest('.hamburger-menu')) {
        this.closeMobileNav();
      }
    }
  }

  toggleMenu() {
    this.menuOpen = !this.menuOpen;
  }

  logOut() {
    this.menuOpen = false;
    this.auth.logout();
    this.router.navigate(['/']).then(() => {
      window.location.reload(); // force full reload
    });

  }

  toggoleNav() {
    this.isNavOpen = !this.isNavOpen;
  }

  closeMobileNav() {
    this.isNavOpen = false;
  }

  toggleNotifications() {
    this.notificationsOpen = !this.notificationsOpen;
    if (this.notificationsOpen && this.notifications.length < this.ITEMS_PER_PAGE) {
      this.loadMoreNotifications();
    }
  }

  private initializeNotifications(): void {
    this.signalRService.startConnection();
    // this.signalRService.registerHandlers();

    this.signalRService.notification$.subscribe(notification => {
      this.unreadCount++;
      if (notification) {
        this.notifications = [notification, ...this.notifications];
        this.displayedNotifications = [...this.notifications];
        this.totalNotifications++;
      }
    });

    if (this.user) {
      this.loadInitialNotifications();
    }
  }

  loadInitialNotifications() {
    this.signalRService.getNotifications(1, this.INITIAL_NOTIFICATIONS_COUNT).subscribe({
      next: (response: any) => {
        const { notifications, totalCount } = response;
        if (notifications) {
          this.notifications = notifications || [];
          this.totalNotifications = totalCount || 0;
          this.displayedNotifications = [...this.notifications];

          if (this.notifications.length > 0) {
            // this.signalRService.markNotificationsAsSeen(
            //   this.notifications.map(n => n.id)
            // ).subscribe();
          }
        }
      },
      error: (error) => {
        console.error('Error loading notifications:', error);
        this.notifications = [];
        this.displayedNotifications = [];
      }
    });
  }

  loadMoreNotifications() {
    if (this.isLoadingMore) return;

    this.isLoadingMore = true;
    this.currentPage++;

    this.signalRService.getNotifications(this.currentPage, this.ITEMS_PER_PAGE).subscribe({
      next: (response) => {

        const newNotifications = response.notifications || [];

        if (newNotifications.length > 0) {
          this.notifications = [...this.notifications, ...newNotifications];
          this.displayedNotifications = [...this.notifications];

          // this.signalRService.markNotificationsAsSeen(
          //   newNotifications.map((n: any) => n.id)
          // ).subscribe();
        }

        this.isLoadingMore = false;
      },
      error: (error) => {
        console.error('Error loading more notifications:', error);
        this.isLoadingMore = false;
      }
    });
  }


  markAllAsRead() {
    if (this.notifications.length === 0) return;

    const unreadNotifications = this.notifications.filter(n => !n.isRead).map(n => n.id);

    if (unreadNotifications.length === 0) return;

    this.signalRService.markAllNotificationsAsRead().subscribe({
      next: () => {
        this.notifications.forEach(notification => notification.isRead = true);
        this.displayedNotifications = [...this.notifications];
      },
      error: (error: any) => {
        console.error('Error marking notifications as read:', error);
      }
    });
  }

  getIconClass(type: string | undefined): string {
    switch (type?.trim()) {
      case 'CompanyProfileUpdate': return 'fa-building';
      case 'Inquiry': return 'fa-envelope-open-text';
      case 'Report': return 'fa-chart-line';
      case 'File': return 'fa-file-alt';
      case 'Alert': return 'fa-exclamation-circle';
      default: return 'fa-bell';
    }
  }

  getTagLabel(type: string | undefined): string {
    switch (type?.trim()) {
      case 'CompanyProfileUpdate': return 'تحديث شركة';
      case 'Inquiry': return 'استفسار';
      case 'Alert': return 'تنبيه';
      default: return 'إشعار';
    }
  }

  getTagStyles(type: string | undefined): string {
    switch (type?.trim()) {
      case 'CompanyProfileUpdate': return 'bg-blue-100 text-blue-700';
      case 'Inquiry': return 'bg-yellow-100 text-yellow-700';
      case 'Alert': return 'bg-red-100 text-red-700';
      default: return 'bg-gray-200 text-gray-800';
    }
  }


  getUnreadCount(): number {
    return this.unreadCount;
  }
  markAsRead(id: number): void {
    this.signalRService.markNotificationAsRead(id).subscribe({
      next: () => {
        const notification = this.notifications.find(n => n.id == id);
        if (notification && !notification.isRead) {
          notification.isRead = true;
          this.loadUnreadCount();
        }
      },
      error: (err) => {
        console.error(`Failed to mark notification ${id} as read`, err);
      }
    });
  }


  userStats: any;
  loadUserStats() {
    this.authService.getUserStats().subscribe((stats) => {
      this.userStats = stats;

    });
  }

  // markAllAsRead() {
  //   this.signalRService.markAllNotificationsAsRead().subscribe({
  //     next: () => {
  //       this.notifications.forEach(notification => notification.isRead = true);
  //       this.displayedNotifications = [...this.notifications];
  //     }
  //   });
  // }



}
