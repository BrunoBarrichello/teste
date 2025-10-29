import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TrocaEmpresaComponent } from './troca-empresa.component';

describe('TrocaEmpresaComponent', () => {
  let component: TrocaEmpresaComponent;
  let fixture: ComponentFixture<TrocaEmpresaComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [TrocaEmpresaComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(TrocaEmpresaComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
