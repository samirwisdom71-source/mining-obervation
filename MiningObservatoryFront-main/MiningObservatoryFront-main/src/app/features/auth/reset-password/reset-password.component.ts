
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators, AbstractControl, ValidationErrors, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { AuthService } from '../../../services/auth.service';
import { ToastrService } from 'ngx-toastr';

@Component({
    selector: 'app-reset-password',
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule, HttpClientModule],
    templateUrl: './reset-password.component.html'
})
export class ResetPasswordComponent implements OnInit {
    form: FormGroup;
    email: string = '';
    token: string = '';
    loading = false;
    message = '';

    constructor(
        private route: ActivatedRoute,
        private router: Router,
        private fb: FormBuilder,
        private authService: AuthService,
        private toastrService: ToastrService
    ) {
        this.form = this.fb.group({
            newPassword: ['', [Validators.required, Validators.minLength(6)]],
            confirmPassword: ['']
        }, { validators: this.passwordsMatch });
    }

    ngOnInit(): void {
        this.route.queryParams.subscribe(params => {
            this.email = params['email'] || '';
            this.token = params['token'] || '';
        });
        this.form.get('newPassword')?.valueChanges.subscribe(password => {
            this.validatePasswordStrength(password || '');
        });

    }

    get newPassword() {
        return this.form.get('newPassword');
    }

    get confirmPassword() {
        return this.form.get('confirmPassword');
    }

    passwordsMatch(group: AbstractControl): ValidationErrors | null {
        const pass = group.get('newPassword')?.value;
        const confirm = group.get('confirmPassword')?.value;
        return pass === confirm ? null : { mismatch: true };
    }

    submit(): void {
        if (this.form.invalid) return;

        this.loading = true;

        this.authService.confirmResetPassword({
            email: this.email,
            token: this.token,
            newPassword: this.form.value.newPassword
        }).subscribe({
            next: () => {
                this.message = 'تم تغيير كلمة المرور بنجاح. يمكنك الآن تسجيل الدخول.';
                this.loading = false;
                setTimeout(() => this.router.navigate(['/login']), 4000);
            },
            error: (err) => {
                this.message = err?.error?.message || 'حدث خطأ أثناء إعادة تعيين كلمة المرور.';
                this.loading = false;
                this.toastrService.error(this.message);
            }
        });
    }

    showNewPassword = false;
    showConfirmPassword = false;

    toggleNewPassword() {
        this.showNewPassword = !this.showNewPassword;
    }
    toggleConfirmPassword() {
        this.showConfirmPassword = !this.showConfirmPassword;
    }
    navigateToLogin() {
        this.router.navigate(['/login'])
    }
    hasMinLength = false;
    hasUpperCase = false;
    hasLowerCase = false;
    hasNumber = false;
    hasSpecialChar = false;
    validatePasswordStrength(password: string): void {
        this.hasMinLength = password.length >= 8;
        this.hasUpperCase = /[A-Z]/.test(password);
        this.hasLowerCase = /[a-z]/.test(password);
        this.hasNumber = /[0-9]/.test(password);
        this.hasSpecialChar = /[!@#$%^&*]/.test(password);
    }

}
