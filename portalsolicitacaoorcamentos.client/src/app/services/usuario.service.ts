import { Injectable } from "@angular/core";
import { BehaviorSubject } from 'rxjs';
import { UsuarioResponse } from "../types/response/UsuarioResponse";
import { HttpRequestTid, TokenService } from "angular-tidsoftware";
import { Router } from "@angular/router";
import { APIResponse } from "../types/response/APIResponse";

@Injectable({ providedIn: "root" })
export class UsuarioService {


  constructor(private http: HttpRequestTid, private tokenService: TokenService, private router: Router) { }

  async Login(Identificacao: string, senha: string): Promise<APIResponse> {
    const loginResult = await this.http.post<UsuarioResponse>("/api/Login/Authenticate", { Identificacao, senha });

    if (loginResult.sucesso && loginResult.retorno) {
      this.tokenService.definirToken(loginResult.retorno.token);
    }

    return loginResult;
  }

  async LoginEmpresa(codigoEmpresa: number): Promise<APIResponse> {
    const loginResult = await this.http.post<UsuarioResponse>("/api/Login/SelectEmpresa", { codigoEmpresa });

    if (loginResult.sucesso && loginResult.retorno) {
      this.tokenService.definirToken(loginResult.retorno.token);
    }

    return loginResult;
  }

  async VerificaSigla(sigla: string): Promise<APIResponse> {
    return this.http.get(`/api/Login/VerificaSigla/${sigla}`);
  }

  logout() {
    this.tokenService.definirToken("");
    this.router.navigate(['']);
  }
}
