import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HotelMain } from './hotel-main';

describe('HotelMain', () => {
  let component: HotelMain;
  let fixture: ComponentFixture<HotelMain>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HotelMain],
    }).compileComponents();

    fixture = TestBed.createComponent(HotelMain);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
