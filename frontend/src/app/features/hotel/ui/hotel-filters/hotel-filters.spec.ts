import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HotelFilters } from './hotel-filters';

describe('HotelFilters', () => {
  let component: HotelFilters;
  let fixture: ComponentFixture<HotelFilters>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HotelFilters],
    }).compileComponents();

    fixture = TestBed.createComponent(HotelFilters);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
