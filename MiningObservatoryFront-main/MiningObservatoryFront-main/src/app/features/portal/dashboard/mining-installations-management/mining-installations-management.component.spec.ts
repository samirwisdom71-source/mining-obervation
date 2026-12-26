import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MiningInstallationsManagementComponent } from './mining-installations-management.component';

describe('MiningInstallationsManagementComponent', () => {
  let component: MiningInstallationsManagementComponent;
  let fixture: ComponentFixture<MiningInstallationsManagementComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MiningInstallationsManagementComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MiningInstallationsManagementComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
