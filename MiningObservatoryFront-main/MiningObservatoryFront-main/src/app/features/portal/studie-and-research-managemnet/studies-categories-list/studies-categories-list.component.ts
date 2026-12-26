import { Component, OnInit, ViewChild } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { StudyService } from '../../../../services/study.service';
import { DirectionService } from '../../../../services/direction.service';
import { ConfirmationService } from 'primeng/api';
import { ConfirmPopup, ConfirmPopupModule } from 'primeng/confirmpopup';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { environment } from '../../../../../environments/environment.development';

@Component({
  selector: 'app-studies-categories-list',
  standalone: true,
  imports: [TranslateModule, CommonModule, RouterModule, FormsModule, ConfirmPopupModule, ButtonModule],
  templateUrl: './studies-categories-list.component.html',
  styleUrl: './studies-categories-list.component.scss',
  providers: [ConfirmationService]
})
export class StudiesCategoriesListComponent implements OnInit {
  apiUrl = environment.base_url;
  @ViewChild(ConfirmPopup) confirmPopup!: ConfirmPopup;
  categoryList = [] as any[]
  direction: "ltr" | "rtl";
  constructor(
    private studiesService: StudyService,
    private router: Router,
    private confirmationService: ConfirmationService,
    private directionService: DirectionService,
    private toasterService: ToastrService,
    private translate: TranslateService
  ) {
  }
  ngOnInit(): void {
    this.studiesService.getStudyCategories().subscribe((res) => {
      this.categoryList = res;
    })
    this.directionService.direction$.subscribe((direction) => {
      this.direction = direction;
    })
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
      message: this.translate.instant('confirmDelete'),
      accept: () => {
        this.studiesService.deleteCategory(id).subscribe(res => {
          this.toasterService.success(this.translate.instant('categoryDeletedSuccessfully'));
          this.categoryList = [...this.categoryList.filter(category => category.id !== id)];
        }, (err) => {
          console.log("err", err);
          this.toasterService.warning(err.error)
        })
      },
      reject: () => {
        this.toasterService.info(this.translate.instant('deleteCancelledInfo'));
      }
    });
  }
  addCategory() {
    this.router.navigate(['/portal', 'studies-category']);
  }
  updateCategory(id: number) {
    this.router.navigate(['/portal', 'studies-category', id]);
  }
}
