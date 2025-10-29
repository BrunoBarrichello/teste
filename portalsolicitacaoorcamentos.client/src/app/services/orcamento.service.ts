import { Injectable } from "@angular/core";
import { HttpRequestTid, PaginacaoRequest, PaginacaoResponse } from "angular-tidsoftware";
import { APIResponse } from "../types/response/APIResponse";
import { ListarOrcamentosResponse } from "../types/services/orcamentos/listarOrcamentosResponse";

@Injectable({ providedIn: "root" })
export class OrcamentoService {
  constructor(private http: HttpRequestTid) { }

  public getListOrcamentos(request: PaginacaoRequest): Promise<APIResponse<PaginacaoResponse<ListarOrcamentosResponse>>> {
    return this.http.post<PaginacaoResponse<ListarOrcamentosResponse>>(`/api/Orcamentos/GetListOrcamentos`, request);
  }
}