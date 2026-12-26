import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InvestmentOpportunitiyDetailsComponent } from './investment-opportunitiy-details.component';

describe('InvestmentOpportunitiyDetailsComponent', () => {
  let component: InvestmentOpportunitiyDetailsComponent;
  let fixture: ComponentFixture<InvestmentOpportunitiyDetailsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InvestmentOpportunitiyDetailsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(InvestmentOpportunitiyDetailsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
