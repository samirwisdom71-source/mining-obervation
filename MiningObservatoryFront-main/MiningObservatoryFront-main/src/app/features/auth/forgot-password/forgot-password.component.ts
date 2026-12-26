import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../../services/auth.service';
import { CommonModule } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { Router } from '@angular/router';
import { TurnstileComponent } from '../turnstile/turnstile.component';

@Component({
    selector: 'app-forgot-password',
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule,TurnstileComponent],
    templateUrl: './forgot-password.component.html'
})
export class ForgotPasswordComponent {
    form: FormGroup;
    message: string = '';
    loading: boolean = false;
    turnstileToken: string = '';

    constructor(
        private fb: FormBuilder,
        private http: HttpClient,
        private authService: AuthService,
        private toastrService: ToastrService,
        private router: Router
    ) {
        this.form = this.fb.group({
            email: ['', [Validators.required, Validators.email]]
        });
    }

    get email() {
        return this.form.get('email');
    }
    disbaleIt = false;

    submit(): void {
        if (this.form.invalid || !this.turnstileToken) return;

        this.loading = true;
        const email = this.form.value.email;
        this.disbaleIt = true;
        this.authService.forgotPassword(email, this.turnstileToken).subscribe({
            next: () => {
                this.message = `تم إرسال رابط إعادة تعيين كلمة المرور إلى ${email}`;
                this.loading = false;
                this.toastrService.success(this.message);
                this.disbaleIt = true;

                setTimeout(() => {
                    this.router.navigate(['/login']);
                }, 3000);

            },
            error: (err) => {
                this.message = err.error || 'حدث خطأ غير متوقع.';
                this.loading = false;
                this.disbaleIt = false;
                this.toastrService.error(this.message);
            }
        });
    }
}
