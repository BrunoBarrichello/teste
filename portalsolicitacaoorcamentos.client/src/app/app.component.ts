import { Component, ViewChild, effect } from '@angular/core';
import { NavMenuComponent } from './components/nav-menu/nav-menu.component';
import { TokenService } from 'angular-tidsoftware';
import { UsuarioResponse } from './types/response/UsuarioResponse';
import { TokenSyncService } from './services/TokenSyncService';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  @ViewChild("navMenu") navMenu?: NavMenuComponent;

  mostraMenu: boolean = false;

  constructor(public tokenService: TokenService<UsuarioResponse>, private tokenSyncService: TokenSyncService) { }

  effectToken = effect(() => {
    if (this.tokenService.token()) {
      const dadosToken = this.tokenService.pegarDadosToken();
      this.mostraMenu = !!dadosToken;
    } else {
      this.mostraMenu = false;
    }
  });
}