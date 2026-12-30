import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// Same values as ReservationStatusType in C#
export enum ReservationStatusType {
  AwaitingPayment = 1,
  Pending = 2,
  Confirmed = 3,
  Rejected = 4,
  Cancelled = 5,
  InProgress = 6,
  Completed = 7,
  PickedUp = 8,
}

export class ListReservationsRequest extends BasePagedQuery {
  status?: ReservationStatusType | null;
}

export interface ReservationDto {
  id: number;
  referenceNumber: string;
  startsAtUtc: string;
  endsAtUtc: string;
  status: ReservationStatusType;
  vehicleName: string;
  licensePlate: string;
  mechanicName: string;
  services: string[];
  totalAmount: number;
  depositAmount: number;
  paidAmount: number | null;
  paidCurrencySymbol: string | null;
  imageUrls: string[];
}

export type ListReservationsResponse = PageResult<ReservationDto>;

export interface ReservationMechanicDto {
  id: number;
  name: string;
  specialization: string | null;
}

export interface ReservationOptionsDto {
  depositPercent: number;
  refundDeadlineHours: number;
  mechanics: ReservationMechanicDto[];
}
export interface ListAvailableSlotsRequest {
  mechanicId: number;
  serviceIds: number[];
  fromDate: string;
}

export interface AvailableDayDto {
  date: string;
  slots: string[];
}

export interface CreateReservationCommand {
  vehicleId: number;
  mechanicId: number;
  serviceIds: number[];
  // Local date (yyyy-MM-dd) and time (HH:mm) in the workshop
  date: string;
  startTime: string;
  problemDescription: string | null;
}

export interface StartPaymentResponse {
  url: string;
}

export interface ConfirmPaymentResponse {
  isPaid: boolean;
  referenceNumber: string;
}