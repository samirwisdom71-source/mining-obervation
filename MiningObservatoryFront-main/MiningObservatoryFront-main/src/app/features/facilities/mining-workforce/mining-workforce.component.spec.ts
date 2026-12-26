import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MiningWorkforceComponent } from './mining-workforce.component';

describe('MiningWorkforceComponent', () => {
  let component: MiningWorkforceComponent;
  let fixture: ComponentFixture<MiningWorkforceComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MiningWorkforceComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MiningWorkforceComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
