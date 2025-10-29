import { HttpRequestTid, PaginacaoRequest, PaginacaoResponse } from "angular-tidsoftware";
import { APIResponse } from "../types/response/APIResponse";
import { UsuariosTIDSCIResponse } from "../types/response/UsuariosTIDSCIListResponse";
import { Injectable } from "@angular/core";

@Injectable({ providedIn: "root" })
export class UsuariosTIDSCIService {
  constructor(private http: HttpRequestTid) { }

  public getSelectListUsuariosTIDSCI(paginacaoRequest: PaginacaoRequest): Promise<APIResponse<PaginacaoResponse<UsuariosTIDSCIResponse>>> {
    return this.http.post<PaginacaoResponse<UsuariosTIDSCIResponse>>(`/api/UsuariosTIDSCI/GetSelectList`, paginacaoRequest);
  }

  public getUsuariosTIDSCI(idUsuariosTIDSCI: number): Promise<APIResponse<UsuariosTIDSCIResponse>> {
    return this.http.get<UsuariosTIDSCIResponse>(`/api/UsuariosTIDSCI/GetSelectListItem/` + idUsuariosTIDSCI);
  }
}
