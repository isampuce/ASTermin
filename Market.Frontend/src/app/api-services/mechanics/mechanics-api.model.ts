import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export class ListMechanicsRequest extends BasePagedQuery {
  search?: string | null;
}

export interface MechanicWorkingHour {
  // 0 = Sunday, 1 = Monday, ... 6 = Saturday (same as DayOfWeek in C#)
  dayOfWeek: number;
  startTime: string;
  endTime: string;
}

export interface MechanicDto {
  id: number;
  firstname: string;
  lastname: string;
  email: string;
  phone: string | null;
  specialization: string | null;
  isActive: boolean;
  workingHours: MechanicWorkingHour[];
}

export type ListMechanicsResponse = PageResult<MechanicDto>;

export interface CreateMechanicCommand {
  firstname: string;
  lastname: string;
  email: string;
  password: string;
  phone: string | null;
  specialization: string | null;
  workingHours: MechanicWorkingHour[];
}

export interface UpdateMechanicCommand {
  firstname: string;
  lastname: string;
  phone: string | null;
  specialization: string | null;
  isActive: boolean;
  workingHours: MechanicWorkingHour[];
}