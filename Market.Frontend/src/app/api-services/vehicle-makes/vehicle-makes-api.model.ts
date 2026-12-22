import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export class ListVehicleMakesRequest extends BasePagedQuery {
  search?: string | null;
}

export interface VehicleMakeDto {
  id: number;
  name: string;
}

export type ListVehicleMakesResponse = PageResult<VehicleMakeDto>;

// Used for both create and update, the fields are the same
export interface SaveVehicleMakeCommand {
  name: string;
}