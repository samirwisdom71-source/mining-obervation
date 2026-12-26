import { Component, ViewChild } from '@angular/core';
import { ConfirmPopup, ConfirmPopupModule } from 'primeng/confirmpopup';
import { environment } from '../../../../environments/environment.development';
import { ConfirmationService } from 'primeng/api';
import { DirectionService } from '../../../services/direction.service';
import { ToastrService } from 'ngx-toastr';
import { CommonService } from '../../../services/common.service';
import { IPaginator } from '../../../models/paginator.model';
import { TranslateModule } from '@ngx-translate/core';
import { ButtonModule } from 'primeng/button';
import { CommonModule } from '@angular/common';
import { DialogModule } from 'primeng/dialog';
import { PaginatorModule } from 'primeng/paginator';
import { PaginatorComponent } from '../../../shared/paginator/paginator.component';

@Component({
  selector: 'app-inquiries-list',
  standalone: true,
  imports: [
    CommonModule,
    TranslateModule,
    PaginatorComponent,
    DialogModule,
    ConfirmPopupModule,
    ButtonModule,
    PaginatorModule
  ],
  templateUrl: './inquiries-list.component.html',
  styleUrl: './inquiries-list.component.scss',
  providers: [ConfirmationService]
})
export class InquiriesListComponent {

  apiUrl = environment.base_url;
  @ViewChild(ConfirmPopup) confirmPopup!: ConfirmPopup;
  InquiriesList: any[] = [];
  direction = 'ltr';
  currentPage = 1;
  pageSize = 10;
  paginator = {} as IPaginator;
  sortDirection: 'asc' | 'desc' | 'none' = 'none';

  // Pagination properties
  first: number = 0;
  rowsPerPage: number = 10;
  paginatedInquiries: any[] = [];

  constructor(private confirmationService: ConfirmationService, private commonService: CommonService, private directionService: DirectionService, private toasterService: ToastrService) {
  }
  ngOnInit(): void {
    this.directionService.direction$.subscribe((direction) => {
      this.direction = direction;
    })
    this.fetchInquery();
    this.updatePaginatedInquiries();
  }

  private updatePaginatedInquiries() {
    const startIndex = (this.currentPage - 1) * this.pageSize;
    const endIndex = startIndex + this.pageSize;
    this.paginatedInquiries = this.InquiriesList.slice(startIndex, endIndex);
  }


  pageChangeHandler(page: number) {
    this.currentPage = page;
    this.updatePaginatedInquiries();
  }
  pageSizeChangeHandler(pageSize: number) {
    this.pageSize = pageSize;
    this.currentPage = 1;
    this.updatePaginatedInquiries();
  }

  accept() {
    this.confirmPopup.onAccept();
  }
  reject() {
    this.confirmPopup.onReject();
  }

  confirm(event: Event, id: any) {
    this.confirmationService.confirm({
      target: event.target as EventTarget,
      message: this.direction == 'rtl' ? 'هل أنت متأكد من حذف  الأستفسار  ؟' : 'Are you sure you want to delete this?',
      accept: () => {
        this.commonService.deleteInquiry(id).subscribe(res => {
          this.toasterService.success("تم حذف الأستفسار بنجاح");
          this.InquiriesList = [...this.InquiriesList.filter(inq => inq.id !== id)];
        }, (err) => {
          console.log("err", err);
          this.toasterService.warning(err.error)
        })
      },
      reject: () => {
        this.toasterService.info("تم الغاء المسح");
      }
    });
  }
  fetchInquery() {
    this.commonService.GetPagedInquiry(this.currentPage, this.pageSize).subscribe(data => {
      this.pageSize = data.pageSize;
      this.paginator.total_records = data.totalRecords;
      this.paginator.page = data.pageNumber;
      this.InquiriesList = data.data;
      this.updatePaginatedInquiries();
    });
  }
  visible = false;
  selectedInquiry = {} as any
  view(id: number) {
    this.selectedInquiry = this.InquiriesList.find(item => item.id === id);
    this.visible = true;

  }

  sortByDate() {
    if (this.sortDirection === 'none') {
      this.sortDirection = 'asc';
    } else if (this.sortDirection === 'asc') {
      this.sortDirection = 'desc';
    } else {
      this.sortDirection = 'none';
    }

    this.InquiriesList.sort((a, b) => {
      const dateA = new Date(a.createdDate).getTime();
      const dateB = new Date(b.createdDate).getTime();

      if (this.sortDirection === 'asc') {
        return dateA - dateB;
      } else if (this.sortDirection === 'desc') {
        return dateB - dateA;
      }
      return 0;
    });

    this.updatePaginatedInquiries();
  }

  // ... existing code ...
  isCopied = false;

  copyToClipboard(text: string) {
    navigator.clipboard.writeText(text).then(() => {
      this.isCopied = true;
      setTimeout(() => {
        this.isCopied = false;
      }, 2000); // Reset after 2 seconds
    }).catch(err => {
      console.error('Failed to copy text: ', err);
      this.toasterService.error(this.direction === 'rtl' ? 'فشل نسخ البريد الإلكتروني' : 'Failed to copy email');
    });
  }

}
