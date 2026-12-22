import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  ListVehicleMakesRequest,
  ListVehicleMakesResponse,
  SaveVehicleMakeCommand,
} from './vehicle-makes-api.model';

@Injectable({
  providedIn: 'root',
})
export class VehicleMakesApiService {
  private readonly baseUrl = `${environment.apiUrl}/VehicleMakes`;
  private http = inject(HttpClient);

  list(request: ListVehicleMakesRequest): Observable<ListVehicleMakesResponse> {
    const params = buildHttpParams(request as any);
    return this.http.get<ListVehicleMakesResponse>(this.baseUrl, { params });
  }

  create(command: SaveVehicleMakeCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, command);
  }

  update(id: number, command: SaveVehicleMakeCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, command);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}