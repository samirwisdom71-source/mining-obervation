import { Component, OnInit, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { NewsService } from '../../../services/news.service';
import { CommonModule } from '@angular/common';
import { PaginatorComponent } from '../../../shared/paginator/paginator.component';
import { IPaginator } from '../../../models/paginator.model';
import { ConfirmationService } from 'primeng/api';
import { ConfirmPopup } from 'primeng/confirmpopup';
import { ToastrService } from 'ngx-toastr';
import { Button } from 'primeng/button';
import { TranslateModule } from '@ngx-translate/core';


@Component({
  selector: 'app-new-management',
  standalone: true,
  imports: [RouterModule, FormsModule, CommonModule, TranslateModule, Button, ConfirmPopup, PaginatorComponent],
  templateUrl: './new-management.component.html',
  styleUrl: './new-management.component.scss',
  providers: [ConfirmationService]
})
export class NewManagementComponent implements OnInit {
  @ViewChild(ConfirmPopup) confirmPopup!: ConfirmPopup;
  newsList = [] as any[]
  constructor(private router: Router, private newsService: NewsService, private confirmationService: ConfirmationService, private toasterService: ToastrService) {
  }
  pageNumber = 1;
  page_size = 5;
  paginator = {} as IPaginator;
  pageChangeHandler(page: number) {
    this.pageNumber = page;
    this.fetchNews();
  }
  pageSizeChangeHandler(pageSize: number) {
    this.page_size = pageSize;
    this.fetchNews();
  }
  ngOnInit(): void {
    this.fetchNews();
  }
  addNews() {
    this.router.navigate(['/portal', 'news-details-management']);
  }
  fetchNews() {
    this.newsService.GetPagedNews(this.pageNumber, this.page_size).subscribe(data => {
      this.page_size = data.pageSize;
      this.paginator.total_records = data.totalRecords;
      this.paginator.page = data.pageNumber;
      this.paginator.page = data.page;
      this.newsList = data.data;
    });
  }

  accept() {
    this.confirmPopup.onAccept();
  }

  reject() {
    this.confirmPopup.onReject();
  }

  confirm(event: Event, id: number) {
    console.log("iddddd", id);
    this.confirmationService.confirm({
      target: event.target as EventTarget,
      message: 'هل تريد تأكيد المسح',
      accept: () => {
        this.newsService.DeleteNews(id).subscribe(res => {
          this.toasterService.success("تم حذف الخامات بنجاح");
          this.fetchNews();
        })
      },
      reject: () => {
        this.toasterService.info("تم الغاء المسح");
      }
    });
  }
  isNewsVisible = false;
  ToggleNewsVisibility(id: number) {
    this.newsList.find(item => item.id === id).isApproved = !this.newsList.find(item => item.id === id).isApproved
    this.newsService.ToggleNewsVisibility(id, this.newsList.find(item => item.id === id).isApproved).subscribe(res => {
      this.toasterService.success("تم تغيير وضعية الخبر بنجاح");
      this.fetchNews();
    }, (err) => {
      this.toasterService.error("حدث خطأ أثناء التغيير وضعية الخبر الرجاء المحاولة مرة أخرى");
    })
  }
}
