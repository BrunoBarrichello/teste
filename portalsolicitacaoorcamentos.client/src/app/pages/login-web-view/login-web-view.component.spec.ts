import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LoginWebViewComponent } from './login-web-view.component';

describe('LoginWebViewComponent', () => {
  let component: LoginWebViewComponent;
  let fixture: ComponentFixture<LoginWebViewComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [LoginWebViewComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(LoginWebViewComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
