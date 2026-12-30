import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { ReservationsApiService } from '../../../api-services/reservations/reservations-api.service';
import {
  ListReservationsRequest,
  ReservationDto,
  ReservationStatusType,
} from '../../../api-services/reservations/reservations-api.model';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../core/services/toaster.service';

/** Reservations of the signed-in client (/client/reservations). */
@Component({
  selector: 'app-client-reservations',
  standalone: false,
  templateUrl: './client-reservations.component.html',
  styleUrl: './client-reservations.component.scss',
})
export class ClientReservationsComponent
  extends BaseListPagedComponent<ReservationDto, ListReservationsRequest>
  implements OnInit
{
  private api = inject(ReservationsApiService);
  private translate = inject(TranslateService);
    private toaster = inject(ToasterService);

  isPaying = false;

  displayedColumns = ['startsAt', 'vehicle', 'services', 'mechanic', 'amount', 'status'];

  // Numeric values of the enum, used by the status filter
  readonly statuses = Object.values(ReservationStatusType).filter((x) => typeof x === 'number');

  constructor() {
    super();
    this.request = new ListReservationsRequest();
  }

  ngOnInit(): void {
    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: () => this.stopLoading(this.translate.instant('RESERVATIONS.LOAD_ERROR')),
    });
  }

  onFilter(): void {
    // A new filter always starts from the first page
    this.request.paging.page = 1;
    this.loadPagedData();
  }
  
  canPay(reservation: ReservationDto): boolean {
    return (
      reservation.status === ReservationStatusType.AwaitingPayment &&
      new Date(reservation.startsAtUtc) > new Date()
    );
  }

  pay(reservation: ReservationDto): void {
    this.isPaying = true;

    this.api.startPayment(reservation.id).subscribe({
      // The payment page is on the Stripe website, so the router can't open it
      next: ({ url }) => (window.location.href = url),
      error: (err: HttpErrorResponse) => {
        this.isPaying = false;
        this.toaster.error(getErrorMessage(err));
        this.loadPagedData();
      },
    });
  }
}