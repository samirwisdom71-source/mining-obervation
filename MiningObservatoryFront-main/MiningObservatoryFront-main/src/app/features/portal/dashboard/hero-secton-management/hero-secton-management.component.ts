import { Component, ElementRef, ViewChild } from '@angular/core';
import { PageHeaderComponent } from '../../../../shared/page-header/page-header.component';
import { RouterModule } from '@angular/router';
import { finalize, Subscription } from 'rxjs';
import { HttpClient, HttpEvent, HttpEventType, HttpHeaders } from '@angular/common/http';
import { environment } from '../../../../../environments/environment.development';
import { CommonModule } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { TranslateModule } from '@ngx-translate/core';
import { DirectionService } from '../../../../services/direction.service';
import { DialogModule } from 'primeng/dialog';

@Component({
  selector: 'app-hero-secton-management',
  standalone: true,
  imports: [
    PageHeaderComponent,
    RouterModule,
    TranslateModule,
    CommonModule,
    DialogModule
  ],
  templateUrl: './hero-secton-management.component.html',
  styleUrl: './hero-secton-management.component.scss'
})
export class HeroSectonManagementComponent {
  isFileUploaded = false;
  apiUrl = environment.base_url;
  uploadedImageUrl: string | ArrayBuffer | null = null;
  fileName = "";
  file!: File;

  uploadSub: Subscription;
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;
  triggerFileInput() {
    this.fileInput.nativeElement.click();
  }

  constructor(private http: HttpClient, private direService: DirectionService, private toaster: ToastrService) {


  }

  uploadProgress: null | number = null;
  dir: 'rtl' | 'ltr';
  isUploading = false;
  videoUrl: string;
  displayDialog = false;

  ngOnInit(): void {
    this.direService.direction$.subscribe((x) => {
      this.dir = x;
    });
    this.refreshVideoUrl();
  }

  refreshVideoUrl() {
    this.videoUrl = `${this.apiUrl}Static/DownloadHeroSectionVid?t=${new Date().getTime()}`;
  }

  fileError = ''
  onFileChange(event: Event) {
    const input = event.target as HTMLInputElement;
    if (!input.files?.length) return;

    this.fileName = input.files[0].name;
    this.file = input.files[0];
    const videoTypes = ['video/mp4', 'video/webm', 'video/avi', 'video/mkv'];

    // Reset previous states
    this.fileError = '';
    this.isFileUploaded = false;

    if (!videoTypes.includes(this.file.type)) {
      this.fileError = this.dir == 'rtl' ? 'يرجي تحميل فيديو صالح' : 'Please upload a valid video file.';
      return;
    }

    if (this.file.size > 20971520) {
      this.fileError = this.dir == 'rtl' ? 'حجم الفديو يتخطي 20 ميجابايت' : 'File size must not exceed 20 MB.';
      return;
    }

    if (this.file) {
      this.isUploading = true;
      const formData = new FormData();
      formData.append("videoFile", this.file);

      const upload$ = this.http.post(this.apiUrl + "Static/UploadHeroSectionVid", formData, {
        headers: new HttpHeaders(),
        observe: 'events',
        reportProgress: true
      });

      this.uploadSub = upload$.pipe(
        finalize(() => {
          this.isUploading = false;
        })
      ).subscribe({
        next: (event: HttpEvent<any>) => {
          if (event.type === HttpEventType.UploadProgress) {
            if (event.total) {
              this.uploadProgress = Math.round((100 * event.loaded) / event.total);
            }
          } else if (event.type === HttpEventType.Response) {
            this.toaster.success(this.dir === 'rtl' ? 'تم تحميل الفيديو بنجاح' : 'Video uploaded successfully');
            this.reset();
            this.isFileUploaded = true;
            this.refreshVideoUrl();
            if (this.fileInput) {
              this.fileInput.nativeElement.value = '';
            }
          }
        },
        error: (error) => {
          this.toaster.error(this.dir === 'rtl' ? 'فشل في تحميل الفيديو' : 'Failed to upload video');
          this.isUploading = false;
          this.uploadProgress = null;
          this.fileError = this.dir === 'rtl' ? 'حدث خطأ أثناء رفع الفيديو' : 'Error uploading video';
        }
      });

      const reader = new FileReader();
      reader.onload = () => {
        this.uploadedImageUrl = reader.result;
      };
      reader.readAsDataURL(this.file);
    }
  }

  cancelUpload() {
    if (this.uploadSub && this.uploadProgress && this.uploadProgress < 100) {
      this.displayDialog = true;
    }
  }

  confirmCancel() {
    this.displayDialog = false;
    this.cancelUpload();
  }

  reset() {
    this.uploadProgress = null;
    this.uploadSub = null;
    this.isUploading = false;
    this.fileError = '';
    this.fileName = '';
  }
}
