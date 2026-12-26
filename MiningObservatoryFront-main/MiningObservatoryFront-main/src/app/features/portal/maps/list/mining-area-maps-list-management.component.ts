import { Component, ViewChild } from '@angular/core';
import { Router, ActivatedRoute, RouterModule } from '@angular/router';
import { ConfirmationService } from 'primeng/api';
import { ConfirmPopup, ConfirmPopupModule } from 'primeng/confirmpopup';
import { ToastrService } from 'ngx-toastr';
import { ButtonModule } from 'primeng/button';
import { environment } from '../../../../../environments/environment.development';
import { MiningAreaMapsService } from '../../../../services/MiningAreaMapsService';
import { TranslateModule } from '@ngx-translate/core';


@Component({
    selector: 'app-mining-area-maps-list-management',
    standalone: true,
    imports: [RouterModule, ConfirmPopupModule, ButtonModule, TranslateModule],
    templateUrl: './mining-area-maps-list-management.component.html',
    styleUrl: './mining-area-maps-list-management.component.scss',
    providers: [ConfirmationService]
})
export class MiningAreaMapsListManagementComponent {
    @ViewChild(ConfirmPopup) confirmPopup!: ConfirmPopup;

    apiUrl = environment.base_url;
    mapsList: any[] = [];

    constructor(
        private toastr: ToastrService,
        private router: Router,
        private route: ActivatedRoute,
        private miningAreaMapsService: MiningAreaMapsService,
        private confirmationService: ConfirmationService
    ) { }

    ngOnInit(): void {
        this.fetchMaps();
    }

    fetchMaps(): void {
        this.miningAreaMapsService.getAllMaps().subscribe({
            next: (response: any[]) => {
                this.mapsList = response;
            },
            error: (err: any) => {
                this.toastr.error('خطأ أثناء تحميل الخرائط');
            }
        });
    }

    addMap(): void {
        this.router.navigate(['/portal', 'maps-management']);
    }

    editMap(id: number): void {
        this.router.navigate(['/portal', 'maps-management', id]);
    }

    confirmDelete(event: Event, id: number): void {
        this.confirmationService.confirm({
            target: event.target as EventTarget,
            message: 'هل تريد تأكيد حذف الخريطة؟',
            accept: () => {
                this.miningAreaMapsService.deleteMap(id).subscribe({
                    next: () => {
                        this.toastr.success('تم حذف الخريطة بنجاح');
                        this.fetchMaps();
                    },
                    error: () => {
                        this.toastr.error('حدث خطأ أثناء حذف الخريطة');
                    }
                });
            },
            reject: () => {
                this.toastr.info('تم إلغاء الحذف');
            }
        });
    }

    accept(): void {
        this.confirmPopup.onAccept();
    }

    reject(): void {
        this.confirmPopup.onReject();
    }
}
