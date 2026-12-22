import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export class ListVehiclesRequest extends BasePagedQuery {
  search?: string | null;
}

export interface VehicleDto {
  id: number;
  vehicleMakeId: number;
  vehicleMakeName: string;
  vehicleModelId: number;
  vehicleModelName: string;
  year: number;
  licensePlate: string;
}

export type ListVehiclesResponse = PageResult<VehicleDto>;

// Used for both create and update, the fields are the same
export interface SaveVehicleCommand {
  vehicleModelId: number;
  year: number;
  licensePlate: string;
}