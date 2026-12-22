import { Component, inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { Observable } from 'rxjs';
import { ServiceCategoriesApiService } from '../../../../../api-services/service-categories/service-categories-api.service';
import {
  ListServiceCategoriesRequest,
  ServiceCategoryDto,
} from '../../../../../api-services/service-categories/service-categories-api.model';
import { ServicesApiService } from '../../../../../api-services/services/services-api.service';
import { SaveServiceCommand, ServiceDto } from '../../../../../api-services/services/services-api.model';
import { applyServerErrors } from '../../../../../core/forms/server-errors';
import { allItemsPaging } from '../../../../../core/models/paging/paging-utils';

@Component({
  selector: 'app-service-upsert',
  standalone: false,
  templateUrl: './service-upsert.component.html',
  styleUrl: './service-upsert.component.scss',
})
export class ServiceUpsertComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<ServiceUpsertComponent>);
  private api = inject(ServicesApiService);
  private categoriesApi = inject(ServiceCategoriesApiService);
  private translate = inject(TranslateService);

  // Null when a new service is being added
  service = inject<ServiceDto | null>(MAT_DIALOG_DATA);

  categories: ServiceCategoryDto[] = [];
  isSaving = false;
  errorMessage: string | null = null;

  form = new FormGroup({
    name: new FormControl(this.service?.name ?? '', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(150)],
    }),
    description: new FormControl(this.service?.description ?? '', {
      nonNullable: true,
      validators: [Validators.maxLength(1000)],
    }),
    serviceCategoryId: new FormControl(this.service?.serviceCategoryId ?? null, [Validators.required]),
    durationMinutes: new FormControl(this.service?.durationMinutes ?? null, [
      Validators.required,
      Validators.min(5),
      Validators.max(480),
      Validators.pattern(/^\d+$/),
    ]),
    price: new FormControl(this.service?.price ?? null, [Validators.required, Validators.min(0.01)]),
    isEnabled: new FormControl(this.service?.isEnabled ?? true, { nonNullable: true }),
  });

  ngOnInit(): void {
    this.loadCategories();
  }

  onSubmit(): void {
    if (this.form.invalid || this.isSaving) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    this.errorMessage = null;

    // The form is valid here, so the required fields are not null
    const command = this.form.getRawValue() as SaveServiceCommand;
    const request: Observable<unknown> = this.service
      ? this.api.update(this.service.id, command)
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

  private loadCategories(): void {
    const request = new ListServiceCategoriesRequest();
    request.paging = allItemsPaging;

    this.categoriesApi.list(request).subscribe({
      next: (response) => {
        // Disabled categories are hidden, except the one this service already has
        this.categories = response.items.filter(
          (x) => x.isEnabled || x.id === this.service?.serviceCategoryId
        );
      },
      error: () => {
        this.errorMessage = this.translate.instant('SERVICE_CATEGORIES.LOAD_ERROR');
      },
    });
  }
}