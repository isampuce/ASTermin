import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  ListServiceCategoriesRequest,
  ListServiceCategoriesResponse,
  SaveServiceCategoryCommand,
  ServiceCategoryDto,
} from './service-categories-api.model';

@Injectable({
  providedIn: 'root',
})
export class ServiceCategoriesApiService {
  private readonly baseUrl = `${environment.apiUrl}/ServiceCategories`;
  private http = inject(HttpClient);

  list(request: ListServiceCategoriesRequest): Observable<ListServiceCategoriesResponse> {
    const params = buildHttpParams(request as any);
    return this.http.get<ListServiceCategoriesResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<ServiceCategoryDto> {
    return this.http.get<ServiceCategoryDto>(`${this.baseUrl}/${id}`);
  }

  create(command: SaveServiceCategoryCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, command);
  }

  update(id: number, command: SaveServiceCategoryCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, command);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}