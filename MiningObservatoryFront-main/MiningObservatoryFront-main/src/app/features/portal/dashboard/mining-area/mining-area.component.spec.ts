import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MiningAreaComponent } from './mining-area.component';

describe('MiningAreaComponent', () => {
  let component: MiningAreaComponent;
  let fixture: ComponentFixture<MiningAreaComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MiningAreaComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MiningAreaComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
