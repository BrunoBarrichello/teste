import { Routes } from "@angular/router";
import { LoginComponent } from "./pages/login/login.component";
import { RotaPrincipalComponent } from "./pages/rota-principal/rota-principal.component";
import { MenuComponent } from "./pages/menu/menu.component";
import { authGuard } from './guards/auth.guard';
import { TrocaEmpresaComponent } from "./pages/troca-empresa/troca-empresa.component";
import { LoginWebViewComponent } from "./pages/login-web-view/login-web-view.component";
import { ListarOrcamentosComponent } from "./pages/listar-orcamentos/listar-orcamentos.component";
import { IncluirOrcamentoComponent } from "./pages/incluir-orcamento/incluir-orcamento.component";

export const AppRoutes: Routes = [
  { path: "", component: LoginComponent },
  { path: "ListarOrcamentos", component: ListarOrcamentosComponent },
  // { path: "Menu", component: MenuComponent, canActivate: [authGuard] },
  // { path: "SelecionaEmpresa", component: TrocaEmpresaComponent, data: { trocaEmpresa: false } },
  {
    path: '',
    component: RotaPrincipalComponent,
    children: [
      { path: "Menu", component: MenuComponent, canActivate: [authGuard] },
      // { path: "TrocaEmpresa", component: TrocaEmpresaComponent, canActivate: [authGuard], data: { trocaEmpresa: true } },
      { path: "LoginWebView", component: LoginWebViewComponent },
      { path: "ListarOrcamentos", component: ListarOrcamentosComponent },
      { path: "IncluirOrcamento", component: IncluirOrcamentoComponent },
      { path: '**', redirectTo: 'Menu' }
    ]
  }
]
