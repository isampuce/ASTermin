import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { WorkshopSettingsDto } from './workshop-settings-api.model';

@Injectable({
  providedIn: 'root',
})
export class WorkshopSettingsApiService {
  private readonly baseUrl = `${environment.apiUrl}/WorkshopSettings`;
  private http = inject(HttpClient);

  get(): Observable<WorkshopSettingsDto> {
    return this.http.get<WorkshopSettingsDto>(this.baseUrl);
  }

  update(settings: WorkshopSettingsDto): Observable<void> {
    return this.http.put<void>(this.baseUrl, settings);
  }
}