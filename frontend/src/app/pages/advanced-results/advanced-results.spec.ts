import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AdvancedResults } from './advanced-results';

describe('AdvancedResults', () => {
  let component: AdvancedResults;
  let fixture: ComponentFixture<AdvancedResults>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdvancedResults],
    }).compileComponents();

    fixture = TestBed.createComponent(AdvancedResults);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
