import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CreateMechanicCommand,
  ListMechanicsRequest,
  ListMechanicsResponse,
  UpdateMechanicCommand,
} from './mechanics-api.model';

@Injectable({
  providedIn: 'root',
})
export class MechanicsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Mechanics`;
  private http = inject(HttpClient);

  list(request: ListMechanicsRequest): Observable<ListMechanicsResponse> {
    const params = buildHttpParams(request as any);
    return this.http.get<ListMechanicsResponse>(this.baseUrl, { params });
  }

  create(command: CreateMechanicCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, command);
  }

  update(id: number, command: UpdateMechanicCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, command);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}