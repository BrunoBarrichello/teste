import { Component } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { TokenService, validaFormulario } from 'angular-tidsoftware';
import { ToastrService } from 'ngx-toastr';
import { NgxSpinnerService } from 'ngx-spinner';
import { Router } from '@angular/router';
import { UsuarioService } from '../../services/usuario.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  public loginForm: FormGroup = new FormGroup({
    identificacao: new FormControl('', [Validators.required]),
    senha: new FormControl('', [Validators.required])
  });

  constructor(
    private toastService: ToastrService,
    private tokenService: TokenService,
    private ngxSpinnerService: NgxSpinnerService,
    private usuariosService: UsuarioService,
    private router: Router) {
  }

  ngOnInit(): void {
    if (this.tokenService.token()) {
      this.router.navigate(['/ListaSolicitacaoParaLiberacao']);
    }
  }


  async login() {
    if (!validaFormulario(this.loginForm)) {
      this.toastService.error('Preencha os dados!');
      return;
    }

    this.ngxSpinnerService.show("login");

    const dadosLogin = this.loginForm.getRawValue() as {
      identificacao: string;
      senha: string;
    };

    const loginResponse = await this.usuariosService.Login(dadosLogin.identificacao, dadosLogin.senha);
    if (!loginResponse.sucesso) {
      this.toastService.error(loginResponse.mensagem);
      this.ngxSpinnerService.hide("login");
      return;
    }

    this.toastService.success('Login efetuado com sucesso');
    this.ngxSpinnerService.hide("login");
    this.router.navigate(['/ListarOrcamentos']);
  }
}
