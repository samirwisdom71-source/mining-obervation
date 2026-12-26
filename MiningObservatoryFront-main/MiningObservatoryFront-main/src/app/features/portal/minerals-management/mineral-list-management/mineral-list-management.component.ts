import { Component, ViewChild } from '@angular/core';
import { PaginatorComponent } from '../../../../shared/paginator/paginator.component';
import { Router, RouterModule } from '@angular/router';
import { IPaginator } from '../../../../models/paginator.model';
import { MineralsService } from '../../../../services/minerals.service';
import { mineral } from '../../../../models/minerals.model';
import { ConfirmationService } from 'primeng/api';
import { ConfirmPopup, ConfirmPopupModule } from 'primeng/confirmpopup';
import { ToastrService } from 'ngx-toastr';
import { ButtonModule } from 'primeng/button';
import { TranslateModule } from '@ngx-translate/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-mineral-list-management',
  standalone: true,
  imports: [PaginatorComponent, RouterModule, CommonModule, ConfirmPopupModule, ButtonModule, TranslateModule],
  templateUrl: './mineral-list-management.component.html',
  styleUrl: './mineral-list-management.component.scss',
  providers: [ConfirmationService]

})
export class MineralListManagementComponent {
  @ViewChild(ConfirmPopup) confirmPopup!: ConfirmPopup;

  mineralsList = [] as mineral[]
  constructor(private toasterService: ToastrService, private router: Router, private mineralsService: MineralsService, private confirmationService: ConfirmationService) {
  }
  addMineral() {
    this.router.navigate(['/portal', 'minerals-details-management']);
  }
  editeMineral(id: number) {
    this.router.navigate(['/portal', 'minerals-details-management', id]);
  }
  currentPage: number = 1;
  pageSize: number = 10;
  paginator = {} as IPaginator;
  pageChangeHandler(page: number) {
    this.currentPage = page;
    this.fetchMinerals();
  }
  pageSizeChangeHandler(pageSize: number) {
    this.pageSize = pageSize;
    this.currentPage = 1;
    this.fetchMinerals();
  }
  ngOnInit(): void {
    this.fetchMinerals();
  }

  fetchMinerals() {
    this.mineralsService.GetPagedMinerals(this.currentPage, this.pageSize).subscribe(data => {
      this.pageSize = data.pageSize;
      this.paginator.total_records = data.totalRecords;
      this.paginator.page = data.pageNumber;
      this.mineralsList = data.data;
    });
  }
  accept() {
    this.confirmPopup.onAccept();
  }

  reject() {
    this.confirmPopup.onReject();
  }

  confirm(event: Event, id: number) {
    this.confirmationService.confirm({
      target: event.target as EventTarget,
      message: 'هل تريد تأكيد المسح',
      accept: () => {
        this.mineralsService.deleteMineral(id).subscribe(res => {
          this.toasterService.success("تم حذف الخامات بنجاح");
          this.fetchMinerals();
        })
      },
      reject: () => {
        this.toasterService.info("تم الغاء المسح");
      }
    });
  }
}
