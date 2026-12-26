// confirm-email.component.ts
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { AuthService } from '../../../services/auth.service';
import { CommonModule } from '@angular/common';
import confetti from 'canvas-confetti';

@Component({
    selector: 'app-confirm-email',
    standalone: true,
    imports: [CommonModule, RouterModule],
    templateUrl: './confirmemail.component.html'
})
export class ConfirmEmailComponent implements OnInit {
    message = '';
    status: 'success' | 'error' | 'loading' = 'loading';

    constructor(
        private route: ActivatedRoute,
        private router: Router,
        private authService: AuthService
    ) { }
    startFallingConfetti() {
        const duration = 4 * 1000; // 4 ثواني
        const end = Date.now() + duration;

        (function frame() {
            confetti({
                particleCount: 2,
                angle: 90,
                spread: 55,
                origin: { x: Math.random(), y: 0 },
                colors: ['#4A2A25', '#00BFA6', '#FFD700']
            });

            if (Date.now() < end) {
                requestAnimationFrame(frame);
            }
        })();
    }



    ngOnInit(): void {
        const email = this.route.snapshot.queryParamMap.get('email');
        const token = this.route.snapshot.queryParamMap.get('token');

        if (!email || !token) {
            this.status = 'error';
            this.message = 'الرابط غير صالح أو مفقود.';
            return;
        }

        // Validate token format (should be Base64Url encoded)
        if (token.length < 10 || !/^[A-Za-z0-9_-]+$/.test(token)) {
            this.status = 'error';
            this.message = 'رمز التأكيد غير صالح. يرجى طلب رابط تأكيد جديد.';
            return;
        }

        this.authService.confirmEmail({ email, token }).subscribe({
            next: () => {
                this.status = 'success';
                this.message = 'تم تأكيد البريد الإلكتروني بنجاح. سيتم تحويلك لتسجيل الدخول.';
                this.startFallingConfetti();
                setTimeout(() => this.router.navigate(['/login']), 4000);
            },
            error: (error) => {
                this.status = 'error';
                const errorMsg = error?.error?.error || error?.error?.message || 'فشل في تأكيد البريد الإلكتروني. تأكد من صحة الرابط.';
                this.message = errorMsg;
                console.error('Email confirmation error:', error);
            }
        });
    }
}
