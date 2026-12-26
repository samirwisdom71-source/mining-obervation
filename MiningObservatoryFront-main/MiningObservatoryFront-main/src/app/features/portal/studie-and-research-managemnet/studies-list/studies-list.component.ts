import { Component, ViewChild } from '@angular/core';
import { PaginatorComponent } from '../../../../shared/paginator/paginator.component';
import { IPaginator } from '../../../../models/paginator.model';
import { Router, RouterModule } from '@angular/router';
import { StudyService } from '../../../../services/study.service';
import { CommonModule } from '@angular/common';
import { ConfirmationService } from 'primeng/api';
import { ToastrService } from 'ngx-toastr';
import { ConfirmPopup } from 'primeng/confirmpopup';
import { Button } from 'primeng/button';
import { FormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
@Component({
  selector: 'app-studies-list',
  standalone: true,
  imports: [PaginatorComponent, TranslateModule, CommonModule, RouterModule, FormsModule, ConfirmPopup, Button],
  templateUrl: './studies-list.component.html',
  styleUrl: './studies-list.component.scss',
  providers: [ConfirmationService]
})
export class StudiesListComponent {
  studiesList = [] as any[]
  constructor(
    private toasterService: ToastrService,
    private router: Router,
    private studyService: StudyService,
    private confirmationService: ConfirmationService,
    private translate: TranslateService
  ) {
  }
  pageNumber = 1;
  page_size = 10;
  paginator = {} as IPaginator;
  pageChangeHandler(page: number) {
    this.pageNumber = page;
    this.fetchStudies();
  }
  pageSizeChangeHandler(pageSize: number) {
    this.page_size = pageSize;
    this.fetchStudies();
  }
  ngOnInit(): void {
    this.fetchStudies();
  }


  fetchStudies() {
    this.studyService.GetPagedStudies(this.pageNumber, this.page_size).subscribe(data => {
      this.page_size = data.pageSize;
      this.paginator.total_records = data.totalRecords;
      this.paginator.page = data.pageNumber;
      this.paginator.page = data.page;
      this.studiesList = data.data;
    });
  }
  addStudy() {
    this.router.navigate(['/portal', 'studies-details']);
  }
  deleteStudy(id: number) {
  }

  @ViewChild(ConfirmPopup) confirmPopup!: ConfirmPopup;

  accept() {
    this.confirmPopup.onAccept();
  }

  reject() {
    this.confirmPopup.onReject();
  }

  confirm(event: Event, id: any) {
    this.confirmationService.confirm({
      target: event.target as EventTarget,
      message: this.translate.instant('confirmDelete'),
      accept: () => {

        this.studyService.deleteStudy(id).subscribe(res => {
          this.toasterService.success(this.translate.instant('studyDeletedSuccessfully'));
          this.fetchStudies();
        })
      },
      reject: () => {
        this.toasterService.info(this.translate.instant('deleteCancelledInfo'));
      }
    });
  }

  ToggleStudyVisibility(id: number) {
    this.studiesList.find(item => item.id === id).isApproved = !this.studiesList.find(item => item.id === id).isApproved
    this.studyService.ToggleStudyVisibility(id, this.studiesList.find(item => item.id === id).isApproved).subscribe(res => {
      this.toasterService.success(this.translate.instant('studyVisibilityChanged'));
      this.fetchStudies();
    }, (err) => {
      this.toasterService.error(this.translate.instant('studyVisibilityChangeError'));
    })
  }
}
