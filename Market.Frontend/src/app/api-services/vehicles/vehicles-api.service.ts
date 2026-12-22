import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  ListVehiclesRequest,
  ListVehiclesResponse,
  SaveVehicleCommand,
} from './vehicles-api.model';

@Injectable({
  providedIn: 'root',
})
export class VehiclesApiService {
  private readonly baseUrl = `${environment.apiUrl}/Vehicles`;
  private http = inject(HttpClient);

  list(request: ListVehiclesRequest): Observable<ListVehiclesResponse> {
    const params = buildHttpParams(request as any);
    return this.http.get<ListVehiclesResponse>(this.baseUrl, { params });
  }

  create(command: SaveVehicleCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, command);
  }

  update(id: number, command: SaveVehicleCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, command);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}