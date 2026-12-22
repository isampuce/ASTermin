import { Component, inject } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Observable } from 'rxjs';
import { VehicleMakesApiService } from '../../../../../api-services/vehicle-makes/vehicle-makes-api.service';
import {
  SaveVehicleMakeCommand,
  VehicleMakeDto,
} from '../../../../../api-services/vehicle-makes/vehicle-makes-api.model';
import { applyServerErrors } from '../../../../../core/forms/server-errors';

@Component({
  selector: 'app-vehicle-make-upsert',
  standalone: false,
  templateUrl: './vehicle-make-upsert.component.html',
  styleUrl: '../../service-categories/service-category-upsert/service-category-upsert.component.scss',
})
export class VehicleMakeUpsertComponent {
  private dialogRef = inject(MatDialogRef<VehicleMakeUpsertComponent>);
  private api = inject(VehicleMakesApiService);

  // Null when a new make is being added
  make = inject<VehicleMakeDto | null>(MAT_DIALOG_DATA);

  isSaving = false;
  errorMessage: string | null = null;

  form = new FormGroup({
    name: new FormControl(this.make?.name ?? '', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(100)],
    }),
  });

  onSubmit(): void {
    if (this.form.invalid || this.isSaving) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    this.errorMessage = null;

    const command: SaveVehicleMakeCommand = this.form.getRawValue();
    const request: Observable<unknown> = this.make
      ? this.api.update(this.make.id, command)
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
}