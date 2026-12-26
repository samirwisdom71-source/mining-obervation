import { Component, OnInit, ViewChild, TemplateRef } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { IPaginator } from '../../../models/paginator.model';
import { AuthService } from '../../../services/auth.service';
import { CommonModule } from '@angular/common';
import { PaginatorComponent } from '../../../shared/paginator/paginator.component';
import { BadgeModule } from 'primeng/badge';
import { ConfirmationService } from 'primeng/api';
import { ConfirmPopup } from 'primeng/confirmpopup';
import { ToastrService } from 'ngx-toastr';
import { Button } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { TooltipModule } from 'primeng/tooltip';
import { AbstractControl, FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { SignUpComponent } from '../sign-up/sign-up.component';
import { Drawer } from 'primeng/drawer';
import { DirectionService } from '../../../services/direction.service';

@Component({
  selector: 'app-account-management',
  standalone: true,
  imports: [RouterModule, FormsModule, ReactiveFormsModule, SignUpComponent, TranslateModule, TooltipModule, DialogModule, Drawer, BadgeModule, Button, ConfirmPopup, CommonModule, PaginatorComponent],
  templateUrl: './account-management.component.html',
  styleUrl: './account-management.component.scss',
  providers: [ConfirmationService]
})
export class AccountManagementComponent implements OnInit {
  roles = [] as { nameAr: string, nameEn: string, count: number }[]
  filterdAccountsList = [] as any[]
  _searchQuery = ""
  dir: 'rtl' | 'ltr' = 'rtl'
  set searchQuery(query: string) {
    this._searchQuery = query;
    this.filterdAccountsList = this.accountsList.filter(account => account.email.toLowerCase().includes(query.toLowerCase()) || account.roles.join('').toLowerCase().includes(query.toLowerCase()));
  }

  get searchQuery(): string {
    return this._searchQuery;
  }
  form: FormGroup;
  @ViewChild(ConfirmPopup) confirmPopup!: ConfirmPopup;
  @ViewChild('adminIcon') adminIcon!: TemplateRef<any>;
  @ViewChild('companyIcon') companyIcon!: TemplateRef<any>;
  @ViewChild('dataEntryIcon') dataEntryIcon!: TemplateRef<any>;
  @ViewChild('accountManagerIcon') accountManagerIcon!: TemplateRef<any>;
  @ViewChild('defaultIcon') defaultIcon!: TemplateRef<any>;

  accept() {
    this.confirmPopup.onAccept();
  }

  reject() {
    this.confirmPopup.onReject();
  }

  accountsList = [] as any[]

  // Pagination properties
  currentPage: number = 1;
  pageSize: number = 10;
  totalItems: number = 0;
  totalPages: number = 0;
  pages: number[] = [];

  showPassword = false;
  showConfirmPassword = false;

  isRTL: boolean = false;

  showSignUpDialog = false;

  dateSortDirection: 'asc' | 'desc' = 'asc';

  constructor(private router: Router,
    private authService: AuthService,
    private confirmationService: ConfirmationService,
    private toasterService: ToastrService,
    private fb: FormBuilder,
    private translateService: TranslateService,
    private dirService: DirectionService
  ) {
    this.form = this.fb.group(
      {
        password: ['', [Validators.required, Validators.minLength(6)]],
        confirmPassword: ['', Validators.required],
      },
      { validators: passwordMatchValidator('password', 'confirmPassword') }
    );
    this.dirService.direction$.subscribe(direction => {
      this.isRTL = direction === 'rtl';
    });
  }
  pageChangeHandler(page: number) {
    this.currentPage = page;
    this.fetchAccounts();
  }
  pageSizeChangeHandler(pageSize: number) {
    this.pageSize = pageSize;
    this.fetchAccounts();
  }
  isAllowedToEdit = false;
  sortDirection: 'asc' | 'desc' = 'asc';
  originalAccountsList: any[] = [];

  ngOnInit(): void {
    this.fetchAccounts();
    this.authService.hasRole(['Admin', 'AccountManager']).subscribe(isAllowed => {
      this.isAllowedToEdit = isAllowed;
    });
    this.loadCardRolesSummary();

    this.originalAccountsList = [...this.filterdAccountsList];
  }

  loadCardRolesSummary() {
    this.authService.getRolesCardSummary().subscribe(res => {
      this.roles = res;
    });
  }
  addAccount() {
    this.router.navigate(['manage-Accounts']);
  }
  fetchAccounts() {
    this.authService.getPagedAccounts(this.currentPage, this.pageSize).subscribe((data: any) => {
      this.totalItems = data.totalRecords || 0;
      this.totalPages = Math.ceil(this.totalItems / this.pageSize);
      this.accountsList = data.data || [];
      this.filterdAccountsList = this.accountsList;
      this.generatePageNumbers();
    }, error => {
      console.error('Error fetching accounts:', error);
      this.totalItems = 0;
      this.accountsList = [];
      this.filterdAccountsList = [];
      this.generatePageNumbers();
    });
  }
  generatePageNumbers() {
    const maxVisiblePages = 5;
    let startPage = Math.max(1, this.currentPage - Math.floor(maxVisiblePages / 2));
    let endPage = Math.min(this.totalPages, startPage + maxVisiblePages - 1);

    if (endPage - startPage + 1 < maxVisiblePages) {
      startPage = Math.max(1, endPage - maxVisiblePages + 1);
    }

    this.pages = Array.from({ length: endPage - startPage + 1 }, (_, i) => startPage + i);
  }
  goToPage(page: number) {
    if (page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
      this.fetchAccounts();
    }
  }
  nextPage() {
    if (this.currentPage < this.totalPages) {
      this.goToPage(this.currentPage + 1);
    }
  }
  previousPage() {
    if (this.currentPage > 1) {
      this.goToPage(this.currentPage - 1);
    }
  }
  changePageSize(size: number) {
    this.pageSize = size;
    this.currentPage = 1;
    this.fetchAccounts();
  }
  confirmBan(event: Event, accountId: string) {
    this.confirmationService.confirm({
      target: event.target as EventTarget,
      message: 'هل تريد تأكيد الإجراء ؟',
      accept: () => {
        const account = this.accountsList.find(x => x.userId === accountId);
        this.authService.banUser(accountId, !account.status).subscribe(res => {
          this.toasterService.success("تم تنفيذ الإجراء");
          this.accountsList = this.accountsList.map(x => {
            if (x.userId === accountId) {
              x.status = !account.status;
            }
            return x;
          })
        }, ({ error }) => {
          this.toasterService.error(error.message);
        })
      },
      reject: () => {
        this.toasterService.info("تم الغاء المسح");
      }
    });
  }

  visible: boolean = false;

  position: any = 'center';

  selectedAccountId: string | null = null;
  showDialog(position: any, accountId: string) {
    this.position = position;
    this.selectedAccountId = accountId;
    this.visible = true;
  }
  onSubmit() {
    if (this.form.valid) {
      this.authService.resetPassword({
        accountId: this.selectedAccountId,
        password: this.form.get('password')?.value,

      }).subscribe((res: any) => {
        this.toasterService.success("تم تغيير كلمة المرور بنجاح");
        this.visible = false;
      }, ({ error }) => {
        this.toasterService.error(error.message);
      })
    }
  }

  getRoleIcon(roleName: string): TemplateRef<any> {
    switch (roleName.toLowerCase()) {
      case 'admin':
        return this.adminIcon;
      case 'company':
        return this.companyIcon;
      case 'dataentry':
        return this.dataEntryIcon;
      case 'accountmanager':
        return this.accountManagerIcon;

      default:
        return this.defaultIcon;
    }
  }

  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }

  toggleConfirmPasswordVisibility() {
    this.showConfirmPassword = !this.showConfirmPassword;
  }

  get hasMinLength(): boolean {
    return this.form.get('password')?.value?.length >= 8;
  }

  get hasUpperCase(): boolean {
    return /[A-Z]/.test(this.form.get('password')?.value || '');
  }

  get hasLowerCase(): boolean {
    return /[a-z]/.test(this.form.get('password')?.value || '');
  }

  get hasNumber(): boolean {
    return /[0-9]/.test(this.form.get('password')?.value || '');
  }

  get hasSpecialChar(): boolean {
    return /[!@#$%^&*]/.test(this.form.get('password')?.value || '');
  }

  trackByRole(index: number, role: { nameAr: string, nameEn: string, count: number }): string {
    return role.nameEn;
  }

  sortByRoles() {
    this.sortDirection = this.sortDirection === 'asc' ? 'desc' : 'asc';

    this.filterdAccountsList.sort((a, b) => {
      const rolesA = a.roles.join(',');
      const rolesB = b.roles.join(',');

      if (this.sortDirection === 'asc') {
        return rolesA.localeCompare(rolesB);
      } else {
        return rolesB.localeCompare(rolesA);
      }
    });
  }

  getStartIndex(): number {
    if (this.totalItems === 0) return 0;
    return ((this.currentPage - 1) * this.pageSize + 1);
  }

  getEndIndex(): number {
    if (this.totalItems === 0) return 0;
    const end = this.currentPage * this.pageSize;
    return Math.min(end, this.totalItems);
  }

  getRoleTranslation(role: string): string {
    return `roles.${role.toLowerCase()}`;
  }

  getRoleColor(role: string): string {
    const roleColors: { [key: string]: string } = {
      'admin': 'bg-red-100 text-red-800',
      'accountmanager': 'bg-blue-100 text-blue-800',
      'company': 'bg-green-100 text-green-800',
      'dataentry': 'bg-yellow-100 text-yellow-800'
    };
    return roleColors[role.toLowerCase()] || 'bg-gray-100 text-gray-800';
  }

  openSignUpDialog() {
    this.showSignUpDialog = true;
  }

  closeSignUpDialog() {
    this.showSignUpDialog = false;
  }

  onSignUpComplete() {
    this.closeSignUpDialog();
    // You might want to refresh your account list here
  }
  confirm(event: Event, id: any) {
    this.confirmationService.confirm({
      target: event.target as EventTarget,
      message: 'هل تريد تأكيد المسح',
      accept: () => {

        this.authService.deleteAccount(id).subscribe(res => {
          this.toasterService.success("تم حذف الحساب بنجاح");
          this.fetchAccounts();
          this.loadCardRolesSummary();

        })
      },
      reject: () => {
        this.toasterService.info("تم الغاء المسح");
      }
    });
  }

  sortByDate() {
    this.dateSortDirection = this.dateSortDirection === 'asc' ? 'desc' : 'asc';

    this.filterdAccountsList.sort((a, b) => {
      const dateA = new Date(a.createAt).getTime();
      const dateB = new Date(b.createAt).getTime();

      return this.dateSortDirection === 'asc'
        ? dateA - dateB
        : dateB - dateA;
    });
  }
}
function passwordMatchValidator(password: string, confirmPassword: string): ValidatorFn {
  return (formGroup: AbstractControl): ValidationErrors | null => {
    const passwordControl = formGroup.get(password);
    const confirmPasswordControl = formGroup.get(confirmPassword);

    if (!passwordControl || !confirmPasswordControl) {
      return null; // Return null if controls are missing
    }

    const isMatching = passwordControl.value === confirmPasswordControl.value;
    return isMatching ? null : { passwordMismatch: true };
  };


}
