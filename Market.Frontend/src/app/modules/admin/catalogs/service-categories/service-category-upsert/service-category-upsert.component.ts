import { Component, inject } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Observable } from 'rxjs';
import { ServiceCategoriesApiService } from '../../../../../api-services/service-categories/service-categories-api.service';
import {
  SaveServiceCategoryCommand,
  ServiceCategoryDto,
} from '../../../../../api-services/service-categories/service-categories-api.model';
import { applyServerErrors } from '../../../../../core/forms/server-errors';

@Component({
  selector: 'app-service-category-upsert',
  standalone: false,
  templateUrl: './service-category-upsert.component.html',
  styleUrl: './service-category-upsert.component.scss',
})
export class ServiceCategoryUpsertComponent {
  private dialogRef = inject(MatDialogRef<ServiceCategoryUpsertComponent>);
  private api = inject(ServiceCategoriesApiService);

  // Null when a new category is being added
  category = inject<ServiceCategoryDto | null>(MAT_DIALOG_DATA);

  isSaving = false;
  errorMessage: string | null = null;

  form = new FormGroup({
    name: new FormControl(this.category?.name ?? '', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(100)],
    }),
    isEnabled: new FormControl(this.category?.isEnabled ?? true, { nonNullable: true }),
  });

  onSubmit(): void {
    if (this.form.invalid || this.isSaving) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    this.errorMessage = null;

    const command: SaveServiceCategoryCommand = this.form.getRawValue();
    const request: Observable<unknown> = this.category
      ? this.api.update(this.category.id, command)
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