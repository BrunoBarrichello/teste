import { CanActivateFn } from '@angular/router';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { TokenService } from 'angular-tidsoftware';
import { UsuarioResponse } from '../types/response/UsuarioResponse';

export const authGuard: CanActivateFn = async (): Promise<boolean> => {

  const authService = inject(AuthService);
  const router = inject(Router);
  const tokenService = inject(TokenService<UsuarioResponse>);

  const token = tokenService.pegarDadosToken();
  if (!token) {
    router.navigate(['']);
    return false;
  }

  const validationReturn = await authService.validateToken();
  if (!validationReturn || !validationReturn.sucesso) {
    router.navigate(['']);
    return false;
  }

  if (!token.CodigoEmpresa) {
    router.navigate(['/ListarOrcamentos']);
    return false;
  }

  return true;
};
