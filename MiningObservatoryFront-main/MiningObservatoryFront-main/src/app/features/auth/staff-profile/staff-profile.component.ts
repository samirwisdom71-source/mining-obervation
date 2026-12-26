import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { authUser } from '../../../models/auth.models';
import { AuthService } from '../../../services/auth.service';
import { Subscription } from 'rxjs';
import { Drawer } from 'primeng/drawer';
import { Button } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { FormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';
import { ImageCroppedEvent, ImageCropperComponent, LoadedImage } from 'ngx-image-cropper';
import { DialogModule } from 'primeng/dialog';
import { environment } from '../../../../environments/environment.development';
import { ToastrService } from 'ngx-toastr';


@Component({
  selector: 'app-staff-profile',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    TranslateModule,
    RouterModule,
    Drawer,
    Button,
    InputTextModule,
    DialogModule,
    ImageCropperComponent

  ],
  templateUrl: './staff-profile.component.html',
  styleUrl: './staff-profile.component.scss'
})
export class StaffProfileComponent implements OnInit, OnDestroy {
  user: authUser;
  userStats: any;
  private subscription: Subscription;

  showChangePasswordSidebar = false;
  changePasswordData = {
    currentPassword: '',
    newPassword: '',
    confirmPassword: ''
  };
  changePasswordError = '';
  changePasswordSuccess = false;
  apiUrl = environment.base_url;
  showCurrentPassword = false;
  showNewPassword = false;
  showConfirmPassword = false;

  isProfileModalVisible = false;
  position: 'center' = 'center';
  croppedImageForPreview: string = '';

  imageFormat: string = 'png';

  constructor(private authService: AuthService, private toastr: ToastrService) { }

  ngOnInit(): void {
    this.subscription = this.authService.authBufferSub$.subscribe((user) => {
      this.user = user;
      this.loadUserStats();
    });
  }

  ngOnDestroy(): void {
    this.subscription?.unsubscribe();
  }

  changePassword(): void {
    this.showChangePasswordSidebar = true;
    this.changePasswordData = { currentPassword: '', newPassword: '', confirmPassword: '' };
    this.changePasswordError = '';
    this.changePasswordSuccess = false;
  }

  closeChangePasswordSidebar(): void {
    this.showChangePasswordSidebar = false;
    this.changePasswordError = '';
    this.changePasswordSuccess = false;
  }

  submitChangePassword(): void {
    this.changePasswordError = '';
    this.changePasswordSuccess = false;

    if (this.changePasswordData.newPassword !== this.changePasswordData.confirmPassword) {
      this.changePasswordError = 'كلمتا المرور غير متطابقتين';
      return;
    }

    this.authService.changePassword(
      this.changePasswordData.currentPassword,
      this.changePasswordData.newPassword
    ).subscribe({
      next: () => {
        this.changePasswordSuccess = true;
        setTimeout(() => this.closeChangePasswordSidebar(), 1500);
      },
      error: (err) => {
        console.log("mokassem", err);
        if (err?.error == "Incorrect password.") {
          this.changePasswordError = "كلمة المرور الحالية غير صحيحة";
        } else {
          this.changePasswordError = err?.error || 'حدث خطأ أثناء تغيير كلمة المرور';
        }
      }
    });
  }

  get hasMinLength(): boolean {
    return this.changePasswordData.newPassword?.length >= 8;
  }

  get hasUpperCase(): boolean {
    return /[A-Z]/.test(this.changePasswordData.newPassword || '');
  }

  get hasLowerCase(): boolean {
    return /[a-z]/.test(this.changePasswordData.newPassword || '');
  }

  get hasNumber(): boolean {
    return /[0-9]/.test(this.changePasswordData.newPassword || '');
  }

  get hasSpecialChar(): boolean {
    return /[!#$%^&*]/.test(this.changePasswordData.newPassword || '');
  }

  get isPasswordValid(): boolean {
    return this.hasMinLength &&
      this.hasUpperCase &&
      this.hasLowerCase &&
      this.hasNumber &&
      this.hasSpecialChar;
  }

  loadUserStats() {
    this.authService.getUserStats().subscribe((stats) => {
      this.userStats = stats;
    });
  }

  // ================================================
  imageChangedEvent: Event | null = null;
  croppedImage: any;

  croppedImageForPreviewModal: any;
  fileChangeEvent(event: any): void {
    const file = event.target.files[0];

    if (!file || !file.type.startsWith('image/')) {
      console.warn('Invalid file format');
      return;
    }

    this.imageChangedEvent = event; // ✅ Pass the original event
  }

  croppedImageForPerviewModal: any;
  imageCropped(event: ImageCroppedEvent): void {
    this.croppedImage = event.blob; // for uploading
    this.croppedImageForPreviewModal = event.base64; // for <img [src]>
  }


  blobToBase64(blob: any): Promise<string> {
    return new Promise((resolve, reject) => {
      const reader = new FileReader();
      reader.readAsDataURL(blob); // This will convert it to base64
      reader.onloadend = () => {
        resolve(reader.result as string);
      };
      reader.onerror = (err) => reject(err);
    });
  }

  imageLoaded(image: LoadedImage): void {
    // show cropper
    console.log('Image loaded', image);
  }

  cropperReady(event: any): void {
    // cropper ready
    console.log('Cropper ready', event);
  }

  loadImageFailed(event: any): void {
    // show message
    console.error('Load image failed', event);
    this.toastr.error('فشل تحميل الصورة');
  }

  onUpdateProfileImage() {
    if (!this.croppedImage) {
      this.toastr.warning("الرجاء اختيار صورة أولاً");
      return;
    }

    const fileName = `profile-image.${this.imageFormat}`;
    const file = new File([this.croppedImage], fileName, { type: `image/${this.imageFormat}` });

    const formData = new FormData();
    formData.append('image', file);

    this.authService.updateUserProfileImage(formData).subscribe({
      next: (res) => {
        this.toastr.success("تم التحديث بنجاح");
        this.isProfileModalVisible = false;
        this.loadUserStats();
      },
      error: (err) => {
        this.toastr.error("حدث خطأ أثناء التحديث الرجاء المحاولة مرة أخرى");
      }
    });
  }

  onProfileImageUpdate(): void {
    this.isProfileModalVisible = true;
    this.imageChangedEvent = null;
    this.croppedImage = null;
    this.croppedImageForPreview = null;
  }
}
