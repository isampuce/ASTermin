import { Component, inject, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { VehicleModelsApiService } from '../../../../api-services/vehicle-models/vehicle-models-api.service';
import { VehicleMakesApiService } from '../../../../api-services/vehicle-makes/vehicle-makes-api.service';
import {
  ListVehicleMakesRequest,
  VehicleMakeDto,
} from '../../../../api-services/vehicle-makes/vehicle-makes-api.model';
import {
  ListVehicleModelsRequest,
  VehicleModelDto,
} from '../../../../api-services/vehicle-models/vehicle-models-api.model';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { allItemsPaging } from '../../../../core/models/paging/paging-utils';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { VehicleModelUpsertComponent } from './vehicle-model-upsert/vehicle-model-upsert.component';

@Component({
  selector: 'app-vehicle-models',
  standalone: false,
  templateUrl: './vehicle-models.component.html',
  styleUrl: '../service-categories/service-categories.component.scss',
})
export class VehicleModelsComponent
  extends BaseListPagedComponent<VehicleModelDto, ListVehicleModelsRequest>
  implements OnInit
{
  private api = inject(VehicleModelsApiService);
  private makesApi = inject(VehicleMakesApiService);
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  displayedColumns = ['name', 'vehicleMakeName', 'actions'];

  // Used by the make filter
  makes: VehicleMakeDto[] = [];

  constructor() {
    super();
    this.request = new ListVehicleModelsRequest();
  }

  ngOnInit(): void {
    this.loadMakes();
    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: () => this.stopLoading(this.translate.instant('VEHICLE_MODELS.LOAD_ERROR')),
    });
  }

  onSearch(): void {
    // A new search always starts from the first page
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  openForm(model: VehicleModelDto | null): void {
    this.dialog
      .open(VehicleModelUpsertComponent, { width: '600px', maxWidth: '90vw', data: model })
      .afterClosed()
      .subscribe((saved) => {
        if (saved) {
          this.toaster.success(this.translate.instant('VEHICLE_MODELS.SAVED'));
          this.loadPagedData();
        }
      });
  }

  onDelete(model: VehicleModelDto): void {
    this.dialogHelper
      .confirmDelete(model.name, 'VEHICLE_MODELS.DELETE_CONFIRM')
      .subscribe((result) => {
        if (result?.button === DialogButton.DELETE) {
          this.deleteModel(model.id);
        }
      });
  }

  private loadMakes(): void {
    const request = new ListVehicleMakesRequest();
    request.paging = allItemsPaging;

    this.makesApi.list(request).subscribe({
      next: (response) => (this.makes = response.items),
      error: () => this.toaster.error(this.translate.instant('VEHICLE_MAKES.LOAD_ERROR')),
    });
  }

  private deleteModel(id: number): void {
    this.api.delete(id).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('VEHICLE_MODELS.DELETED'));
        this.loadPagedData();
      },
      error: (err) =>
        this.toaster.error(
          err.error?.message ?? this.translate.instant('VEHICLE_MODELS.DELETE_ERROR')
        ),
    });
  }
}