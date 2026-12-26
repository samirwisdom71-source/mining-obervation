import { Component } from '@angular/core';
import { AuthService } from '../../../services/auth.service';
import { authUser } from '../../../models/auth.models';
import { Router, RouterModule } from '@angular/router';
import { FormControl, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { Message } from 'primeng/message';
import { TranslateModule } from '@ngx-translate/core';
import { TurnstileComponent } from '../turnstile/turnstile.component';
import { CommonModule } from '@angular/common';
@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, RouterModule, Message, TranslateModule, FormsModule, ReactiveFormsModule, TurnstileComponent],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  showAlert = true;
  email = ""
  password = "";
  isPassword = true;
  isSubmitted = false;
  isError = false;
  errorMessage: any;
  turnstileToken: string = '';

  toggolePassword() {
    this.isPassword = !this.isPassword;
  }

  loginForm!: FormGroup;
  constructor(private authService: AuthService, private toasterService: ToastrService, private router: Router) {
    this.loginForm = new FormGroup({
      email: new FormControl('', [Validators.required, Validators.email]),
      password: new FormControl('', [Validators.required])
    });
  }

  login() {
    this.isSubmitted = true;
    if (!this.loginForm.valid) {
      this.toasterService.error('خطأ في المحتوى المدخل');
      return;
    }
    // Use "bypass" token if Turnstile widget didn't load or provide a token
    const token = this.turnstileToken || 'bypass';
    this.authService.login({
      email: this.email,
      passWord: this.password,
      turnstileToken: token
    }).subscribe((user: authUser) => {

      if (user.isAuthenticated) {
        this.toasterService.success("تم التسجيل بنجاح");
        if (user.roles.includes("Company")) {
          this.router.navigateByUrl('/').then(() => window.location.reload());
        }
        if (user.roles.includes("DataEntry") || user.roles.includes("Admin")) {
          this.router.navigateByUrl('/portal/dashboard').then(() => window.location.reload());
        } else {
          this.router.navigateByUrl('/').then(() => window.location.reload());
        }
        this.authService.setCurrentUser(user);
      }
    }, ({ error }) => {
      this.isError = true;
      // this.toasterService.info(error.message);
      this.errorMessage = [{ severity: 'info', detail: error.message }];
    })
  }
  closeAlert() {
    this.showAlert = false;
  }

}
