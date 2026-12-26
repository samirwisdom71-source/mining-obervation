import { Component, OnInit, ViewChild } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { AutoCompleteCompleteEvent, FontAwesomeService } from '../../../../services/font-awesome.service';
import { AutoCompleteModule } from 'primeng/autocomplete';
import { CommonModule } from '@angular/common';
import { ConfirmPopup } from 'primeng/confirmpopup';
import { ConfirmationService } from 'primeng/api';
import { ToastrService } from 'ngx-toastr';
import { ConfirmPopupModule } from 'primeng/confirmpopup';
import { SectionService } from '../../../../services/section.service';
import { TranslateModule } from '@ngx-translate/core';
@Component({
  selector: 'app-mining-sector-workforce-management',
  standalone: true,
  imports: [RouterModule, FormsModule, TranslateModule, ConfirmPopupModule, AutoCompleteModule, CommonModule, FormsModule, DialogModule, ButtonModule],
  templateUrl: './mining-sector-workforce-management.component.html',
  styleUrl: './mining-sector-workforce-management.component.scss',
  providers: [ConfirmationService]
})
export class MiningSectorWorkforceManagementComponent implements OnInit {
  staticId = "MiningSectorWorkforceSectionId";
  @ViewChild('modalForm') modalForm!: NgForm;
  @ViewChild('modalUpdateForm') modalUpdateForm!: NgForm;
  @ViewChild('SectionDataForm') sectionDataForm!: NgForm;

  isSubmitted = false;
  sectorData = {
    id: 0,
    title: "",
    titleEn: "",
    description: "",
    numberSections: [] as any[]
  }
  title = ''
  titleEn = ''
  description = ''
  descriptionEn = ''
  hasSelectedIcon = false;
  statisticsSummary = ''
  set searchIconTerm(value: any) {
    if (!value) {
      this.hasSelectedIcon = false;
    }
    this.numberRow.icon = `${value['prefix']}  fa-${value['id']}`
    this._searchIconTerm = value;
  }
  get searchIconTerm() {

    return this._searchIconTerm;
  }
  _searchIconTerm!: any;

  searchIconFilterd = [] as {
    id: string
    label: string
    family: string
    prefix: string
    style: string
  }[];
  constructor(
    private fontAwesomeService: FontAwesomeService,
    private toasterService: ToastrService,
    private confirmationService: ConfirmationService,
    private sectionService: SectionService

  ) {


  }
  ngOnInit(): void {
    this.sectionService.GetNumberSection(this.staticId).subscribe((res: any) => {
      this.numberEntities = res.sectionNumbers;
      this.title = res.title;
      this.titleEn = res.titleEn;
      this.description = res.description;
      this.descriptionEn = res.descriptionEn;
    })
  }


  filterIcon(even: AutoCompleteCompleteEvent) {
    this.fontAwesomeService.getIconByQuery(this.searchIconTerm).subscribe((x: any) => {
      this.searchIconFilterd = x['icons'];
    })
  }

  addMetricCard() {
    this.visible = true;
  }
  visible: boolean = false;

  showDialog() {
    this.visible = true;
  }

  closeDialog() {
    this.visible = false;
  }
  onSelectIcon(event: any) {
    this.hasSelectedIcon = true;

  }
  icon: string = "";
  @ViewChild(ConfirmPopup) confirmPopup!: ConfirmPopup;

  accept() {
    this.confirmPopup.onAccept();
  }

  reject() {
    this.confirmPopup.onReject();
  }

  confirm(event: Event, id: string) {
    this.confirmationService.confirm({
      target: event.target as EventTarget,
      message: 'هل تريد تأكيد المسح',
      accept: () => {
        this.sectionService.DeleteSectionNumber(id).subscribe((res) => {
          this.numberEntities = this.numberEntities.filter((item) => item.id !== id);
          this.toasterService.success("تم حذف البيانات بنجاح");
        });

      },
      reject: () => {
        this.toasterService.info("تم الغاء المسح");
      }
    });
  }

  numberRow = {
    id: 0,
    statisticsSummary: "",
    title: "",
    titleEn: "",
    icon: ""

  }
  numberEntities = [] as any[];
  onModalSubmit() {
    if (this.modalForm.valid) {
      this.numberRow.icon = `${this.searchIconTerm['prefix']}  fa-${this.searchIconTerm['id']}`;
      this.numberEntities = [...this.numberEntities, this.numberRow];
      this.numberRow = {
        id: 0,
        statisticsSummary: "",
        title: "",
        titleEn: "",
        icon: ""
      }
      this.closeDialog();
      this.hasUnsavedChanges = true;
    } else {
      this.toasterService.warning("أكمل الحقل المطلوب");
    }
  }
  onsubmit() {
    if (this.sectionDataForm.valid) {
      this.isSubmitted = true;
      this.sectionService.createNumberSection({
        staticIdentifier: this.staticId,
        title: this.title,
        titleEn: this.titleEn,
        descriptionEn: this.descriptionEn,
        statisticsSummary: this.statisticsSummary,
        description: this.description,
        sectionNumbers: this.numberEntities
      }).subscribe((res: any) => {
        this.isSubmitted = false;
        this.toasterService.success("تم حفظ البيانات بنجاح");
        this.hasUnsavedChanges = false;
      })
    } else {
      this.toasterService.warning("أكمل الحقل المطلوب");
    }
  }
  updateVisible = false;
  onUpdateModal(id: number) {
    this.updateVisible = true;
    this.numberRow = { ...this.numberEntities.find(x => x.id == id) };
  }

  onModalUpdateSubmit() {
    if (this.modalUpdateForm.invalid) {
      this.isSubmitted = true;
      this.toasterService.warning("أكمل الحقل المطلوب");
      return;
    }
    this.numberEntities = this.numberEntities.map((x: any) => {
      if (x.id == this.numberRow.id) {
        return {
          ...x,
          icon: this.searchIconTerm ? `${this.searchIconTerm['prefix']}  fa-${this.searchIconTerm['id']}` : x.icon,

          statisticsSummary: this.numberRow.statisticsSummary,
          title: this.numberRow.title,
          titleEn: this.numberRow.titleEn,
        }
      } else {
        return x
      }
    })

    this.updateVisible = false;
    this.hasUnsavedChanges = true;
  }

  hasUnsavedChanges = false;

  ngAfterViewInit() {
    this.sectionDataForm.valueChanges?.subscribe(() => {
      if (this.sectionDataForm.dirty) {
        this.hasUnsavedChanges = true;
      }
    });
  }
}
