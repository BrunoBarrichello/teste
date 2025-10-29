// auth.service.ts
import { Injectable } from '@angular/core';
import { HttpRequestTid } from 'angular-tidsoftware';
import { catchError, map, of } from 'rxjs';
import { APIResponse } from '../types/response/APIResponse';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  constructor(private http: HttpRequestTid) { }

  async validateToken(): Promise<APIResponse> {
    return await this.http.get('/api/Login/ValidateToken');
  }
}
