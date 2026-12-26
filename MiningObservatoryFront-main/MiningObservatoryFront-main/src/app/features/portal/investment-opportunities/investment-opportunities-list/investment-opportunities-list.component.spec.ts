import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InvestmentOpportunitiesListComponent } from './investment-opportunities-list.component';

describe('InvestmentOpportunitiesListComponent', () => {
  let component: InvestmentOpportunitiesListComponent;
  let fixture: ComponentFixture<InvestmentOpportunitiesListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InvestmentOpportunitiesListComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(InvestmentOpportunitiesListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
