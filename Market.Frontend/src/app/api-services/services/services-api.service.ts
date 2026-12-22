import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  ListServicesRequest,
  ListServicesResponse,
  SaveServiceCommand,
} from './services-api.model';

@Injectable({
  providedIn: 'root',
})
export class ServicesApiService {
  private readonly baseUrl = `${environment.apiUrl}/Services`;
  private http = inject(HttpClient);

  list(request: ListServicesRequest): Observable<ListServicesResponse> {
    const params = buildHttpParams(request as any);
    return this.http.get<ListServicesResponse>(this.baseUrl, { params });
  }

  create(command: SaveServiceCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, command);
  }

  update(id: number, command: SaveServiceCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, command);
  }
  

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}