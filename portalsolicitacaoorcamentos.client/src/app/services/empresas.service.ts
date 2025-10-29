import { Injectable } from '@angular/core';
import { APIResponse, HttpRequestTid } from 'angular-tidsoftware';
import { EmpresasListResponse } from '../types/response/EmpresasListResponse';

@Injectable({
  providedIn: 'root'
})
export class EmpresasService {

  constructor(private http: HttpRequestTid) { }

  public GetList(): Promise<APIResponse<EmpresasListResponse[]>> {
    return this.http.get('/api/Empresas/GetList');
  }
}
