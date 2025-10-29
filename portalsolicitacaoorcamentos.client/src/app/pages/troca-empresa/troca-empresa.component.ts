import { Component, OnInit, ViewChild } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { MatMultiSort, MatMultiSortTableDataSource } from 'ngx-mat-multi-sort';
import { ToastrService } from 'ngx-toastr';
import { NgxSpinnerService } from 'ngx-spinner';
import { TableTIDData } from 'angular-tidsoftware';
import { EmpresasListResponse } from '../../types/response/EmpresasListResponse';
import { EmpresasService } from '../../services/empresas.service';
import { UsuarioService } from '../../services/usuario.service';
import { faSignOutAlt } from '@fortawesome/free-solid-svg-icons';

@Component({
  selector: 'app-troca-empresa',
  templateUrl: './troca-empresa.component.html',
  styleUrl: './troca-empresa.component.css'
})
export class TrocaEmpresaComponent implements OnInit {

  faSignOutAlt = faSignOutAlt;
  empresaSelecionada?: EmpresasListResponse;
  mostraBotaoSair: boolean = false;

  @ViewChild(MatMultiSort) sort?: MatMultiSort;
  tabelaEmpresas: TableTIDData<EmpresasListResponse> = new TableTIDData<EmpresasListResponse>([
    { id: 'codigoEmpresa', name: 'Código', type: "int" },
    { id: 'nomeEmpresa', name: 'Nome', type: "string" }
  ]);

  constructor(
    private router: Router,
    private route: ActivatedRoute,
    private usuariosService: UsuarioService,
    private empresasService: EmpresasService,
    private toastrService: ToastrService,
    private ngxSpinnerService: NgxSpinnerService
  ) {
    this.route.data.subscribe(dadosRota => {
      if (!dadosRota["trocaEmpresa"]) {
        this.mostraBotaoSair = true;
      }
    });
  }

  ngOnInit() {
    setTimeout(async () => {
      await this.inicializaTabelaEmpresas();
    });
  }

  async inicializaTabelaEmpresas() {
    if (!this.sort)
      return;

    this.tabelaEmpresas.dataSource = new MatMultiSortTableDataSource(this.sort, true);
    await this.carregarEmpresas();
  }

  async carregarEmpresas() {
    this.ngxSpinnerService.show("trocaEmpresa");
    const response = await this.empresasService.GetList();
    if (!response.sucesso || !response.retorno) {
      this.ngxSpinnerService.hide("trocaEmpresa");
      this.toastrService.error(response.mensagem ?? "Erro ao carregar empresas");
      return;
    }

    this.tabelaEmpresas.data = response.retorno;
    this.ngxSpinnerService.hide("trocaEmpresa");
  }

  sair() {
    this.usuariosService.logout();
  }

  async selecionarEmpresa() {
    if (!this.empresaSelecionada) {
      this.toastrService.warning("Selecione uma empresa!");
      return;
    }

    this.ngxSpinnerService.show("trocaEmpresa");
    const response = await this.usuariosService.LoginEmpresa(this.empresaSelecionada.codigoEmpresa);
    if (!response.sucesso || !response.retorno) {
      this.ngxSpinnerService.hide("trocaEmpresa");
      this.toastrService.error(response.mensagem ?? "Erro ao selecionar empresa");
      return;
    }

    this.ngxSpinnerService.hide("trocaEmpresa");
    this.toastrService.success("Empresa selecionada com sucesso!");
    this.router.navigate(['/ListaSolicitacaoParaLiberacao']);
  }
}
