import { Component, inject, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { VehicleMakesApiService } from '../../../../api-services/vehicle-makes/vehicle-makes-api.service';
import {
  ListVehicleMakesRequest,
  VehicleMakeDto,
} from '../../../../api-services/vehicle-makes/vehicle-makes-api.model';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { VehicleMakeUpsertComponent } from './vehicle-make-upsert/vehicle-make-upsert.component';

@Component({
  selector: 'app-vehicle-makes',
  standalone: false,
  templateUrl: './vehicle-makes.component.html',
  styleUrl: '../service-categories/service-categories.component.scss',
})
export class VehicleMakesComponent
  extends BaseListPagedComponent<VehicleMakeDto, ListVehicleMakesRequest>
  implements OnInit
{
  private api = inject(VehicleMakesApiService);
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  displayedColumns = ['name', 'actions'];

  constructor() {
    super();
    this.request = new ListVehicleMakesRequest();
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
      error: () => this.stopLoading(this.translate.instant('VEHICLE_MAKES.LOAD_ERROR')),
    });
  }

  onSearch(): void {
    // A new search always starts from the first page
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  openForm(make: VehicleMakeDto | null): void {
    this.dialog
      .open(VehicleMakeUpsertComponent, { width: '500px', maxWidth: '90vw', data: make })
      .afterClosed()
      .subscribe((saved) => {
        if (saved) {
          this.toaster.success(this.translate.instant('VEHICLE_MAKES.SAVED'));
          this.loadPagedData();
        }
      });
  }

  onDelete(make: VehicleMakeDto): void {
    this.dialogHelper
      .confirmDelete(make.name, 'VEHICLE_MAKES.DELETE_CONFIRM')
      .subscribe((result) => {
        if (result?.button === DialogButton.DELETE) {
          this.deleteMake(make.id);
        }
      });
  }

  private deleteMake(id: number): void {
    this.api.delete(id).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('VEHICLE_MAKES.DELETED'));
        this.loadPagedData();
      },
      error: (err) =>
        this.toaster.error(
          err.error?.message ?? this.translate.instant('VEHICLE_MAKES.DELETE_ERROR')
        ),
    });
  }
}