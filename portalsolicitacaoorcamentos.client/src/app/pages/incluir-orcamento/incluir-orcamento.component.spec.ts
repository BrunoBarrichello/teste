import { ComponentFixture, TestBed } from '@angular/core/testing';

import { IncluirOrcamentoComponent } from './incluir-orcamento.component';

describe('IncluirOrcamentoComponent', () => {
  let component: IncluirOrcamentoComponent;
  let fixture: ComponentFixture<IncluirOrcamentoComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [IncluirOrcamentoComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(IncluirOrcamentoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
