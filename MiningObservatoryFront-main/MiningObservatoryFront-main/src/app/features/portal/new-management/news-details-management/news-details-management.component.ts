import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { EditorModule } from 'primeng/editor';
import { NewsService } from '../../../../services/news.service';
import { CommonModule } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { switchMap } from 'rxjs';
import { environment } from '../../../../../environments/environment.development';
import { QuillModule } from 'ngx-quill';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { ImageCroppedEvent, ImageCropperComponent, LoadedImage } from 'ngx-image-cropper';
import { TranslateModule } from '@ngx-translate/core';
@Component({
  selector: 'app-news-details-management',
  standalone: true,
  imports: [EditorModule, QuillModule, TranslateModule, ImageCropperComponent, ButtonModule, DialogModule, FormsModule, CommonModule, RouterModule],
  templateUrl: './news-details-management.component.html',
  styleUrl: './news-details-management.component.scss'
})
export class NewsDetailsManagementComponent implements OnInit {
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;
  @ViewChild('newsForm') newsForm!: NgForm;

  apiUrl = environment.base_url;
  isFileUploaded = false;
  fileName = "";
  id = 0;
  content = ""
  contentEn = ""
  title = ""
  titleEn = ""
  author = ""
  summary = ""
  summaryEn = ""
  file!: File;
  image: any;
  constructor(
    private newsService: NewsService,
    private toasterService: ToastrService,
    private route: ActivatedRoute,
    private toastrService: ToastrService

  ) {
  }
  ngOnInit(): void {
    this.route.params.pipe(
      switchMap(({ id }) => this.newsService.getById(id))
    ).subscribe(data => {
      this.title = data.title;
      this.titleEn = data.titleEn;
      this.remainingCharacters = this.title.length;
      this.author = data.author;
      this.summary = data.summary;
      this.summaryEn = data.summaryEn;
      this.content = data.content;
      this.contentEn = data.contentEn;
      this.image = data.imageUrl;
      this.croppedImage = data.coverImagePath
      this.id = data.id;
    })
  }
  researchAndStudiesDesc = ""
  triggerFileInput() {
    this.fileInput.nativeElement.click();
  }
  onFileChange(event: Event) {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.isFileUploaded = true;
      this.fileName = input.files[0].name
      this.file = input.files[0];
      const reader = new FileReader();
      reader.onload = () => {
        this.image = reader.result; // Set the image URL
        this.isFileUploaded = true;
      };
      reader.readAsDataURL(input.files[0]);
    } else {
      this.isFileUploaded = false;
    }
  };
  isSubmitted = false;
  addNews() {
    this.isSubmitted = true;
    if (!this.file) {
      this.toastrService.error("لم يتم اختيار صورة الخبر");
      return;
    }
    if (!this.croppedImage) {
      this.toastrService.error("لم يتم اختيار صورة للغلاف");
      return;
    }

    const base64Image = (this.croppedImage as string).split(',')[1]; // Remove the data URL prefix
    const blob = this.base64ToBlob(base64Image, 'image/png'); // Convert to Blob


    var newFormData = new FormData();
    newFormData.append('CoverImage', blob, 'cropped-image.png');
    newFormData.append('file', this.file);
    newFormData.append('content', this.content);
    newFormData.append('contentEn', this.contentEn);
    newFormData.append('title', this.title);
    newFormData.append('titleEn', this.titleEn);
    newFormData.append('author', this.author);
    newFormData.append('summaryEn', this.summaryEn);
    this.newsService.addNews(newFormData).subscribe((res) => {
      this.newsForm.reset();
      this.fileInput.nativeElement.value = ''
      this.image = '';
      this.isFileUploaded = false;
      this.file = null;
      this.croppedImage = null;
      this.toasterService.success("تم إضافة الخبر بنجاح");
    }, (err) => {
      this.toasterService.error("خطأ في المحتوى المدخل الرجاء إعادة المحاولة");
    })

  }
  updateNews() {
    var newFormData = new FormData();
    newFormData.append('title', this.title);
    newFormData.append('titleEn', this.titleEn);
    newFormData.append('id', this.id.toString());
    newFormData.append('author', this.author);
    newFormData.append('summary', this.summary);
    newFormData.append('summaryEn', this.summaryEn);
    newFormData.append('content', this.content);
    newFormData.append('contentEn', this.contentEn);
    newFormData.append('PublishedDate', new Date().toISOString());

    if (!this.croppedImage) {
      this.toastrService.error("لم يتم اختيار صورة للغلاف");
      return;
    }
    if (this.croppedImage.length > 255) {
      const base64Image = (this.croppedImage as string).split(',')[1]; // Remove the data URL prefix
      const blob = this.base64ToBlob(base64Image, 'image/png'); // Convert to Blob
      newFormData.append('CoverImage', blob, 'cropped-image.png');
    } else {
      newFormData.append('CoverImagePath', this.croppedImage);
    }
    if (this.image.length > 255) {
      newFormData.append('Image', this.file);
    } else {
      newFormData.append('ImageUrl', this.image);
    }
















    this.newsService.updateNews(newFormData).subscribe((res) => {
      this.toasterService.success("تم تعديل الخبر بنجاح");
    })
  }
  handleNews() {
    if (this.id) {
      this.updateNews();
    } else {
      this.addNews();
    }
  }

  deleteNewImage() {
    this.image = '';
  }





  // =============================

  imageChangedEvent: Event | null = null;
  visible = false;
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
  // ======================

  maxTitleCharacters = 250;
  remainingCharacters = 0;
  remainingEnCharacters = 0;
  isTitleExceed = false;
  isTitleEnExceed = false;
  updateRemainingCharacters() {
    this.remainingCharacters = this.title.length;
    if (this.remainingCharacters > this.maxTitleCharacters) {
      this.isTitleExceed = true;
      return;
    }
  }
  updateRemainingEnCharacters() {
    this.remainingEnCharacters = this.titleEn.length;
    if (this.remainingEnCharacters > this.maxTitleCharacters) {
      this.isTitleEnExceed = true;
      return;
    }
  }

  characterCount: number = 0; // Track character count
  characterEnCount: number = 0; // Track character count
  maxLength: number = 5000; // Set the max lengt
  editorInstance: any;
  editorEnInstance: any;
  editorCreated(editor: any): void {
    this.editorInstance = editor;
  }
  editorEnCreated(editor: any): void {
    this.editorEnInstance = editor;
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
  preventExceedingEnLimit(event: any): void {
    const text = event.text;
    this.characterEnCount = text.length;

    if (this.characterEnCount > this.maxLength) {
      // Trim the content if it exceeds the limit
      const excess = this.characterEnCount - this.maxLength;
      this.editorInstance.deleteText(this.maxLength, excess); // Remove extra characters
    }
  }
  // ==============================


}
