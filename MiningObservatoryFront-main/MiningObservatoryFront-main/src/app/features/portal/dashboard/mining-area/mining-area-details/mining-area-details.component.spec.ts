import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MiningAreaDetailsComponent } from './mining-area-details.component';

describe('MiningAreaDetailsComponent', () => {
  let component: MiningAreaDetailsComponent;
  let fixture: ComponentFixture<MiningAreaDetailsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MiningAreaDetailsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MiningAreaDetailsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
