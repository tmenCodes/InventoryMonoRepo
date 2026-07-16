import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Homegraph } from './homegraph';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideRouter } from '@angular/router';
describe('Homegraph', () => {
  let component: Homegraph;
  let fixture: ComponentFixture<Homegraph>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Homegraph],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(Homegraph);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
