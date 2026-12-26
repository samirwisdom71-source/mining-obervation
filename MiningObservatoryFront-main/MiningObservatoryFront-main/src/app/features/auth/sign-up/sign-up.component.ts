import { CommonModule } from '@angular/common';
import { Component, OnInit, Output, EventEmitter, ViewChild } from '@angular/core';
import { AbstractControl, FormControl, FormGroup, FormsModule, ReactiveFormsModule, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { FileUploadModule, FileUpload } from 'primeng/fileupload';
import { BadgeModule } from 'primeng/badge';
import { AuthService } from '../../../services/auth.service';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Message } from 'primeng/message';
import { Button } from 'primeng/button';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-sign-up',
  standalone: true,
  imports: [FormsModule, Message, Button, TranslateModule, RouterModule, BadgeModule, ReactiveFormsModule, FileUploadModule, CommonModule],
  templateUrl: './sign-up.component.html',
  styleUrl: './sign-up.component.scss'
})
export class SignUpComponent implements OnInit {
  @Output() signUpComplete = new EventEmitter<void>();
  @ViewChild('fileUpload') fileUpload: FileUpload;

  constructor(private route: ActivatedRoute, private router: Router, private toastr: ToastrService, private authService: AuthService) {
  }
  errorMessage: any;
  ngOnInit(): void {
    this.route.params.subscribe((data: any) => {
      this.accountId = data.accoutId;
      console.log("accountIdaccountIdaccountId", this.accountId);
    });

    this.signUpForm = new FormGroup({
      name: new FormControl('', [Validators.required]),
      email: new FormControl('', [Validators.required, Validators.email, Validators.pattern('[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$')]),
      password: new FormControl('', [Validators.required, this.strongPasswordValidator()]),
      confirmPassword: new FormControl('', [Validators.required]),
      role: new FormControl('', [Validators.required])
    }, {
      validators: this.passwordMatchValidator as any
    });



    // Listen to role changes
    this.signUpForm.get('role')?.valueChanges.subscribe(selectedRole => {
      this.role = selectedRole;
      if (selectedRole !== 'Company') {
        this.removeImage(); // Clear image if role is changed from Company
      }
    });


    this.signUpForm.get('password')?.valueChanges.subscribe((value: string) => {
      this.hasMinLength = value?.length >= 8;
      this.hasUpperCase = /[A-Z]/.test(value);
      this.hasLowerCase = /[a-z]/.test(value);
      this.hasNumber = /\d/.test(value);
      this.hasSpecialChar = /[!@#$%^&*(),.?":{}|<>]/.test(value);
    });
  }
  accountId = ""
  signUpForm: FormGroup;
  isPassword = true;
  isConfirmPassword = true;
  isSubmitted = false;
  hasMinLength = false;
  hasUpperCase = false;
  hasLowerCase = false;
  hasNumber = false;
  hasSpecialChar = false;
  role = 'Company'
  toggolePassword() {
    this.isPassword = !this.isPassword;
  }

  toggoleConfirmPassword() {
    this.isConfirmPassword = !this.isConfirmPassword;
  }
  files = [] as any[];

  totalSize: number = 0;

  totalSizePercent: number = 0;
  previewImage: string | null = null;

  onRemoveFile(event: any) {
    this.files = [];
    this.totalSize = 0;
    this.totalSizePercent = 0;
    this.previewImage = null;
  }

  onSelectedFiles(event: any) {
    this.files = event.currentFiles;
    if (this.files?.length > 0) {
      const file = this.files[0];
      this.totalSize = parseInt(this.formatSize(file.size));
      this.totalSizePercent = this.totalSize / 10;

      if (file.type.startsWith('image/')) {
        const reader = new FileReader();
        reader.onload = (e: any) => {
          this.previewImage = e.target.result;
        };
        reader.readAsDataURL(file);
      }
    }
  }
  onClear(fileUpload: FileUpload) {
    this.files = [];
    this.totalSize = 0;
    this.totalSizePercent = 0;
    this.previewImage = null;

    // No need to call fileUpload.clear() again
  }

  private readonly fileSizeTypes = ['B', 'KB', 'MB', 'GB', 'TB'];

  formatSize(bytes: any) {
    const k = 1024;
    const dm = 3;
    const sizes = this.fileSizeTypes;
    if (bytes === 0) {
      return `0 ${sizes[0]}`;
    }

    const i = Math.floor(Math.log(bytes) / Math.log(k));
    const formattedSize = parseFloat((bytes / Math.pow(k, i)).toFixed(dm));

    return `${formattedSize} ${sizes[i]}`;
  }
  isError = false;
  onSubmit() {
    this.isSubmitted = true;

    // Add validation for company logo if role is Company
    if (this.signUpForm.get('role')?.value === 'Company' && !this.files.length) {
      this.isError = true;
      this.errorMessage = [{ severity: 'error', detail: 'يرجى تحميل شعار الشركة' }];
      return;
    }

    if (this.signUpForm.valid) {
      if (this.signUpForm.get('role')?.value === 'Company') {
        const formData = new FormData();
        formData.append('companyName', this.signUpForm.get('name')?.value);
        formData.append('email', this.signUpForm.get('email')?.value);
        formData.append('password', this.signUpForm.get('password')?.value);
        formData.append('confirmPassword', this.signUpForm.get('confirmPassword')?.value);
        formData.append('role', this.signUpForm.get('role')?.value);
        formData.append('CompanyLogo', this.files[0]);

        this.authService.signUpCompany(formData).subscribe({
          next: (res: any) => {
            this.toastr.success("تم تسجيل الحساب بنجاح");
            this.signUpForm.reset();
            this.signUpComplete.emit();
          },
          error: ({ error }) => {
            this.isError = true;
            this.errorMessage = [{ severity: 'error', detail: error }];
          }
        });
      } else {
        this.authService.signUp({
          'name': this.signUpForm.get('name')?.value,
          'email': this.signUpForm.get('email')?.value,
          'password': this.signUpForm.get('password')?.value,
          'confirmPassword': this.signUpForm.get('confirmPassword')?.value,
          'role': this.signUpForm.get('role')?.value
        }).subscribe({
          next: (res: any) => {
            this.toastr.success("تم تسجيل الحساب بنجاح");
            this.signUpComplete.emit();
          },
          error: ({ error }) => {
            this.isError = true;
            this.errorMessage = [{ severity: 'error', detail: error }];
          }
        });
      }
    }

    this.signUpForm.get('password')?.valueChanges.subscribe(() => {
      this.signUpForm.updateValueAndValidity();
    });

    this.signUpForm.get('confirmPassword')?.valueChanges.subscribe(() => {
      this.signUpForm.updateValueAndValidity();
    });

  }
  strongPasswordValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const value = control.value;
      if (!value) {
        return null; // Allow other validators like 'required' to handle empty input
      }
      const hasUpperCase = /[A-Z]/.test(value); // Check for at least one uppercase letter
      const hasLowerCase = /[a-z]/.test(value); // Check for at least one lowercase letter
      const hasNumber = /\d/.test(value); // Check for at least one digit
      const hasSpecialChar = /[!@#$%^&*(),.?":{}|<>]/.test(value); // Check for at least one special character
      const isValid = hasUpperCase && hasLowerCase && hasNumber && hasSpecialChar;
      return isValid ? null : { strongPassword: true };
    };
  }
  passwordMatchValidator(formGroup: FormGroup): ValidationErrors | null {
    const password = formGroup.get('password')?.value;
    const confirmPassword = formGroup.get('confirmPassword')?.value;

    if (!confirmPassword) return null; // Skip until user types

    return password === confirmPassword ? null : { mismatch: true };
  }

  closeDialog() {
    this.signUpComplete.emit();
  }
  removeImage() {
    this.previewImage = null;
    this.files = [];
    this.totalSize = 0;
    this.totalSizePercent = 0;
    if (this.fileUpload) {
      this.fileUpload.clear();
    }
  }
}
