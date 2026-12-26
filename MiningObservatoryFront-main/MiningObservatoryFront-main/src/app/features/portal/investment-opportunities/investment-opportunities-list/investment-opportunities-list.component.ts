import { Component, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { ConfirmationService } from 'primeng/api';
import { ConfirmPopup, ConfirmPopupModule } from 'primeng/confirmpopup';
import { IPaginator } from '../../../../models/paginator.model';
import { CompanyService } from '../../../../services/company.service';
import { PaginatorComponent } from '../../../../shared/paginator/paginator.component';
import { ButtonModule } from 'primeng/button';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-investment-opportunities-list',
  standalone: true,
  imports: [PaginatorComponent, FormsModule, CommonModule, ConfirmPopupModule, ButtonModule, TranslateModule],
  templateUrl: './investment-opportunities-list.component.html',
  styleUrl: './investment-opportunities-list.component.scss',
  providers: [ConfirmationService]
})
export class InvestmentOpportunitiesListComponent {
  @ViewChild(ConfirmPopup) confirmPopup!: ConfirmPopup;

  investmentOpportunitiesList = [] as any[]
  constructor(private toasterService: ToastrService,
    private router: Router,
    private confirmationService: ConfirmationService,
    private companyService: CompanyService) {
  }
  addInvestmentOpportunity() {
    this.router.navigate(['/portal', 'investment-opportunities']);
  }
  editeInvestmentOpportunity(id: number) {
    this.router.navigate(['/portal', 'investment-opportunities', id]);
  }
  pageNumber = 1;
  page_size = 10;
  paginator = {} as IPaginator;
  pageChangeHandler(page: number) {
    this.pageNumber = page;
    this.fetchInvestmentOpportunities();
  }
  pageSizeChangeHandler(pageSize: number) {
    this.page_size = pageSize;
    this.fetchInvestmentOpportunities();
  }
  ngOnInit(): void {
    this.fetchInvestmentOpportunities();
  }

  fetchInvestmentOpportunities() {
    this.companyService.GetPagedInvestmentOpportunities(this.pageNumber, this.page_size).subscribe((data: any) => {
      this.page_size = data.pageSize;
      this.paginator.total_records = data.totalRecords;
      this.paginator.page = data.pageNumber;
      this.investmentOpportunitiesList = data.data;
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
        this.companyService.deleteInvestmentOpportunity(id).subscribe(res => {
          this.toasterService.success("تم الحذف  بنجاح");
          this.fetchInvestmentOpportunities();
        })
      },
      reject: () => {
        this.toasterService.info("تم الغاء المسح");
      }
    });
  }


  toggleInvestmentOpportunitiesVisibility(id: number) {

    this.investmentOpportunitiesList.find(item => item.id === id).isApproved = !this.investmentOpportunitiesList.find(item => item.id === id).isApproved
    this.companyService.toggleInvestmentOpportunitiesVisibility(id, this.investmentOpportunitiesList.find(item => item.id === id).isApproved).subscribe(res => {
      this.toasterService.success("تم تغيير حالة الفرصة بنجاح");
      this.fetchInvestmentOpportunities();
    }, (err) => {
      this.toasterService.error("حدث خطأ أثناء التغيير حالة الفرصة الرجاء المحاولة مرة أخرى");
    })
  }
}
