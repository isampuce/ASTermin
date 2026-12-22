import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  ListVehicleModelsRequest,
  ListVehicleModelsResponse,
  SaveVehicleModelCommand,
} from './vehicle-models-api.model';

@Injectable({
  providedIn: 'root',
})
export class VehicleModelsApiService {
  private readonly baseUrl = `${environment.apiUrl}/VehicleModels`;
  private http = inject(HttpClient);

  list(request: ListVehicleModelsRequest): Observable<ListVehicleModelsResponse> {
    const params = buildHttpParams(request as any);
    return this.http.get<ListVehicleModelsResponse>(this.baseUrl, { params });
  }

  create(command: SaveVehicleModelCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, command);
  }

  update(id: number, command: SaveVehicleModelCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, command);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}