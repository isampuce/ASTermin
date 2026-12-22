import { Component, inject, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { VehiclesApiService } from '../../../api-services/vehicles/vehicles-api.service';
import { ListVehiclesRequest, VehicleDto } from '../../../api-services/vehicles/vehicles-api.model';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { ToasterService } from '../../../core/services/toaster.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { VehicleUpsertComponent } from './vehicle-upsert/vehicle-upsert.component';

@Component({
  selector: 'app-client-vehicles',
  standalone: false,
  templateUrl: './client-vehicles.component.html',
  styleUrl: './client-vehicles.component.scss',
})
export class ClientVehiclesComponent
  extends BaseListPagedComponent<VehicleDto, ListVehiclesRequest>
  implements OnInit
{
  private api = inject(VehiclesApiService);
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  displayedColumns = ['licensePlate', 'vehicle', 'year', 'actions'];

  constructor() {
    super();
    this.request = new ListVehiclesRequest();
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
      error: () => this.stopLoading(this.translate.instant('VEHICLES.LOAD_ERROR')),
    });
  }

  onSearch(): void {
    // A new search always starts from the first page
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  openForm(vehicle: VehicleDto | null): void {
    this.dialog
      .open(VehicleUpsertComponent, { width: '500px', maxWidth: '90vw', data: vehicle })
      .afterClosed()
      .subscribe((saved) => {
        if (saved) {
          this.toaster.success(this.translate.instant('VEHICLES.SAVED'));
          this.loadPagedData();
        }
      });
  }

  onDelete(vehicle: VehicleDto): void {
    this.dialogHelper
      .confirmDelete(vehicle.licensePlate, 'VEHICLES.DELETE_CONFIRM')
      .subscribe((result) => {
        if (result?.button === DialogButton.DELETE) {
          this.deleteVehicle(vehicle.id);
        }
      });
  }

  private deleteVehicle(id: number): void {
    this.api.delete(id).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('VEHICLES.DELETED'));
        this.loadPagedData();
      },
      error: (err) =>
        this.toaster.error(err.error?.message ?? this.translate.instant('VEHICLES.DELETE_ERROR')),
    });
  }
}