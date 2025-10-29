import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SelecionaUsuariosTIDSCIComponent } from './seleciona-usuarios-tidsci.component';

describe('SelecionaUsuariosTIDSCIComponent', () => {
  let component: SelecionaUsuariosTIDSCIComponent;
  let fixture: ComponentFixture<SelecionaUsuariosTIDSCIComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [SelecionaUsuariosTIDSCIComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(SelecionaUsuariosTIDSCIComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
