import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HemeGraph } from './heme-graph';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideRouter } from '@angular/router';

describe('HemeGraph', () => {
  let component: HemeGraph;
  let fixture: ComponentFixture<HemeGraph>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HemeGraph],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(HemeGraph);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
