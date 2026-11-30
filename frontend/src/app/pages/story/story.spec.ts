import { ComponentFixture, TestBed } from '@angular/core/testing';

import { StoryPage } from './story';

describe('StoryPage', () => {
  let component: StoryPage;
  let fixture: ComponentFixture<StoryPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StoryPage],
    }).compileComponents();

    fixture = TestBed.createComponent(StoryPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
