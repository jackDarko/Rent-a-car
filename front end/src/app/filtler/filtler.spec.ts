import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Filtler } from './filtler';

describe('Filtler', () => {
  let component: Filtler;
  let fixture: ComponentFixture<Filtler>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Filtler]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Filtler);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
