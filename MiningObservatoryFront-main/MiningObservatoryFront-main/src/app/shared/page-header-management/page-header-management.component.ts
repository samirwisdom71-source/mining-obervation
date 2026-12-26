import { Component, Input, OnInit, ViewChild } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { PageHeaderDto } from '../../models/static.model';
import { SectionService } from '../../services/section.service';
import { ToastrService } from 'ngx-toastr';
import { FormsModule, NgForm } from '@angular/forms';
import { switchMap } from 'rxjs';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-page-header-management',
  standalone: true,
  imports: [RouterModule, FormsModule, TranslateModule, CommonModule],
  templateUrl: './page-header-management.component.html',
  styleUrl: './page-header-management.component.scss'
})
export class PageHeaderManagementComponent implements OnInit {
  @ViewChild('pageHeaderForm') pageHeaderForm!: NgForm;
  pageIdentifier = ""
  pageHeader = {} as PageHeaderDto

  constructor(
    private route: ActivatedRoute,
    private sectionService: SectionService,
    private toaster: ToastrService,
    private translate: TranslateService
  ) {
  }
  ngOnInit(): void {
    this.route.params.pipe(switchMap((data: any) => {
      this.pageIdentifier = data['pageId'];
      this.pageHeader.pageIdentifier = this.pageIdentifier;
      return this.sectionService.getPageHeader(this.pageIdentifier)
    })).subscribe((res: any) => {
      this.pageHeader = { ...this.pageHeader, ...res.result };
      this.remainingCharacters = this.pageHeader.title.length;
      this.remainingCharactersEn = this.pageHeader.titleEn.length;
      this.remainingDescCharacters = this.pageHeader.content.length;
      this.remainingDescCharactersEn = this.pageHeader.contentEn.length;
    })
  }
  isSubmitted = false;
  onSubmit() {
    this.isSubmitted = true;
    if (this.pageHeaderForm.valid) {
      this.sectionService.createPageHeader(this.pageHeader).subscribe((res) => {
        this.toaster.success(this.translate.instant('savedSuccessfully'));
        this.isSubmitted = false;
      }, ({ error }) => {
        this.isSubmitted = true;
        this.toaster.error(error.errorMessage);
      })
    }
  }


  maxTitleCharacters = 50;
  remainingCharacters = 0;
  maxTitleCharactersEn = 50;
  remainingCharactersEn = 0;
  isTitleExceed = false;
  isTitleExceedEn = false;

  updateRemainingCharacters() {
    this.remainingCharacters = this.pageHeader.title.length;
    if (this.remainingCharacters > this.maxTitleCharacters) {
      this.isTitleExceed = true;
      return;
    }
  }
  updateRemainingCharactersEn() {
    this.remainingCharactersEn = this.pageHeader.titleEn.length;
    if (this.remainingCharactersEn > this.maxTitleCharactersEn) {
      this.isTitleExceedEn = true;
      return;
    }
  }

  maxDescCharacters = 300;
  maxDescCharactersEn = 300;
  remainingDescCharacters = 0;
  remainingDescCharactersEn = 0;

  updateRemainingDescCharacters() {

    this.remainingDescCharacters = this.pageHeader.content.length;
    if (this.remainingCharacters > this.maxDescCharacters) {
      return;
    }

  }
  updateRemainingDescCharactersEn() {

    this.remainingDescCharactersEn = this.pageHeader.contentEn.length;
    if (this.remainingCharactersEn > this.remainingDescCharactersEn) {
      return;
    }

  }
}
