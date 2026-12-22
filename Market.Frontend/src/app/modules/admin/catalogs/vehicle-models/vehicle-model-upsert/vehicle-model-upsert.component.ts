import { Component, inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { Observable } from 'rxjs';
import { VehicleMakesApiService } from '../../../../../api-services/vehicle-makes/vehicle-makes-api.service';
import {
  ListVehicleMakesRequest,
  VehicleMakeDto,
} from '../../../../../api-services/vehicle-makes/vehicle-makes-api.model';
import { VehicleModelsApiService } from '../../../../../api-services/vehicle-models/vehicle-models-api.service';
import { SaveVehicleModelCommand, VehicleModelDto } from '../../../../../api-services/vehicle-models/vehicle-models-api.model';
import { applyServerErrors } from '../../../../../core/forms/server-errors';
import { allItemsPaging } from '../../../../../core/models/paging/paging-utils';

@Component({
  selector: 'app-vehicle-model-upsert',
  standalone: false,
  templateUrl: './vehicle-model-upsert.component.html',
  styleUrl: '../../service-categories/service-category-upsert/service-category-upsert.component.scss',
})
export class VehicleModelUpsertComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<VehicleModelUpsertComponent>);
  private api = inject(VehicleModelsApiService);
  private makesApi = inject(VehicleMakesApiService);
  private translate = inject(TranslateService);

  // Null when a new model is being added
  model = inject<VehicleModelDto | null>(MAT_DIALOG_DATA);

  makes: VehicleMakeDto[] = [];
  isSaving = false;
  errorMessage: string | null = null;

  form = new FormGroup({
    name: new FormControl(this.model?.name ?? '', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(100)],
    }),
    vehicleMakeId: new FormControl(this.model?.vehicleMakeId ?? null, [Validators.required]),
  });

  ngOnInit(): void {
    this.loadMakes();
  }

  onSubmit(): void {
    if (this.form.invalid || this.isSaving) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    this.errorMessage = null;

    // The form is valid here, so the required fields are not null
    const command = this.form.getRawValue() as SaveVehicleModelCommand;
    const request: Observable<unknown> = this.model
      ? this.api.update(this.model.id, command)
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
      error: () => {
        this.errorMessage = this.translate.instant('VEHICLE_MAKES.LOAD_ERROR');
      },
    });
  }
}