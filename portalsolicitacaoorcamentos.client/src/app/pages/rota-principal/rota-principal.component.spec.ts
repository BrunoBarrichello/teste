import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RotaPrincipalComponent } from './rota-principal.component';

describe('RotaPrincipalComponent', () => {
  let component: RotaPrincipalComponent;
  let fixture: ComponentFixture<RotaPrincipalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [RotaPrincipalComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(RotaPrincipalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
