import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TabelaOrcamentosComponent } from './tabela-orcamentos.component';

describe('TabelaOrcamentosComponent', () => {
  let component: TabelaOrcamentosComponent;
  let fixture: ComponentFixture<TabelaOrcamentosComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [TabelaOrcamentosComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(TabelaOrcamentosComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
