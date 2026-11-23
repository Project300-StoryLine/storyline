import { TestBed } from '@angular/core/testing';

import { GdeltService } from './gdelt';

describe('GdeltService', () => {
  let service: GdeltService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(GdeltService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
