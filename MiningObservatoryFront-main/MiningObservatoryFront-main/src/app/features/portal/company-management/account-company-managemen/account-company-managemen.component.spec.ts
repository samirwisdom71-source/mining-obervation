import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AccountCompanyManagemenComponent } from './account-company-managemen.component';

describe('AccountCompanyManagemenComponent', () => {
  let component: AccountCompanyManagemenComponent;
  let fixture: ComponentFixture<AccountCompanyManagemenComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AccountCompanyManagemenComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AccountCompanyManagemenComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
