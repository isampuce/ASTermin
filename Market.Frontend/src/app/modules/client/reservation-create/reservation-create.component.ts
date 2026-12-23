import { Component, inject, OnInit, ViewChild } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { catchError, concatMap, forkJoin, from, map, Observable, of, switchMap, toArray } from 'rxjs';
import { ReservationsApiService } from '../../../api-services/reservations/reservations-api.service';
import { ReservationOptionsDto } from '../../../api-services/reservations/reservations-api.model';
import { ServicesApiService } from '../../../api-services/services/services-api.service';
import { ListServicesRequest, ServiceDto } from '../../../api-services/services/services-api.model';
import { VehiclesApiService } from '../../../api-services/vehicles/vehicles-api.service';
import { ListVehiclesRequest, VehicleDto } from '../../../api-services/vehicles/vehicles-api.model';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { allItemsPaging } from '../../../core/models/paging/paging-utils';
import { ToasterService } from '../../../core/services/toaster.service';
import { SelectedSlot, SlotPickerComponent } from './slot-picker/slot-picker.component';

/** New reservation (/client/reservations/new). */
@Component({
  selector: 'app-reservation-create',
  standalone: false,
  templateUrl: './reservation-create.component.html',
  styleUrl: './reservation-create.component.scss',
})
export class ReservationCreateComponent extends BaseComponent implements OnInit {
  private api = inject(ReservationsApiService);
  private vehiclesApi = inject(VehiclesApiService);
  private servicesApi = inject(ServicesApiService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  @ViewChild(SlotPickerComponent) slotPicker?: SlotPickerComponent;

  vehicles: VehicleDto[] = [];
  services: ServiceDto[] = [];
  options: ReservationOptionsDto | null = null;
  images: File[] = [];
  isSaving = false;

  form = new FormGroup({
    vehicleId: new FormControl<number | null>(null, [Validators.required]),
    serviceIds: new FormControl<number[]>([], {
      nonNullable: true,
      validators: [Validators.required],
    }),
    mechanicId: new FormControl<number | null>(null, [Validators.required]),
    date: new FormControl<string | null>(null, [Validators.required]),
    startTime: new FormControl<string | null>(null, [Validators.required]),
    problemDescription: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(1000)],
    }),
  });

  ngOnInit(): void {
    this.startLoading();

    const vehiclesRequest = new ListVehiclesRequest();
    vehiclesRequest.paging = allItemsPaging;

    const servicesRequest = new ListServicesRequest();
    servicesRequest.paging = allItemsPaging;

    // The page is shown when all three responses arrive
    forkJoin({
      vehicles: this.vehiclesApi.list(vehiclesRequest),
      services: this.servicesApi.list(servicesRequest),
      options: this.api.getOptions(),
    }).subscribe({
      next: ({ vehicles, services, options }) => {
        this.vehicles = vehicles.items;
        this.services = services.items.filter((x) => x.isEnabled);
        this.options = options;
        this.stopLoading();
      },
      error: () => this.stopLoading(this.translate.instant('RESERVATIONS.LOAD_ERROR')),
    });
  }

  get selectedServices(): ServiceDto[] {
    const ids = this.form.controls.serviceIds.value;
    return this.services.filter((x) => ids.includes(x.id));
  }

  get totalDuration(): number {
    return this.selectedServices.reduce((sum, x) => sum + x.durationMinutes, 0);
  }

  get totalAmount(): number {
    return this.selectedServices.reduce((sum, x) => sum + x.price, 0);
  }

  // Only for display, the server calculates the real amount
  get depositAmount(): number {
    return (this.totalAmount * (this.options?.depositPercent ?? 0)) / 100;
  }

  onSlotChange(slot: SelectedSlot | null): void {
    this.form.patchValue({ date: slot?.date ?? null, startTime: slot?.time ?? null });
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

    this.api
      .create({
        vehicleId: value.vehicleId!,
        mechanicId: value.mechanicId!,
        serviceIds: value.serviceIds,
        date: value.date!,
        startTime: value.startTime!,
        problemDescription: value.problemDescription,
      })
      .pipe(switchMap(({ id }) => this.uploadImages(id)))
      .subscribe({
        next: (allUploaded) => {
          if (allUploaded) {
            this.toaster.success(this.translate.instant('RESERVATIONS.CREATED'));
          } else {
            this.toaster.warning(this.translate.instant('RESERVATIONS.IMAGES_FAILED'));
          }

          this.router.navigate(['/client/reservations']);
        },
        error: (err) => {
          this.isSaving = false;
          this.errorMessage = applyServerErrors(this.form, err);
          // Someone else may have taken the appointment, so show the current ones
          this.slotPicker?.load();
        },
      });
  }

  // Uploads images one by one. The reservation stays saved even if an image fails.
  private uploadImages(reservationId: number): Observable<boolean> {
    return from(this.images).pipe(
      concatMap((file) =>
        this.api.uploadImage(reservationId, file).pipe(
          map(() => true),
          catchError(() => of(false)),
        ),
      ),
      toArray(),
      map((results) => results.every((x) => x)),
    );
  }
}