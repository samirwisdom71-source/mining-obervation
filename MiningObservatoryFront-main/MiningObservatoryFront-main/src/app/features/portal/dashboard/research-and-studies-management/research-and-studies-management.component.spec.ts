import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ResearchAndStudiesManagementComponent } from './research-and-studies-management.component';

describe('ResearchAndStudiesManagementComponent', () => {
  let component: ResearchAndStudiesManagementComponent;
  let fixture: ComponentFixture<ResearchAndStudiesManagementComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ResearchAndStudiesManagementComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ResearchAndStudiesManagementComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
