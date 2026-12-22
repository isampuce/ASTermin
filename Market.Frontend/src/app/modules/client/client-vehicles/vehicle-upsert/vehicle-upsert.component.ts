import { Component, inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { Observable } from 'rxjs';
import { VehicleMakesApiService } from '../../../../api-services/vehicle-makes/vehicle-makes-api.service';
import {
  ListVehicleMakesRequest,
  VehicleMakeDto,
} from '../../../../api-services/vehicle-makes/vehicle-makes-api.model';
import { VehicleModelsApiService } from '../../../../api-services/vehicle-models/vehicle-models-api.service';
import {
  ListVehicleModelsRequest,
  VehicleModelDto,
} from '../../../../api-services/vehicle-models/vehicle-models-api.model';
import { VehiclesApiService } from '../../../../api-services/vehicles/vehicles-api.service';
import { SaveVehicleCommand, VehicleDto } from '../../../../api-services/vehicles/vehicles-api.model';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { allItemsPaging } from '../../../../core/models/paging/paging-utils';

@Component({
  selector: 'app-vehicle-upsert',
  standalone: false,
  templateUrl: './vehicle-upsert.component.html',
  styleUrl: './vehicle-upsert.component.scss',
})
export class VehicleUpsertComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<VehicleUpsertComponent>);
  private api = inject(VehiclesApiService);
  private makesApi = inject(VehicleMakesApiService);
  private modelsApi = inject(VehicleModelsApiService);
  private translate = inject(TranslateService);

  // Null when a new vehicle is being added
  vehicle = inject<VehicleDto | null>(MAT_DIALOG_DATA);

  readonly maxYear = new Date().getFullYear() + 1;

  makes: VehicleMakeDto[] = [];
  models: VehicleModelDto[] = [];
  isSaving = false;
  errorMessage: string | null = null;

  form = new FormGroup({
    vehicleMakeId: new FormControl(this.vehicle?.vehicleMakeId ?? null, [Validators.required]),
    vehicleModelId: new FormControl(this.vehicle?.vehicleModelId ?? null, [Validators.required]),
    year: new FormControl(this.vehicle?.year ?? null, [
      Validators.required,
      Validators.min(1950),
      Validators.max(this.maxYear),
      Validators.pattern(/^\d+$/),
    ]),
    licensePlate: new FormControl(this.vehicle?.licensePlate ?? '', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(20)],
    }),
  });

  ngOnInit(): void {
    this.loadMakes();

    if (this.vehicle) {
      this.loadModels(this.vehicle.vehicleMakeId);
    }
  }

  onMakeChange(makeId: number): void {
    // The old model belongs to the old make, so it has to be selected again
    this.form.controls.vehicleModelId.reset();
    this.models = [];
    this.loadModels(makeId);
  }

  onSubmit(): void {
    if (this.form.invalid || this.isSaving) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    this.errorMessage = null;

    // The form is valid here, so the required fields are not null
    const value = this.form.getRawValue();
    const command: SaveVehicleCommand = {
      vehicleModelId: value.vehicleModelId!,
      year: value.year!,
      licensePlate: value.licensePlate,
    };
    const request: Observable<unknown> = this.vehicle
      ? this.api.update(this.vehicle.id, command)
      : this.api.create(command);

    request.subscribe({
      next: () => this.dialogRef.close(true),
      error: (err) => {
        this.isSaving = false;
        this.errorMessage = applyServerErrors(this.form, err);
      },
    });
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }

  private loadMakes(): void {
    const request = new ListVehicleMakesRequest();
    request.paging = allItemsPaging;

    this.makesApi.list(request).subscribe({
      next: (response) => (this.makes = response.items),
      error: () => (this.errorMessage = this.translate.instant('VEHICLE_MAKES.LOAD_ERROR')),
    });
  }

  private loadModels(makeId: number): void {
    const request = new ListVehicleModelsRequest();
    request.paging = allItemsPaging;
    request.vehicleMakeId = makeId;

    this.modelsApi.list(request).subscribe({
      next: (response) => {
        // Ignore a late response if another make was selected in the meantime
        if (this.form.controls.vehicleMakeId.value === makeId) {
          this.models = response.items;
        }
      },
      error: () => (this.errorMessage = this.translate.instant('VEHICLE_MODELS.LOAD_ERROR')),
    });
  }
}