import { Component, inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { WorkshopSettingsApiService } from '../../../api-services/workshop-settings/workshop-settings-api.service';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { AppValidators } from '../../../core/forms/validators';
import { ToasterService } from '../../../core/services/toaster.service';

/** Booking rules of the workshop (/admin/settings). */
@Component({
  selector: 'app-admin-settings',
  standalone: false,
  templateUrl: './admin-settings.component.html',
  styleUrl: './admin-settings.component.scss',
})
export class AdminSettingsComponent extends BaseComponent implements OnInit {
  private api = inject(WorkshopSettingsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  // Every full hour, from 00:00 to 23:00
  readonly times = Array.from({ length: 24 }, (_, hour) => `${String(hour).padStart(2, '0')}:00`);

  isLoaded = false;
  isSaving = false;

  form = new FormGroup({
    depositPercent: new FormControl(0, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(1), Validators.max(100), AppValidators.integer],
    }),
    refundDeadlineHours: new FormControl(0, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(0), Validators.max(168), AppValidators.integer],
    }),
    reminderTime: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    unpaidExpiryMinutes: new FormControl(0, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(5), Validators.max(1440), AppValidators.integer],
    }),
  });

  ngOnInit(): void {
    this.startLoading();

    this.api.get().subscribe({
      next: (settings) => {
        // The server returns "18:00:00", the form uses "18:00"
        this.form.setValue({ ...settings, reminderTime: settings.reminderTime.slice(0, 5) });
        this.isLoaded = true;
        this.stopLoading();
      },
      error: () => this.stopLoading(this.translate.instant('ADMIN_SETTINGS.LOAD_ERROR')),
    });
  }

  onSubmit(): void {
    if (this.form.invalid || this.isSaving) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    this.errorMessage = null;

    this.api.update(this.form.getRawValue()).subscribe({
      next: () => {
        this.isSaving = false;
        this.toaster.success(this.translate.instant('ADMIN_SETTINGS.SAVED'));
      },
      error: (err) => {
        this.isSaving = false;
        this.errorMessage = applyServerErrors(this.form, err);
      },
    });
  }
}