import { Component, inject, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { ReservationsApiService } from '../../../api-services/reservations/reservations-api.service';
import {
  ListReservationsRequest,
  ReservationDto,
  ReservationStatusType,
} from '../../../api-services/reservations/reservations-api.model';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';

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
}