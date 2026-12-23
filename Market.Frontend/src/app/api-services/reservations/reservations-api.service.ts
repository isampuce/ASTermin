import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
    AvailableDayDto,
  CreateReservationCommand,
  ListAvailableSlotsRequest,
  ListReservationsRequest,
  ListReservationsResponse,
  ReservationOptionsDto,
} from './reservations-api.model';

@Injectable({
  providedIn: 'root',
})
export class ReservationsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Reservations`;
  private http = inject(HttpClient);

  list(request: ListReservationsRequest): Observable<ListReservationsResponse> {
    const params = buildHttpParams(request as any);
    return this.http.get<ListReservationsResponse>(this.baseUrl, { params });
  }

  getOptions(): Observable<ReservationOptionsDto> {
    return this.http.get<ReservationOptionsDto>(`${this.baseUrl}/options`);
  }

  listAvailableSlots(request: ListAvailableSlotsRequest): Observable<AvailableDayDto[]> {
    const params = buildHttpParams(request);
    return this.http.get<AvailableDayDto[]>(`${this.baseUrl}/available-slots`, { params });
  }

  create(command: CreateReservationCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, command);
  }
  
  uploadImage(id: number, file: File): Observable<CreatedResponse> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<CreatedResponse>(`${this.baseUrl}/${id}/images`, formData);
  }
}