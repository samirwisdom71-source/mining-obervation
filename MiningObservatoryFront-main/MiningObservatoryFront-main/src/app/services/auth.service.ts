import { Injectable } from '@angular/core';
import { authUser, loginModel, signupModel } from '../models/auth.models';
import { HttpClient } from '@angular/common/http';
import { map, ReplaySubject, Observable } from 'rxjs';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  api_url = environment.base_url;
  private authBufferSub = new ReplaySubject<authUser | null>(1);
  authBufferSub$ = this.authBufferSub.asObservable();
  constructor(private http: HttpClient) { }
  login(model: loginModel) {
    return this.http.post<authUser>(this.api_url + 'Auth/token', model).pipe(map((user) => {
      if (user.isAuthenticated) {
        localStorage.setItem('authUser', JSON.stringify(user));
        this.authBufferSub.next(user)
      }
      return user;
    }))
  }
  hasRole(roles: string[]) {
    return this.authBufferSub$.pipe(
      map(authUser => {
        if (!authUser) return false;
        return roles.some(role => authUser.roles.includes(role));
      })
    );
  }
  setCurrentUser(auth: authUser) {
    this.authBufferSub.next(auth);
  }
  logout() {
    this.authBufferSub.next(null);
    localStorage.removeItem('authUser');

  }
  signUp(model: any) {
    return this.http.post(this.api_url + "Auth/register", model)
  }

  signUpCompany(model: any) {
    return this.http.post(this.api_url + "Auth/registerCompany", model)
  }
  editeUser(model: any) {
    return this.http.post(this.api_url + `Auth/editeUser`, model);
  }
  getPagedAccounts(pageNumber: number, pageSize: number) {
    return this.http.get(this.api_url + `Auth/users-with-roles?page=${pageNumber}&size=${pageSize}`);
  }
  getPagedCompanyAccounts(pageNumber: number, pageSize: number) {
    return this.http.get(this.api_url + `Auth/GetUsersByRole?role=Company&page=${pageNumber}&size=${pageSize}`);
  }

  banUser(userId: string, status: boolean) {
    return this.http.put(this.api_url + `Auth/ban-user/${userId}?AccountStatus=${status}`, {});
  }
  resetPassword(model: any) {
    return this.http.post(this.api_url + `Auth/admin-reset-password`, model);
  }

  deleteAccount(accountId: string) {
    return this.http.delete(this.api_url + `CompanyProfile/${accountId}`);
  }

  getRolesCardSummary() {
    return this.http.get<any>(`${this.api_url}Auth/role-counts`);
  }
  forgotPassword(email: string, turnstileToken: string) {
    return this.http.post(this.api_url + `Auth/request-password-reset`, { email, turnstileToken });
  }
  confirmResetPassword(model: any) {
    return this.http.post(this.api_url + `Auth/confirm-password-reset`, model);
  }
  confirmEmail(model: any) {
    return this.http.post(this.api_url + `Auth/confirm-email`, model);
  }
  getToken() {
    return localStorage.getItem('authUser') ? JSON.parse(localStorage.getItem('authUser')!).token : null;
  }
  changePassword(currentPassword: string, newPassword: string) {
    return this.http.post(this.api_url + `Auth/change-password`, { currentPassword, newPassword });
  }
  updateProfileImage(formData: FormData): Observable<any> {
    return this.http.post<any>(`${this.api_url}api/Auth/UpdateProfileImage`, formData);
  }
  updateUserProfileImage(formData: FormData): Observable<any> {
    return this.http.post<any>(`${this.api_url}Auth/update-user-profile-image`, formData);
  }


  getUserStats() {
    return this.http.get<any>(`${this.api_url}Auth/user-activity-stats`);
  }
}
