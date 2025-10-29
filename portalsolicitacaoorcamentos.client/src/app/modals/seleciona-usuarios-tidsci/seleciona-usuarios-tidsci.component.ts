  import { Component, OnInit, ViewChild } from '@angular/core';
import { UsuariosTIDSCIResponse } from '../../types/response/UsuariosTIDSCIListResponse';
import { MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { NgxSpinnerService } from 'ngx-spinner';
import { UsuariosTIDSCIService } from '../../services/usuariosTIDSCI.service';
import { MatMultiSort, MatMultiSortTableDataSource } from 'ngx-mat-multi-sort';
import { TableTIDData, criaPaginacaoRequest, trataPaginacaoResponse } from 'angular-tidsoftware';

@Component({
  selector: 'app-seleciona-usuarios-tidsci',
  templateUrl: './seleciona-usuarios-tidsci.component.html',
  styleUrl: './seleciona-usuarios-tidsci.component.css'
})
export class SelecionaUsuariosTIDSCIComponent implements OnInit {

  @ViewChild(MatMultiSort, { static: false }) sort?: MatMultiSort;

  public usuarioSelecionado?: UsuariosTIDSCIResponse;
  public tabelaUsuarios: TableTIDData<UsuariosTIDSCIResponse> = new TableTIDData<UsuariosTIDSCIResponse>([
    { id: "idUsuario", name: "Código Tabela", type: "int" },
    { id: "nomeUsuario", name: "Nome Tabela", type: "string" },
  ]);

  constructor(
    private matDialogRef: MatDialogRef<UsuariosTIDSCIResponse>,
    private toastrService: ToastrService,
    private ngxSpinnerService: NgxSpinnerService,
    private usuariosTIDSCIService: UsuariosTIDSCIService
  ) {
    matDialogRef.addPanelClass("modal-md");
  }

  ngOnInit(): void {
    this.tabelaUsuarios.nextObservable.subscribe(async () => await this.pegaTabelasUsuarios());
    this.tabelaUsuarios.sortObservable.subscribe(async () => await this.pegaTabelasUsuarios());
    this.tabelaUsuarios.previousObservable.subscribe(async () => await this.pegaTabelasUsuarios());
    this.tabelaUsuarios.sizeObservable.subscribe(async () => await this.pegaTabelasUsuarios());

    setTimeout(async () => {
      await this.inicializaTabelaUsuarios();
    }, 0);
  }


  async inicializaTabelaUsuarios() {
    if (!this.sort)
      return;

    this.tabelaUsuarios.pageSize = 25;
    this.tabelaUsuarios.dataSource = new MatMultiSortTableDataSource(this.sort, false);
    await this.pegaTabelasUsuarios();
  }

  async pegaTabelasUsuarios() {
    try {
      this.ngxSpinnerService.show("tabelaUsuariosLoad");
      const listPaginadaResponse = await this.usuariosTIDSCIService.getSelectListUsuariosTIDSCI(criaPaginacaoRequest(this.tabelaUsuarios));
      if (!listPaginadaResponse.sucesso || !listPaginadaResponse.retorno) {
        this.toastrService.error(listPaginadaResponse.mensagem);
        return;
      }

      trataPaginacaoResponse(this.tabelaUsuarios, listPaginadaResponse.retorno);
    } finally {
      this.ngxSpinnerService.hide("tabelaUsuariosLoad");
    }
  }

}
