import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Recent } from './recent';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
describe('Recent', () => {
  let component: Recent;
  let fixture: ComponentFixture<Recent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Recent],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(Recent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
