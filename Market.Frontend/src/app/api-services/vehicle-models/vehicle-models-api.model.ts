import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export class ListVehicleModelsRequest extends BasePagedQuery {
  search?: string | null;
  vehicleMakeId?: number | null;
}

export interface VehicleModelDto {
  id: number;
  name: string;
  vehicleMakeId: number;
  vehicleMakeName: string;
}

export type ListVehicleModelsResponse = PageResult<VehicleModelDto>;

// Used for both create and update, the fields are the same
export interface SaveVehicleModelCommand {
  name: string;
  vehicleMakeId: number;
}