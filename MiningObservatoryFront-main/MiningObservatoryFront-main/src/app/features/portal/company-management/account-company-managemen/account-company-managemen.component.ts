import { Component, ViewChild } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { ConfirmationService } from 'primeng/api';
import { ConfirmPopup, ConfirmPopupModule } from 'primeng/confirmpopup';
import { IPaginator } from '../../../../models/paginator.model';
import { AuthService } from '../../../../services/auth.service';
import { Router, RouterModule } from '@angular/router';
import { BadgeModule } from 'primeng/badge';
import { PaginatorComponent } from '../../../../shared/paginator/paginator.component';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { TranslateModule } from '@ngx-translate/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-account-company-managemen',
  standalone: true,
  imports: [RouterModule, BadgeModule, CommonModule, TranslateModule, PaginatorComponent, ConfirmPopupModule, ButtonModule, DialogModule, ReactiveFormsModule, FormsModule],
  templateUrl: './account-company-managemen.component.html',
  styleUrl: './account-company-managemen.component.scss',
  providers: [ConfirmationService]
})
export class AccountCompanyManagemenComponent {
  form: FormGroup;
  @ViewChild(ConfirmPopup) confirmPopup!: ConfirmPopup;

  accept() {
    this.confirmPopup.onAccept();
  }

  reject() {
    this.confirmPopup.onReject();
  }

  accountsList = [] as any[]
  pageNumber = 1;
  page_size = 10;
  paginator = {} as IPaginator;
  searchQuery: string = '';
  statusFilter: string = 'all';
  visibilityFilter: string = 'all';
  filteredAccountsList: any[] = [];

  constructor(
    private router: Router,
    private authService: AuthService,
    private confirmationService: ConfirmationService,
    private toasterService: ToastrService,
    private fb: FormBuilder
  ) {
    this.form = this.fb.group(
      {
        password: ['', [Validators.required, Validators.minLength(6)]],
        confirmPassword: ['', Validators.required],
      },
      { validators: passwordMatchValidator('password', 'confirmPassword') }
    );
    this.filteredAccountsList = [...this.accountsList];
  }

  pageChangeHandler(page: number) {
    this.pageNumber = page;
    this.fetchAccounts();
  }

  pageSizeChangeHandler(pageSize: number) {
    this.page_size = pageSize;
    this.fetchAccounts();
  }

  isAllowedToEdit = false;

  ngOnInit(): void {
    this.fetchAccounts();
    this.authService.hasRole(['Admin', 'AccountManager']).subscribe(isAllowed => {
      this.isAllowedToEdit = isAllowed;
    });
  }

  fetchAccounts() {
    this.authService.getPagedCompanyAccounts(this.pageNumber, this.page_size).subscribe((data: any) => {
      this.page_size = data.pageSize;
      this.paginator.total_records = data.totalRecords;
      this.paginator.page = data.pageNumber;
      this.paginator.page = data.page;
      this.accountsList = data.data;
      this.filteredAccountsList = [...this.accountsList];
    });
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
          this.filteredAccountsList = this.accountsList;
          this.fetchAccounts();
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
        this.form.reset();
      }, ({ error }) => {
        this.toasterService.error(error.message);
      })
    }
  }

  confirm(event: Event, id: any) {
    this.confirmationService.confirm({
      target: event.target as EventTarget,
      message: 'هل تريد تأكيد المسح',
      accept: () => {
        this.authService.deleteAccount(id).subscribe(res => {
          this.toasterService.success("تم حذف الحساب بنجاح");
          this.fetchAccounts();
        })
      },
      reject: () => {
        this.toasterService.info("تم الغاء المسح");
      }
    });
  }

  onSearch(query: string) {
    this.applyFilters();
  }

  onFilterChange() {
    this.applyFilters();
  }

  applyFilters() {
    let filtered = [...this.accountsList];

    if (this.searchQuery) {
      const searchTerm = this.searchQuery.toLowerCase();
      filtered = filtered.filter(account =>
        account.email.toLowerCase().includes(searchTerm) ||
        account.companyName.toLowerCase().includes(searchTerm)
      );
    }

    if (this.statusFilter !== 'all') {
      filtered = filtered.filter(account => {
        if (this.statusFilter === 'active') return !account.status;
        if (this.statusFilter === 'banned') return account.status;
        return true;
      });
    }

    if (this.visibilityFilter !== 'all') {
      filtered = filtered.filter(account => {
        if (this.visibilityFilter === 'published') return account.isApproved;
        if (this.visibilityFilter === 'hidden') return !account.isApproved;
        return true;
      });
    }

    this.filteredAccountsList = filtered;
  }

  clearSearch() {
    this.searchQuery = '';
    this.applyFilters();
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
