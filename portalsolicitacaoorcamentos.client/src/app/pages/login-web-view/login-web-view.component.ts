import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { TokenService } from 'angular-tidsoftware';

@Component({
  selector: 'app-login-web-view',
  templateUrl: './login-web-view.component.html',
  styleUrl: './login-web-view.component.css'
})
export class LoginWebViewComponent implements OnInit {
  constructor(
    private route: ActivatedRoute,
    private tokenService: TokenService,
    private router: Router
  ) { }

  ngOnInit(): void {
    // this.route.queryParams.subscribe(params => {
    //   const token = params['token'] || '';
    //   this.tokenService.definirToken(token);
    //   console.log('Token recebido:', this.tokenService.token());
    //   this.router.navigate(['/ListaSolicitacaoParaLiberacao']);
    // });
  }
}
