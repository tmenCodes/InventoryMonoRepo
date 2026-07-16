import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateItems } from './create-items';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';

describe('CreateItems', () => {
  let component: CreateItems;
  let fixture: ComponentFixture<CreateItems>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreateItems],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(CreateItems);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
