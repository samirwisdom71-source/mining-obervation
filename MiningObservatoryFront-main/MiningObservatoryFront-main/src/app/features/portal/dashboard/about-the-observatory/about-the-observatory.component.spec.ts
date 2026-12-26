import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AboutTheObservatoryComponent } from './about-the-observatory.component';

describe('AboutTheObservatoryComponent', () => {
  let component: AboutTheObservatoryComponent;
  let fixture: ComponentFixture<AboutTheObservatoryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AboutTheObservatoryComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AboutTheObservatoryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
