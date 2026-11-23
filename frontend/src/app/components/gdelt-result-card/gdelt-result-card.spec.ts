import { ComponentFixture, TestBed } from '@angular/core/testing';

import { GdeltResultCard } from './gdelt-result-card';

describe('GdeltResultCard', () => {
  let component: GdeltResultCard;
  let fixture: ComponentFixture<GdeltResultCard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GdeltResultCard],
    }).compileComponents();

    fixture = TestBed.createComponent(GdeltResultCard);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
