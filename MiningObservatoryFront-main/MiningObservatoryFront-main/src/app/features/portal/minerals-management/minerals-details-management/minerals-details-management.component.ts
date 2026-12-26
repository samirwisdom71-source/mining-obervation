import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { environment } from '../../../../../environments/environment.development';
import { CommonModule } from '@angular/common';
import { MineralsService } from '../../../../services/minerals.service';
import { FormArray, FormBuilder, FormGroup, FormsModule, NgForm, ReactiveFormsModule, Validators } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { switchMap } from 'rxjs';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { DirectionService } from '../../../../services/direction.service';
import { QuillModule } from 'ngx-quill';
import { MessageService } from 'primeng/api';
import { DomSanitizer } from '@angular/platform-browser';

@Component({
  selector: 'app-minerals-details-management',
  standalone: true,
  imports: [RouterModule, TranslateModule, QuillModule, CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './minerals-details-management.component.html',
  styleUrl: './minerals-details-management.component.scss',
  providers: [MessageService]
})
export class MineralsDetailsManagementComponent implements OnInit {
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;
  @ViewChild('minralMainForm') minralMainForm!: NgForm;
  apiUrl = environment.base_url;
  mainMinralData = { description: '', descriptionEn: '', name: '', nameEn: '', mineralsImage: '' } as any;
  isFileUploaded = false;
  isEditMode = false;
  fileName = ""
  file!: File;
  id = 0;
  uploadedImageUrl: string | ArrayBuffer | null = null;
  triggerFileInput() {
    this.fileInput.nativeElement.click();
  }


  propertiesFormTable!: FormGroup;
  mineralIndustryFormTable!: FormGroup;
  constructor(
    private mineralsService: MineralsService,
    private fb: FormBuilder,
    private toasterService: ToastrService,
    private route: ActivatedRoute,
    private router: Router,
    private directionService: DirectionService,
    private el: ElementRef,
    private translate: TranslateService,
    private messageService: MessageService,
    private sanitizer: DomSanitizer
  ) {
    this.propertiesFormTable = this.fb.group({
      rows: this.fb.array([]),
    });
  }
  ngOnInit(): void {
    this.propertiesFormTable = this.fb.group({
      rows: this.fb.array([]),
    });
    this.mineralIndustryFormTable = this.fb.group({
      industryRows: this.fb.array([]),
    });
    this.route.params.pipe(switchMap((data: any) => {
      this.id = data.id;
      if (data.id) {
        this.isEditMode = true;
      }
      return this.mineralsService.GetMineralsDetails(data.id)
    })).subscribe((res) => {
      this.mainMinralData.name = res.result.name;
      this.mainMinralData.nameEn = res.result.nameEn;
      this.remainingNameCharacters = res.result.name.length;
      this.mainMinralData.description = res.result.description;
      this.mainMinralData.descriptionEn = res.result.descriptionEn;
      this.mainMinralData.mineralsImage = res.result.mineralsImage;
      this.remainingDescCharacters = res.result.description.length;
      this.populateIndustryRows(res.result.industries);
      this.populatePropertRows(res.result.properties);

    })
    this.directionService.direction$.subscribe((direction) => {
      this.direction = direction;
    })
  }

  readonly MAX_FILE_SIZE = 500 * 1024; // 500KB
  readonly ALLOWED_TYPES = ['image/jpeg', 'image/png', 'image/webp'];
  readonly MIN_WIDTH = 800;
  readonly MIN_HEIGHT = 600;
  readonly MAX_WIDTH = 1200;
  readonly MAX_HEIGHT = 900;
  readonly ASPECT_RATIO = 4 / 3;
  readonly ASPECT_RATIO_TOLERANCE = 0.1; // Allow 10% deviation from ideal ratio

  onFileChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;

    const file = input.files[0];

    // Correct MAX_FILE_SIZE (5MB)
    const MAX_FILE_SIZE = 5 * 1024 * 1024; // 5MB in bytes
    const ALLOWED_TYPES = ['image/jpeg', 'image/png', 'image/webp']; // example allowed types
    const MIN_WIDTH = 100;
    const MIN_HEIGHT = 100;
    const MAX_WIDTH = 4000;
    const MAX_HEIGHT = 4000;
    const ASPECT_RATIO = 4 / 3;
    const ASPECT_RATIO_TOLERANCE = 0.05; // 5% deviation allowed

    // Validate file type
    if (!ALLOWED_TYPES.includes(file.type)) {
      this.toasterService.error(
        this.translate.instant('fileFormatDescription'),
        this.translate.instant('validationError'),
        { enableHtml: true }
      );
      input.value = '';
      return;
    }

    // Validate file size
    if (file.size > MAX_FILE_SIZE) {
      this.toasterService.error(
        this.translate.instant('fileSizeDescription') + ' (Max 5MB)',
        this.translate.instant('validationError'),
        { enableHtml: true }
      );
      input.value = '';
      return;
    }

    const reader = new FileReader();
    reader.onload = (e: ProgressEvent<FileReader>) => {
      const img = new Image();
      img.onload = () => {
        const width = img.width;
        const height = img.height;
        const actualRatio = width / height;
        const ratioDeviation = Math.abs(actualRatio - ASPECT_RATIO);

        if (
          width < MIN_WIDTH ||
          height < MIN_HEIGHT ||
          width > MAX_WIDTH ||
          height > MAX_HEIGHT ||
          ratioDeviation > ASPECT_RATIO_TOLERANCE
        ) {
          this.toasterService.error(
            this.translate.instant('dimensionsDescription') +
            ` (${MIN_WIDTH}x${MIN_HEIGHT} to ${MAX_WIDTH}x${MAX_HEIGHT}, approx 4:3 ratio)`,
            this.translate.instant('validationError'),
            { enableHtml: true }
          );
          input.value = '';
          return;
        }

        // If all validations pass
        this.file = file;
        this.isFileUploaded = true;
        this.fileName = file.name;
        this.mainMinralData.mineralsImage = e.target?.result;
      };

      img.onerror = () => {
        this.toasterService.error(
          this.translate.instant('imageLoadError') || 'Invalid image file.',
          this.translate.instant('validationError'),
          { enableHtml: true }
        );
        input.value = '';
      };

      img.src = e.target?.result as string;
    };

    reader.onerror = () => {
      this.toasterService.error(
        this.translate.instant('fileReadError') || 'Error reading file.',
        this.translate.instant('validationError'),
        { enableHtml: true }
      );
      input.value = '';
    };

    reader.readAsDataURL(file);
  }


  get rows(): FormArray {
    return this.propertiesFormTable.get('rows') as FormArray;
  }

  get industryRows(): FormArray {
    return this.mineralIndustryFormTable.get('industryRows') as FormArray;
  }
  propertiesHasUnsavedChanges = false;
  IndusralHasUnsavedChanges = false;
  selectPropertyRowIndex = 0;
  selectIndustryRowIndex = 0;
  addMineralPropertyCard() {
    if (this.propertiesFormTable.valid) {
      this.propertiesHasUnsavedChanges = true;
      const row = this.fb.group({
        id: [0],
        title: ['', Validators.required],
        description: ['', Validators.required],
        titleEn: ['', Validators.required],
        descriptionEn: ['', Validators.required],
      });
      this.rows.push(row);
      this.selectPropertyRowIndex = this.rows.length - 1;
      this.isPropertyEditMode = true;
    } else {
      this.toasterService.warning("اكمل الصف الحالي قبل البدء في صف أخر");
    }
  }
  DeleteMineralProperty(index: number) {
    this.rows.removeAt(index);
  }

  DeleteMineralIndustry(index: number) {
    this.industryRows.removeAt(index);
  }
  isPropertyEditMode = false;
  isIndustryEditMode = false;
  editPropertyRow(i: number) {
    this.selectPropertyRowIndex = i;
    this.isPropertyEditMode = true;
  }
  editIndustralRow(i: number) {
    this.selectIndustryRowIndex = i;
    this.isIndustryEditMode = true;
  }
  saveNewRow(i: number) {
    this.selectPropertyRowIndex = 0;
    this.isPropertyEditMode = false;
  }
  saveIndustryNewRow(index: number) {
    const row = this.industryRows.at(index);

    if (row.invalid) {
      if (row.get('title')?.hasError('required')) {
        this.messageService.add({
          severity: 'error',
          summary: this.translate.instant('validationError'),
          detail: this.translate.instant('fieldRequired') + ' (' + this.translate.instant('title') + ' - عربي)',
          life: 3000
        });
      }

      if (row.get('titleEn')?.hasError('required')) {
        this.messageService.add({
          severity: 'error',
          summary: this.translate.instant('validationError'),
          detail: this.translate.instant('fieldRequired') + ' (' + this.translate.instant('title') + ' - En)',
          life: 3000
        });
      }

      if (row.get('preview')?.hasError('required')) {
        this.messageService.add({
          severity: 'error',
          summary: this.translate.instant('validationError'),
          detail: this.translate.instant('fieldRequired') + ' (' + this.translate.instant('image') + ')',
          life: 3000
        });
      }

      this.showValidationErrors();

      return;
    }

    this.selectIndustryRowIndex = 0;
    this.isIndustryEditMode = false;
  }
  saveChanges() {
    console.log(this.propertiesFormTable.value);
  }
  // ==============industry===========================
  minralIndustryHasUnsavedChanges = false;
  addMineralIndustry() {

    if (this.mineralIndustryFormTable.valid) {
      this.minralIndustryHasUnsavedChanges = true;
      const row = this.fb.group({
        title: ['', Validators.required],
        titleEn: ['', Validators.required],
        industryImage: [null],
        file: [null],
        preview: [null], // Stores the base64 string for preview
      });
      this.industryRows.push(row);
      this.selectIndustryRowIndex = this.industryRows.length - 1;
      this.isIndustryEditMode = true;
    } else {
      this.toasterService.warning("اكمل الصف الحالي قبل البدء في صف أخر");
    }
  }

  onDynamicFileChange(event: Event, rowIndex: number) {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;

    const file = input.files[0];

    const reader = new FileReader();
    reader.onload = (e: ProgressEvent<FileReader>) => {
      const rowsArray = this.industryRows;
      rowsArray.at(rowIndex).patchValue({
        industryImage: file,
        preview: e.target?.result,
        file: file
      });
    };
    reader.readAsDataURL(file);
  }


  onSubmit() {
    const missingFields: string[] = [];

    if (!this.mainMinralData.name || this.mainMinralData.name.trim() === '') {
      missingFields.push(this.translate.instant('titleAr'));
    }
    if (!this.mainMinralData.nameEn || this.mainMinralData.nameEn.trim() === '') {
      missingFields.push(this.translate.instant('titleEn'));
    }
    if (!this.file && (!this.mainMinralData.mineralsImage || this.mainMinralData.mineralsImage === '')) {
      missingFields.push(this.translate.instant('image'));
    }
    if (this.propertiesFormTable.invalid || this.mineralIndustryFormTable.invalid) {
      this.showValidationErrors();
      return;
    }

    if (this.mineralIndustryFormTable.invalid) {
      this.showValidationErrors();
      return;
    }

    if (missingFields.length > 0) {
      this.toasterService.error(
        this.translate.instant('fieldRequired') + ':<br>' + missingFields.join('<br>'),
        this.translate.instant('validationError'),
        { enableHtml: true }
      );
      return;
    }



    const MinralDescriptionArEle = this.el.nativeElement.querySelector('#MinralDescriptionAr');
    let MinralDescriptionArText;
    if (MinralDescriptionArEle) {
      MinralDescriptionArText = MinralDescriptionArEle.querySelector('.ql-editor')?.innerHTML ?? " ";
      if (MinralDescriptionArText.trim() === '' || MinralDescriptionArText === '<p><br></p>') {
        this.messageService.add({
          severity: 'error',
          summary: this.translate.instant('validationError'),
          detail: this.translate.instant('fieldRequired') + ' (' + this.translate.instant('Description') + ' - عربي)',
          life: 3000
        });
      }
    }
    const MinralDescriptionEnEle = this.el.nativeElement.querySelector('#MinralDescriptionEn');
    let MinralDescriptionEnText;
    if (MinralDescriptionEnEle) {
      MinralDescriptionEnText = MinralDescriptionEnEle.querySelector('.ql-editor')?.innerHTML ?? " ";
      if (MinralDescriptionEnText.trim() === '' || MinralDescriptionEnText === '<p><br></p>') {
        this.messageService.add({
          severity: 'error',
          summary: this.translate.instant('validationError'),
          detail: this.translate.instant('fieldRequired') + ' (' + this.translate.instant('Description') + ' - En)',
          life: 3000
        });
      }
    }


    if (!this.id) {


      var formData = new FormData();
      if (this.propertiesFormTable && this.mineralIndustryFormTable.valid && this.minralMainForm.valid) {
        formData.append("name", this.mainMinralData.name);
        formData.append("nameEn", this.mainMinralData.nameEn);
        formData.append("description", MinralDescriptionArText);
        formData.append("descriptionEn", MinralDescriptionEnText);
        formData.append("mineralsImage", this.file);


        this.mineralIndustryFormTable.value.industryRows.forEach((industry: any, index: number) => {
          formData.append(`Industries[${index}].Title`, industry.title); // appending the name
          formData.append(`Industries[${index}].titleEn`, industry.titleEn); // appending the name
          formData.append(`Industries[${index}].IndustryImage`, industry.industryImage); // appending the image file
        });


        this.propertiesFormTable.value.rows.forEach((property: any, index: number) => {
          formData.append(`Properties[${index}].Title`, property.title); // appending the name
          formData.append(`Properties[${index}].TitleEn`, property.titleEn); // appending the name
          formData.append(`Properties[${index}].Description`, property.description); // appending the image file
          formData.append(`Properties[${index}].DescriptionEn`, property.descriptionEn); // appending the image file
        });
        this.mineralsService.CreateMinerals(formData).subscribe((res) => {
          this.toasterService.success("تم إضافة الخامات بنجاح");
          this.minralMainForm.reset();

          this.mineralIndustryFormTable.reset();
          (this.mineralIndustryFormTable.get('industryRows') as FormArray).clear();
          this.propertiesFormTable.reset();
          (this.propertiesFormTable.get('rows') as FormArray).clear();

          this.deleteMineralImage();


          this.isFileUploaded = false;
          this.isEditMode = false;
        })
      }
    } else {

      var formData = new FormData();
      if (this.propertiesFormTable && this.mineralIndustryFormTable.valid && this.minralMainForm.valid) {
        formData.append("name", this.mainMinralData.name);
        formData.append("nameEn", this.mainMinralData.nameEn);
        formData.append("id", this.id.toString());
        formData.append("description", this.mainMinralData.description);
        formData.append("descriptionEn", this.mainMinralData.descriptionEn);
        if (this.mainMinralData.mineralsImage.length > 255) {
          formData.append("mineralsImage", this.file);
        } else {
          formData.append("MineralsImagePath", this.mainMinralData.mineralsImage);
        }



        this.mineralIndustryFormTable.value.industryRows.forEach((industry: any, index: number) => {
          formData.append(`Industries[${index}].Id`, industry.id || 0);
          formData.append(`Industries[${index}].Title`, industry.title); // appending the name
          formData.append(`Industries[${index}].TitleEn`, industry.titleEn); // appending the name
          if (industry.preview.length > 255) {
            formData.append(`Industries[${index}].IndustryImage`, industry.file); // appending the image file
          } else {
            formData.append(`Industries[${index}].IndustryImagePath`, industry.preview); // appending the image file
          }
        });


        this.propertiesFormTable.value.rows.forEach((property: any, index: number) => {
          formData.append(`Properties[${index}].Id`, property.id || 0);
          formData.append(`Properties[${index}].Title`, property.title); // appending the name
          formData.append(`Properties[${index}].TitleEn`, property.titleEn); // appending the name
          formData.append(`Properties[${index}].Description`, property.description); // appending the image file
          formData.append(`Properties[${index}].DescriptionEn`, property.descriptionEn); // appending the image file
        });
        this.mineralsService.updateMinerals(formData).subscribe((res) => {
          this.toasterService.success("تم التحديث بنجاح");
          // this.router.navigate(['/portal', 'minerals-header-management']);
        }, (error) => {
          this.toasterService.error();
        })
      }

    }

  }
  populatePropertRows(data: any[]): void {
    data.forEach(item => {
      this.rows.push(this.fb.group({
        title: [item?.title, Validators.required],
        titleEn: [item?.titleEn, Validators.required],
        SVGComponentTransferFunctionElement: [item?.title, Validators.required],
        id: [item?.id],
        description: [item?.description || '', Validators.required],
        descriptionEn: [item?.descriptionEn || '', Validators.required]
      }));
    });
  }


  populateIndustryRows(data: any[]): void {

    data.forEach(item => {
      this.industryRows.push(this.fb.group({
        title: [item.title, Validators.required],
        titleEn: [item.titleEn, Validators.required],
        industryImage: [null],
        id: [item?.id],
        preview: item.industryImage // Assign a preview value (placeholder or base64 string)
      }))
    });

  }
  isUpdateMode = false;
  deleteMineralImage() {
    this.mainMinralData.mineralsImage = '';
    this.isFileUploaded = false;
  }

  maxDescriptionCharacters = 1200;
  remainingDescCharacters = 0;
  remainingDescEnCharacters = 0;
  isTitleExceed = false;


  maxNameCharacters = 30;
  remainingNameCharacters = 0;
  maxNameEnCharacters = 30;
  remainingNameEnCharacters: number = 0;

  updateRemainingNameCharacters() {
    this.remainingNameCharacters = this.mainMinralData.name?.length || 0;
  }

  updateRemainingNameEnCharacters() {
    this.remainingNameEnCharacters = this.mainMinralData.nameEn?.length || 0;
  }

  updateRemainingDescCharacters() {

    this.remainingDescCharacters = this.mainMinralData.description.length;
    if (this.remainingDescCharacters > this.maxDescriptionCharacters) {
      this.isTitleExceed = true;
      return;
    }

  }



  direction: "ltr" | "rtl";
  editorInstance: any;
  editorCreated(editor: any): void {
    if (this.direction == 'rtl') {
      editor.format('align', 'right')
      editor.format('direction', 'rtl')

    } else {
      editor.format('align', 'left')
      editor.format('direction', 'ltr')
    }
    this.editorInstance = editor;
  }

  preventExceedingLimit(event: any): void {
    const text = event.text;
    this.remainingDescCharacters = text.length;

    if (this.remainingDescCharacters > this.maxDescriptionCharacters) {
      // Trim the content if it exceeds the limit
      const excess = this.remainingDescCharacters - this.maxDescriptionCharacters;
      this.editorInstance.deleteText(this.maxDescriptionCharacters, excess); // Remove extra characters
    }
  }
  preventEnExceedingLimit(event: any) {
    const content = event.html;
    const plainText = content.replace(/<[^>]*>/g, '');
    this.remainingDescEnCharacters = plainText.length;

    if (plainText.length > this.maxDescriptionCharacters) {
      const truncatedContent = plainText.substring(0, this.maxDescriptionCharacters);
      this.mainMinralData.descriptionEn = truncatedContent;
      this.remainingDescEnCharacters = this.maxDescriptionCharacters;
    }
  }


  editorContent = ''
  onContentChanged(event: any) {
    this.editorContent = event.html; // Update content manually
  }
  removeIndustryImage(index: number): void {
    const control = this.industryRows.at(index).get('preview');
    if (control) {
      control.setValue(null);  // or use '' if you prefer
    }
  }

  private showValidationErrors() {
    const industryErrors = this.validateIndustriesTable();
    const propertyErrors = this.validatePropertiesTable();

    const allErrors = [];
    if (propertyErrors.length > 0) {
      allErrors.push(`${this.translate.instant('Properties Table')}\n${propertyErrors.join('\n')}`);
    }
    if (industryErrors.length > 0) {
      allErrors.push(`${this.translate.instant('Industries Table')}\n${industryErrors.join('\n')}`);
    }

    if (allErrors.length > 0) {
      this.toasterService.error(
        allErrors.join('\n\n'),
        this.translate.instant('validationError'),
        { enableHtml: true }
      );
    }
  }

  private validatePropertiesTable(): string[] {
    const rows = this.propertiesFormTable.get('rows') as FormArray;
    const missingFields: string[] = [];

    rows.controls.forEach((row, index) => {
      const formGroup = row as FormGroup;
      const controls = formGroup.controls;
      const rowNumber = index + 1;
      const rowErrors = [];

      if (!controls['title']?.value) {
        rowErrors.push(`${this.translate.instant('titleAr')}`);
      }
      if (!controls['titleEn']?.value) {
        rowErrors.push(`${this.translate.instant('titleEn')}`);
      }
      if (!controls['description']?.value) {
        rowErrors.push(`${this.translate.instant('DescriptionAr')}`);
      }
      if (!controls['descriptionEn']?.value) {
        rowErrors.push(`${this.translate.instant('DescriptionEn')}`);
      }

      if (rowErrors.length > 0) {
        missingFields.push(`${this.translate.instant('row')} ${rowNumber}: ${rowErrors.join(', ')}`);
      }
    });

    return missingFields;
  }

  private validateIndustriesTable(): string[] {
    const rows = this.mineralIndustryFormTable.get('industryRows') as FormArray;
    const missingFields: string[] = [];

    rows.controls.forEach((row, index) => {
      const formGroup = row as FormGroup;
      const controls = formGroup.controls;
      const rowNumber = index + 1;
      const rowErrors = [];

      if (!controls['title']?.value) {
        rowErrors.push(`${this.translate.instant('titleAr')}`);
      }
      if (!controls['titleEn']?.value) {
        rowErrors.push(`${this.translate.instant('titleEn')}`);
      }
      if (!controls['preview']?.value) {
        rowErrors.push(`${this.translate.instant('image')}`);
      }

      if (rowErrors.length > 0) {
        missingFields.push(`${this.translate.instant('row')} ${rowNumber}: ${rowErrors.join(', ')}`);
      }
    });

    return missingFields;
  }

  async validateImage(file: File): Promise<boolean> {
    // Check file type
    const validTypes = ['image/jpeg', 'image/png', 'image/webp'];
    if (!validTypes.includes(file.type)) {
      this.messageService.add({
        severity: 'error',
        summary: this.translate.instant('validationError'),
        detail: this.translate.instant('fileFormatDescription')
      });
      return false;
    }

    // Check file size (500KB)
    const maxSize = 5 * 1024 * 1024;
    if (file.size > maxSize) {
      this.messageService.add({
        severity: 'error',
        summary: this.translate.instant('validationError'),
        detail: this.translate.instant('fileSizeDescription')
      });
      return false;
    }

    // Check image dimensions
    return new Promise<boolean>((resolve) => {
      const img = new Image();
      img.onload = () => {
        const minWidth = 800;
        const minHeight = 600;
        const aspectRatio = img.width / img.height;

        if (img.width < minWidth || img.height < minHeight) {
          this.messageService.add({
            severity: 'error',
            summary: this.translate.instant('validationError'),
            detail: this.translate.instant('dimensionsDescription')
          });
          resolve(false);
        } else if (Math.abs(aspectRatio - 4 / 3) > 0.1) {
          this.messageService.add({
            severity: 'error',
            summary: this.translate.instant('validationError'),
            detail: this.translate.instant('imageQualityDescription')
          });
          resolve(false);
        } else {
          resolve(true);
        }
      };
      img.src = URL.createObjectURL(file);
    });
  }

}

