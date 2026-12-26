import { Component, ElementRef, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormsModule, NgForm, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { StudyService } from '../../../../services/study.service';
import { environment } from '../../../../../environments/environment.development';
import { ImageUploaderComponent } from '../../../../shared/image-uploader/image-uploader.component';
import { EditorModule } from 'primeng/editor';
import { DatePicker } from 'primeng/datepicker';
import { ToastrService } from 'ngx-toastr';
import { CommonModule } from '@angular/common';
import { QuillModule } from 'ngx-quill';
import { TranslateModule } from '@ngx-translate/core';
import { DirectionService } from '../../../../services/direction.service';
import { DialogModule } from 'primeng/dialog';
import { Button, ButtonDirective } from 'primeng/button';
import { StudiesCategoryModalComponent } from '../studies-category-modal/studies-category-modal.component';
import { skip, take, takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';
import { clearStorage } from 'mapbox-gl';
import { ImageCroppedEvent, ImageCropperComponent, LoadedImage } from 'ngx-image-cropper';

@Component({
  selector: 'app-studies-details',
  standalone: true,
  imports: [FormsModule, DialogModule, Button, ButtonDirective, ImageCropperComponent, DatePicker, QuillModule, TranslateModule, ReactiveFormsModule, EditorModule, RouterModule, ImageUploaderComponent, CommonModule, StudiesCategoryModalComponent],
  templateUrl: './studies-details.component.html',
  styleUrl: './studies-details.component.scss',

})
export class StudiesDetailsComponent implements OnInit, OnDestroy {
  apiUrl = environment.base_url;
  @ViewChild('studyForm') studyForm: NgForm;
  categories = [] as any[]
  direction: "ltr" | "rtl";

  study = {
    id: 0,
    title: "",
    studyName: "",
    studyNameEn: "",
    body: "",
    bodyEn: "",
    categoryId: "",
    imagePath: '',
    publishDate: new Date(),
    isActive: false,
  }
  isSubmitted = false;
  file!: File;
  isFileUploaded = false;
  isCategoryModalOpen = false;
  selectedCategoryId = 0;
  hasUnsavedChanges = false;
  existingAttachments: {
    id: number;
    fileName: string;
    filePath: string;
    description: string;
  }[] = [];

  deletedAttachmentIds: number[] = [];
  constructor(
    private studiesService: StudyService,
    private toasterService: ToastrService,
    private route: ActivatedRoute,
    private el: ElementRef,
    private directionService: DirectionService,
  ) { }
  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
  destroy$ = new Subject<void>();
  ngAfterViewInit() {
    if (this.studyForm) {
      this.studyForm.valueChanges?.pipe(takeUntil(this.destroy$)).subscribe(() => {

        if (this.studyForm.dirty) {
          console.log("Form is dirty");
          this.hasUnsavedChanges = true;
        }
      });
    } else {
      console.error("Study form is not initialized");
    }
  }

  ngOnInit(): void {
    this.studiesService.getStudyCategories().subscribe((res) => {
      this.categories = res;
    })
    this.directionService.direction$.subscribe((direction) => {
      this.direction = direction;
    })
    this.studiesService.getStudyDetails(this.route.snapshot.params['id']).subscribe((res) => {
      this.study = {
        ...this.study,
        ...res,

        publishDate: new Date(res.publishDate)
      };
      this.croppedImage = res.coverImagePath;
      this.existingAttachments = res.attachments || [];


      this.characterCount = this.study.body.length;
      this.updateRemainingCharacters();
    })
  }

  onFileChange(file: File) {
    this.isFileUploaded = true;
    this.file = file;
  };
  submitStudy() {

    const bodyar = this.el.nativeElement.querySelector('#body_ar');
    let bodyArText;
    if (bodyar) {
      bodyArText = bodyar.querySelector('.ql-editor')?.innerHTML ?? " ";
    }

    const bodyen = this.el.nativeElement.querySelector('#body_en');
    let bodyEnText;
    if (bodyen) {
      bodyEnText = bodyen.querySelector('.ql-editor')?.innerHTML ?? " ";
    }



    this.isSubmitted = true;
    if (!this.study.id) {
      // Inside submitStudy()


      if (this.studyForm.valid) {
        const formData = new FormData();
        if (!this.file) {
          this.toasterService.error("يجب عليك إضافة صورة للدراسة");
          return;
        }

        // ✅ Append PDF files correctly using indexed keys
        for (let i = 0; i < this.attachments.length; i++) {
          const file = this.attachments[i];
          const description = this.attachmentDescriptions[i];
          if (!description || !description.trim()) {
            this.toasterService.error(`يرجى إدخال وصف للمرفق رقم ${i + 1}`);
            return;
          }

          if (file) {
            formData.append(`Attachments[${i}].File`, file, file.name);
            formData.append(`Attachments[${i}].Description`, description);

          }
        }

        const base64Image = (this.croppedImage as string).split(',')[1];
        const blob = this.base64ToBlob(base64Image, 'image/png');
        formData.append('CoverImage', blob, 'cropped-image.png');
        formData.append('file', this.file);
        formData.append('studyName', this.study.studyName);
        formData.append('studyNameEn', this.study.studyNameEn);
        formData.append('body', bodyArText);
        formData.append('bodyEn', bodyEnText);
        formData.append('categoryId', this.study.categoryId);
        formData.append('publishDate', this.study.publishDate.toISOString());
        formData.append('Image', this.file);
        this.studiesService.createStudy(formData).subscribe((res) => {
          this.toasterService.success("تم إضافة الدراسة بنجاح");
          this.studyForm.reset();
          this.isFileUploaded = false;
          this.isSubmitted = false;
          this.hasUnsavedChanges = false;
        })
      }
    } else {
      if (this.studyForm.valid) {
        const formData = new FormData();
        if (!this.study.imagePath && !this.file) {
          this.toasterService.error("يجب عليك إضافة صورة للدراسة");
          return;
        }
        formData.append('file', this.file);
        formData.append('id', this.study.id.toString());
        formData.append('studyName', this.study.studyName);
        formData.append('studyNameEn', this.study.studyNameEn);
        formData.append('body', bodyArText);
        formData.append('bodyEn', bodyEnText);
        formData.append('categoryId', this.study.categoryId);
        formData.append('publishDate', this.study.publishDate.toISOString());
        formData.append('Image', this.file);
        formData.append('imagePath', this.study.imagePath);
        // Append updated existing attachments


        if (this.croppedImage.length > 255) {
          const base64Image = (this.croppedImage as string).split(',')[1];
          const blob = this.base64ToBlob(base64Image, 'image/png');
          formData.append('CoverImage', blob, 'cropped-image.png');
        } else {
          formData.append('CoverImagePath', this.croppedImage);
        }


        for (let i = 0; i < this.existingAttachments.length; i++) {
          const item = this.existingAttachments[i];
          formData.append(`ExistingAttachments[${i}].Id`, item.id.toString());
          formData.append(`ExistingAttachments[${i}].Description`, item.description);
        }
        formData.append('DeletedAttachmentIds', this.deletedAttachmentIds.join(','));

        for (let i = 0; i < this.attachments.length; i++) {
          const file = this.attachments[i];
          const description = this.attachmentDescriptions[i];
          if (!description || !description.trim()) {
            this.toasterService.error(`يرجى إدخال وصف للمرفق رقم ${i + 1}`);
            return;
          }
          if (file) {
            formData.append(`Attachments[${i}].File`, file, file.name);
            formData.append(`Attachments[${i}].Description`, description);
          }
        }

        this.studiesService.updateStudy(formData).subscribe((res) => {
          this.toasterService.success("تم تحديث الدراسة بنجاح");
          this.isFileUploaded = false;
          this.isSubmitted = false;
          this.hasUnsavedChanges = false;
        }, ({ error }) => {
          this.toasterService.error(error.errorMessage);
        })
      }
    }
  }
  deleteInamge() {
    this.study = {
      ...this.study,
      imagePath: ''
    }
  }

  maxTitleCharacters = 250;

  remainingCharacters = 0;
  remainingEnCharacters = 0;
  isTitleExceed = false;
  updateRemainingCharacters() {

    this.remainingCharacters = this.study.studyName.length;
    if (this.remainingCharacters > this.maxTitleCharacters) {
      this.isTitleExceed = true;
      return;
    }

  }
  updateRemainingEnCharacters() {

    this.remainingEnCharacters = this.study.studyNameEn.length;
    if (this.remainingCharacters > this.maxTitleCharacters) {
      this.isTitleExceed = true;
      return;
    }

  }

  characterCount: number = 0; // Track character count
  characterEnCount: number = 0; // Track character count
  maxLength: number = 5000; // Set the max lengt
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
  preventEnExceedingLimit(event: any): void {
    const text = event.text;
    this.characterEnCount = text.length;

    if (this.characterEnCount > this.maxLength) {
      // Trim the content if it exceeds the limit
      const excess = this.characterEnCount - this.maxLength;
      this.editorInstance.deleteText(this.maxLength, excess); // Remove extra characters
    }
  }
  editorContent = ''
  onContentChanged(event: any) {
    this.editorContent = event.html; // Update content manually
  }
  modalVisible = false;
  showModal() {
    this.modalVisible = true;
  }
  hideModal() {
    this.modalVisible = false;
  }

  openCategoryModal(categoryId?: number) {
    this.selectedCategoryId = categoryId || 0;
    this.isCategoryModalOpen = true;
  }

  onCategorySaved() {
    // Refresh categories list after a category is saved
    this.studiesService.getStudyCategories().subscribe((res) => {
      this.categories = res;
    });
  }




  // =================================

  attachments: File[] = [];
  attachmentDescriptions: string[] = [];
  fileSizeExceeded = false;
  maxFileSizeMB = 10;

  onAttachmentSelected(event: any) {
    const files: FileList = event.target.files;

    for (let i = 0; i < files.length; i++) {
      const file = files[i];

      if (file.size > this.maxFileSizeMB * 1024 * 1024) {
        this.fileSizeExceeded = true;
        continue;
      }

      this.attachments.push(file);
      this.attachmentDescriptions.push('');
    }

    // Reset file input value
    event.target.value = '';
  }
  removeAttachment(index: number) {
    this.attachments.splice(index, 1);
    this.attachmentDescriptions.splice(index, 1);
  }

  // ===================================================
  removeExistingAttachment(index: number): void {
    const attachment = this.existingAttachments[index];
    if (attachment.id) {
      this.deletedAttachmentIds.push(attachment.id);
    }
    this.existingAttachments.splice(index, 1);
  }






  // ===========================================
  imageChangedEvent: Event | null = null;
  croppedImage: any = '';
  CoverChangeEvent(event: Event) {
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
  visible = false;
  showDialog(position: string) {
    this.position = position;
    this.visible = true;
  }

  savedCroppedImage() {
    this.visible = false;
  }
  deleteStudyCoverImage() {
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

}
