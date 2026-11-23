import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ToneBadge } from './tone-badge';

describe('ToneBadge', () => {
  let component: ToneBadge;
  let fixture: ComponentFixture<ToneBadge>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ToneBadge],
    }).compileComponents();

    fixture = TestBed.createComponent(ToneBadge);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
