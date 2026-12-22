import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export class ListServicesRequest extends BasePagedQuery {
  search?: string | null;
  serviceCategoryId?: number | null;
}

export interface ServiceDto {
  id: number;
  name: string;
  description: string | null;
  durationMinutes: number;
  price: number;
  serviceCategoryId: number;
  serviceCategoryName: string;
  isEnabled: boolean;
}

export type ListServicesResponse = PageResult<ServiceDto>;

// Used for both create and update, the fields are the same
export interface SaveServiceCommand {
  name: string;
  description: string | null;
  durationMinutes: number;
  price: number;
  serviceCategoryId: number;
  isEnabled: boolean;
}