import { AfterViewInit, Component, Input, OnDestroy, OnInit, ViewChild, ElementRef } from '@angular/core';
import { NavigationEnd, Router } from '@angular/router';
import { TokenService } from 'angular-tidsoftware';
import { NavMenuComponent } from '../nav-menu/nav-menu.component';
import { UsuarioService } from '../../services/usuario.service';
import { faSignOut, faUser, faExchange } from '@fortawesome/free-solid-svg-icons';
import { UsuarioResponse } from '../../types/response/UsuarioResponse';
import { Dropdown } from 'flowbite';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css']
})
export class HeaderComponent implements AfterViewInit, OnInit {
  @ViewChild('userMenuButton', { static: false }) userMenuButton!: ElementRef;
  @ViewChild('userDropdown', { static: false }) userDropdown!: ElementRef;
  public nomeUsuario: string = "";

  faSignOut = faSignOut;
  faUser = faUser;
  faExchange = faExchange;

  constructor(
    public router: Router,
    private usuarioService: UsuarioService,
    public tokenService: TokenService<UsuarioResponse>) {
  }
  
  ngAfterViewInit(): void {
    if (this.userMenuButton && this.userDropdown) {
      new Dropdown(
        this.userDropdown.nativeElement,
        this.userMenuButton.nativeElement,
        {
          placement: 'bottom',
          triggerType: 'click',
        }
      );
    }
  }

  teste() {
    console.log('a');
  }

  ngOnInit(): void {
  }

  logout() {
    this.usuarioService.logout();
  }
}
