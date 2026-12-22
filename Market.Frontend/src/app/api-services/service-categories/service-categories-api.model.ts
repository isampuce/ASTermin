import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export class ListServiceCategoriesRequest extends BasePagedQuery {
  search?: string | null;
  onlyEnabled?: boolean | null;
}

export interface ServiceCategoryDto {
  id: number;
  name: string;
  isEnabled: boolean;
}

export type ListServiceCategoriesResponse = PageResult<ServiceCategoryDto>;

// Used for both create and update, the fields are the same
export interface SaveServiceCategoryCommand {
  name: string;
  isEnabled: boolean;
}