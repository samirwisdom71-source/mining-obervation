import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { FormControl, FormsModule, NgForm, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ImageUploaderComponent } from '../../../shared/image-uploader/image-uploader.component';
import { CompanyService } from '../../../services/company.service';
import { ToastrService } from 'ngx-toastr';
import { EditorModule } from 'primeng/editor';
import { QuillModule } from 'ngx-quill'
import { CommonModule } from '@angular/common';
import { EMPTY, switchMap } from 'rxjs';
import { environment } from '../../../../environments/environment.development';
import { ImageCropperComponent, ImageCroppedEvent, LoadedImage } from 'ngx-image-cropper';
import { DomSanitizer } from '@angular/platform-browser';
import { DialogModule } from 'primeng/dialog';
import { ButtonModule } from 'primeng/button';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-investment-opportunities',
  standalone: true,
  imports: [
    TranslateModule,
    FormsModule,
    DialogModule,
    ButtonModule,
    ImageCropperComponent,
    ReactiveFormsModule,
    CommonModule,
    QuillModule,
    RouterModule,
    EditorModule,
    ImageUploaderComponent],
  templateUrl: './investment-opportunities.component.html',
  styleUrl: './investment-opportunities.component.scss'
})
export class InvestmentOpportunitiesComponent implements OnInit {
  isSubmitted = false;
  @ViewChild('investmentOpportunities') investmentOpportunities: NgForm;
  title = ''
  titleEn = ''
  ExtraDetails = ''
  ExtraDetailsEn = ''
  apiUrl = environment.base_url;
  totalImports = ''
  totalExports = ''
  body = ''
  bodyEn = ''
  file!: File;
  image = ""
  visible = false;
  isFileUploaded = false;

  investmentOpportunitiyId = 0;
  control = new FormControl();


  constructor(private companyService: CompanyService, private el: ElementRef, private sanitizer: DomSanitizer, private route: ActivatedRoute, private toastrService: ToastrService, private router: Router) {

  }
  ngOnInit(): void {
    this.route.params.pipe(switchMap((data: any) => {
      this.investmentOpportunitiyId = data['id'];
      if (data['id']) {
        return this.companyService.getByIdInvestmentOpportunities(data['id'])

      } else {
        return EMPTY;
      }
    })).subscribe((res: any) => {
      this.body = res.body;
      this.bodyEn = res.bodyEn;
      this.title = res.title;
      this.titleEn = res.titleEn;
      this.image = res.image;
      this.croppedImage = res.imageCoverPath;
      this.ExtraDetails = res.extraDetails;
      this.ExtraDetailsEn = res.extraDetailsEn;
      // this.totalImports = res.totalImports;
      // this.totalExports = res.totalExports;
      this.remainingCharacters = res.title.length;
    })
  }
  onSubmit() {
    this.isSubmitted = true;

    const body_ar = this.el.nativeElement.querySelector('#body_ar');
    const body_arText = body_ar?.querySelector('.ql-editor')?.innerHTML?.trim() ?? "";

    const body_en = this.el.nativeElement.querySelector('#body_en');
    const body_enText = body_en?.querySelector('.ql-editor')?.innerHTML?.trim() ?? "";

    // 🔍 التحقق من الحقول المطلوبة
    if (!this.title || !this.title.trim()) {
      this.toastrService.error("يرجى إدخال عنوان الفرصة باللغة العربية");
      return;
    }

    if (!this.titleEn || !this.titleEn.trim()) {
      this.toastrService.error("يرجى إدخال عنوان الفرصة باللغة الإنجليزية");
      return;
    }

    if (!body_arText || body_arText === '<p><br></p>') {
      this.toastrService.error("يرجى إدخال وصف الفرصة باللغة العربية");
      return;
    }

    if (!body_enText || body_enText === '<p><br></p>') {
      this.toastrService.error("يرجى إدخال وصف الفرصة باللغة الإنجليزية");
      return;
    }

    if (!this.ExtraDetails || !this.ExtraDetails.trim()) {
      this.toastrService.error("يرجى إدخال التفاصيل الإضافية باللغة العربية");
      return;
    }

    if (!this.ExtraDetailsEn || !this.ExtraDetailsEn.trim()) {
      this.toastrService.error("يرجى إدخال التفاصيل الإضافية باللغة الإنجليزية");
      return;
    }

    if (!this.croppedImage) {
      this.toastrService.error("يرجى اختيار صورة الغلاف");
      return;
    }

    const formData = new FormData();

    if (!this.investmentOpportunitiyId) {
      // 🆕 حالة الإضافة

      const base64Image = (this.croppedImage as string).split(',')[1];
      const blob = this.base64ToBlob(base64Image, 'image/png');
      formData.append('CoverImage', blob, 'cropped-image.png');

      formData.append('Image', this.file);
      formData.append('title', this.title);
      formData.append('titleEn', this.titleEn);
      formData.append('body', body_arText);
      formData.append('ExtraDetails', this.ExtraDetails);
      formData.append('ExtraDetailsEn', this.ExtraDetailsEn);
      formData.append('bodyEn', body_enText);

      this.companyService.CreateInvestmentOpportunities(formData).subscribe(() => {
        this.toastrService.success("تم إضافة الفرصة الإستثمارية بنجاح");
        this.investmentOpportunities.reset();
        this.resetImages();
        this.isSubmitted = false;
        // this.router.navigate(['/portal', 'investment-opportunities-list']);
      }, (error) => {
        console.error("Backend Error:", error);
        const message = error?.error?.message || "حدث خطأ من الخادم أثناء إضافة الفرصة الإستثمارية. يرجى المحاولة لاحقًا.";
        this.toastrService.error(message);
      });

    } else {
      // ✏️ حالة التحديث

      if (this.image.length > 255) {
        formData.append('image', this.file);
      } else {
        formData.append('ImagePath', this.image);
      }

      if (this.croppedImage.length > 255) {
        const base64Image = (this.croppedImage as string).split(',')[1];
        const blob = this.base64ToBlob(base64Image, 'image/png');
        formData.append('CoverImage', blob, 'cropped-image.png');
      } else {
        formData.append('CoverImagePath', this.croppedImage);
      }

      formData.append('title', this.title);
      formData.append('titleEn', this.titleEn);
      formData.append('body', body_arText);
      formData.append('bodyEn', body_enText);
      formData.append('ExtraDetails', this.ExtraDetails);
      formData.append('ExtraDetailsEn', this.ExtraDetailsEn);

      this.companyService.updateInvestmentOpportunities(formData, this.investmentOpportunitiyId).subscribe(() => {
        this.isSubmitted = false;
        this.toastrService.success("تم تحديث الفرصة الإستثمارية بنجاح");
      }, (error) => {
        console.error("Backend Error:", error);
        const message = error?.error?.message || "حدث خطأ من الخادم أثناء تحديث الفرصة الإستثمارية. يرجى المحاولة لاحقًا.";
        this.toastrService.error(message);
      });
    }
  }

  resetImages() {
    this.croppedImage = null;
    this.file = null;
    this.image = ''; // إذا كنت تستخدم هذا للحالة القديمة (التحديث)
  }

  triggerFileInput() {
    this.fileInput.nativeElement.click();
  }
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;
  deleteInvestmentOpportunitiesImage() {
    this.image = '';
  }
  fileName = ''
  onFileChange(event: Event) {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.isFileUploaded = true;
      this.file = input.files[0];
      this.fileName = input.files[0].name;
      const reader = new FileReader();
      reader.onload = () => {
        this.image = reader.result as any;
        // Set the image URL
        this.isFileUploaded = true;
      };
      reader.readAsDataURL(input.files[0]);
    } else {
      this.isFileUploaded = false;
    }
  };






  // =============================

  imageChangedEvent: Event | null = null;
  croppedImage: any = '';
  CoverChangeEvent(event: Event): void {
    this.imageChangedEvent = event;
  }
  imageCropped(event: ImageCroppedEvent): void {
    this.croppedImage = event.base64; // Base64 string of the cropped image
  }
  imageLoaded(image: LoadedImage) {
    // show cropper
  }
  cropperReady() {
    // cropper ready
  }
  loadImageFailed() {
    // show message
  }
  position = 'top';
  showDialog(position: string) {
    this.position = position;
    this.visible = true;
  }

  savedCroppedImage() {
    this.visible = false;
  }
  deleteInvestmentOpportunitiesCoverImage() {
    this.croppedImage = null;
  }

  private base64ToBlob(base64: string, contentType: string = ''): Blob {
    const byteCharacters = atob(base64);
    const byteArrays = [];

    for (let offset = 0; offset < byteCharacters.length; offset += 512) {
      const slice = byteCharacters.slice(offset, offset + 512);
      const byteNumbers = new Array(slice.length);

      for (let i = 0; i < slice.length; i++) {
        byteNumbers[i] = slice.charCodeAt(i);
      }

      byteArrays.push(new Uint8Array(byteNumbers));
    }

    return new Blob(byteArrays, { type: contentType });
  }

  characterCount: number = 0; // Track character count
  characterEnCount: number = 0; // Track character count
  maxLength: number = 5000; // Set the max lengt
  editorInstance: any;
  editorInstanceEn: any;
  editorCreated(editor: any): void {
    this.editorInstance = editor;
  }
  editorEnCreated(editor: any): void {
    this.editorInstanceEn = editor;
  }
  // Prevent exceeding the max length
  preventExceedingLimit(event: any): void {
    const text = event.text;
    this.characterCount = text.length;

    if (this.characterCount > this.maxLength) {
      // Trim the content if it exceeds the limit
      const excess = this.characterCount - this.maxLength;
      this.editorInstance.deleteText(this.maxLength, excess); // Remove extra characters
    }
  }
  preventExceedingENLimit(event: any): void {
    const text = event.text;
    this.characterEnCount = text.length;

    if (this.characterEnCount > this.maxLength) {
      const excess = this.characterEnCount - this.maxLength;
      this.editorInstanceEn.deleteText(this.maxLength, excess); // Remove extra characters
    }
  }
  // =====================================
  maxTitleCharacters = 250;
  remainingCharacters = 0;
  remainingEnCharacters = 0;

  maxExtraDetailsCharacters = 200;
  remainingExtraDetailsCharacters = 0;
  remainingEnExtraDetailsCharacters = 0;




  isTitleExceed = false;
  updateRemainingCharacters() {

    this.remainingCharacters = this.title.length;
    if (this.remainingCharacters > this.maxTitleCharacters) {
      this.isTitleExceed = true;
      return;
    }
  }
  updateRemainingENCharacters() {
    this.remainingEnCharacters = this.titleEn.length;
    if (this.remainingEnCharacters > this.maxTitleCharacters) {
      return;
    }
  }
  isExtraDetailsExceed = false;
  updateRemainingExtraDetailsCharacters() {

    this.remainingExtraDetailsCharacters = this.ExtraDetails.length;
    if (this.remainingExtraDetailsCharacters > this.maxExtraDetailsCharacters) {
      this.isExtraDetailsExceed = true;
      return;
    }
  }
  updateRemainingEnExtraDetailsCharacters() {
    this.remainingEnExtraDetailsCharacters = this.ExtraDetailsEn.length;
    if (this.remainingEnExtraDetailsCharacters > this.maxExtraDetailsCharacters) {
      return;
    }
  }
}
