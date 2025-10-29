import { Component, Input, OnInit, ViewChild } from '@angular/core';
import { AlertService, TableTIDData, TokenService, criaPaginacaoRequest, trataPaginacaoResponse } from 'angular-tidsoftware';
import { MatMultiSort, MatMultiSortTableDataSource } from 'ngx-mat-multi-sort';
import { NgxSpinnerService } from 'ngx-spinner';
import { OrcamentoService } from '../../services/orcamento.service';
import { ToastrService } from 'ngx-toastr';
import { faEye, faEllipsisV, faPlus } from '@fortawesome/free-solid-svg-icons';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { UsuarioResponse } from '../../types/response/UsuarioResponse';
import { OrcamentoResponse } from '../../types/response/OrcamentoResponse';

import { IncluirOrcamentoComponent } from '../../pages/incluir-orcamento/incluir-orcamento.component';
import { ListarOrcamentosResponse } from '../../types/services/orcamentos/listarOrcamentosResponse';

@Component({
  selector: 'app-tabela-orcamentos',
  templateUrl: './tabela-orcamentos.component.html',
  styleUrl: './tabela-orcamentos.component.css'
})
export class TabelaOrcamentosComponent implements OnInit {

  faEye = faEye;
  faPlus = faPlus;
  faEllipsisV = faEllipsisV;
  dadosToken: any | null = null;

  @Input() exibirColunaAcoes: boolean = true;

  tabelaOrcamentos: TableTIDData<ListarOrcamentosResponse> = new TableTIDData<ListarOrcamentosResponse>([
    { id: 'nroOrcamento', name: 'Orçamento', type: 'int' },
    { id: 'quantidadeVezesRepetirProjeto', name: 'Quantidade de Repetições Projeto', type: 'int' },

    { id: 'observacao', name: 'Observação', type: 'string' },
    { id: 'projetoParcialOuTotal', name: 'Projeto Parcial ou Total', type: 'string' },

    { id: "acoes", name: "Ações", type: "string" }
  ]);

  @ViewChild(MatMultiSort, { static: false }) sort?: MatMultiSort;

  constructor(
    private tokenService: TokenService<UsuarioResponse>,
    private orcamentoViagemService: OrcamentoService,
    private spinner: NgxSpinnerService,
    private toastr: ToastrService,
    private alert: AlertService,
    private dialog: MatDialog,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.tabelaOrcamentos.previousObservable.subscribe(() => this.carregarOrcamento());
    this.tabelaOrcamentos.nextObservable.subscribe(() => this.carregarOrcamento());
    this.tabelaOrcamentos.sortObservable.subscribe(() => this.carregarOrcamento());
    this.tabelaOrcamentos.sizeObservable.subscribe(() => this.carregarOrcamento());
    this.dadosToken = this.tokenService.pegarDadosToken();

    setTimeout(() => this.inicializaTabela(), 0);
  }

  async inicializaTabela() {

    if (!this.sort) {
      return;
    }

    this.tabelaOrcamentos.pageSize = 25;
    this.tabelaOrcamentos.dataSource = new MatMultiSortTableDataSource(this.sort, false);
    await this.carregarOrcamento();
  }

  async carregarOrcamento() {
    this.spinner.show("despesas");
    try {
      const request = criaPaginacaoRequest(this.tabelaOrcamentos);
      request.filtros = request.filtros || [];

      const response = await this.orcamentoViagemService.getListOrcamentos(request);
      if (!response.sucesso) {
        this.toastr.error(response.mensagem);
        return
      }

      trataPaginacaoResponse(this.tabelaOrcamentos, response.retorno);

    } catch (err) {
      this.toastr.error('Erro ao carregar despesas.');
      console.error(err);
    } finally {
      this.spinner.hide("despesas");
    }
  }

  Incluir() {
    this.router.navigate(['/IncluirOrcamento'])
  }

  visualizarOrcamento(row: ListarOrcamentosResponse) {

  }
}
