import { Injectable, OnDestroy } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { BehaviorSubject, Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { AuthService } from './auth.service';
import { HttpClient } from '@angular/common/http';

export interface NotificationDto {
    id: string;
    title: string;
    message: string;
    type: string;
    isRead: boolean;
    createdAt: Date;
}

@Injectable({ providedIn: 'root' })
export class SignalRNotificationService implements OnDestroy {
    private hubConnection: signalR.HubConnection | null = null;
    private notificationSubject = new BehaviorSubject<NotificationDto | null>(null);
    private readonly baseUrl = environment.domain + 'api/';

    constructor(
        private authService: AuthService,
        private http: HttpClient
    ) { }

    get notification$(): Observable<NotificationDto | null> {
        return this.notificationSubject.asObservable();
    }

    /**
     * Initializes the SignalR connection.
     */
    public startConnection(): void {
        if (this.hubConnection) return;

        this.hubConnection = new signalR.HubConnectionBuilder()
            .withUrl(`${environment.domain}hubs/notifications`, {
                accessTokenFactory: () => this.authService.getToken()
            })
            .withAutomaticReconnect()
            .build();

        this.hubConnection
            .start()
            .then(() => {
                console.log('SignalR Connected');
                this.registerHandlers();
            })
            .catch(err => console.error('Error while starting SignalR connection:', err));
    }

    /**
     * Registers handlers for incoming messages.
     */
    public registerHandlers(): void {
        if (!this.hubConnection) return;

        this.hubConnection.on('ReceiveNotification', (notification: NotificationDto) => {
            console.log('Notification received:', notification);
            this.notificationSubject.next(notification);
        });
    }

    /**
     * Terminates the SignalR connection.
     */
    public stopConnection(): void {
        if (this.hubConnection) {
            this.hubConnection.stop()
                .then(() => console.log('🛑 SignalR disconnected'))
                .catch(err => console.error('❌ SignalR disconnection error:', err));
            this.hubConnection = null;
        }
    }

    ngOnDestroy(): void {
        this.stopConnection();
    }

    public getNotifications(pageNumber: number = 1, pageSize: number = 10): Observable<any> {
        return this.http.get<{
            items: NotificationDto[];
            totalCount: number;
            pageNumber: number;
            pageSize: number;
        }>(`${environment.domain}api/notifications/all`, {
            params: {
                pageNumber: pageNumber.toString(),
                pageSize: pageSize.toString()
            }
        });
    }

    markNotificationAsRead(notificationId: any): Observable<any> {
        return this.http.put(`${environment.domain}api/Notifications/read/${notificationId}`, {});
    }

    markAllNotificationsAsRead(): Observable<any> {
        return this.http.put(`${environment.domain}api/Notifications/readall`, {});
    }

    getUnreadCount(): Observable<any> {
        return this.http.get<number>(`${environment.domain}api/Notifications/unread/count`);
    }
}  
