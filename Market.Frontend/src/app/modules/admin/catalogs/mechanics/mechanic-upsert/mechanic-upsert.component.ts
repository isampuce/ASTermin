import { Component, inject } from '@angular/core';
import {
  AbstractControl,
  FormArray,
  FormControl,
  FormGroup,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Observable } from 'rxjs';
import { MechanicsApiService } from '../../../../../api-services/mechanics/mechanics-api.service';
import {
  MechanicDto,
  MechanicWorkingHour,
} from '../../../../../api-services/mechanics/mechanics-api.model';
import { applyServerErrors } from '../../../../../core/forms/server-errors';
import { AppValidators } from '../../../../../core/forms/validators';

// The week starts on Monday (0 = Sunday, same as DayOfWeek in C#)
const WEEK_DAYS = [1, 2, 3, 4, 5, 6, 0];

@Component({
  selector: 'app-mechanic-upsert',
  standalone: false,
  templateUrl: './mechanic-upsert.component.html',
  styleUrl: './mechanic-upsert.component.scss',
})
export class MechanicUpsertComponent {
  private dialogRef = inject(MatDialogRef<MechanicUpsertComponent>);
  private api = inject(MechanicsApiService);

  // Null when a new mechanic is being added
  mechanic = inject<MechanicDto | null>(MAT_DIALOG_DATA);

  readonly times = createTimes();

  isSaving = false;
  errorMessage: string | null = null;

  form = new FormGroup({
    firstname: new FormControl(this.mechanic?.firstname ?? '', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(100)],
    }),
    lastname: new FormControl(this.mechanic?.lastname ?? '', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(100)],
    }),
    // Email and password are entered only when the account is created.
    // A disabled control is not validated.
    email: new FormControl(
      { value: this.mechanic?.email ?? '', disabled: this.mechanic !== null },
      { nonNullable: true, validators: [Validators.required, Validators.email] }
    ),
    password: new FormControl(
      { value: '', disabled: this.mechanic !== null },
      { nonNullable: true, validators: [Validators.required, AppValidators.password] }
    ),
    phone: new FormControl(this.mechanic?.phone ?? '', {
      nonNullable: true,
      validators: [Validators.maxLength(30)],
    }),
    specialization: new FormControl(this.mechanic?.specialization ?? '', {
      nonNullable: true,
      validators: [Validators.maxLength(150)],
    }),
    isActive: new FormControl(this.mechanic?.isActive ?? true, { nonNullable: true }),
    workingHours: new FormArray(WEEK_DAYS.map((day) => this.createDay(day))),
  });

  onSubmit(): void {
    if (this.form.invalid || this.isSaving) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    this.errorMessage = null;

    const { email, password, isActive, workingHours, ...details } = this.form.getRawValue();

    // Only working days are sent, the other days are days off
    const hours: MechanicWorkingHour[] = workingHours
      .filter((x) => x.isWorking)
      .map(({ dayOfWeek, startTime, endTime }) => ({ dayOfWeek, startTime, endTime }));

    const request: Observable<unknown> = this.mechanic
      ? this.api.update(this.mechanic.id, { ...details, isActive, workingHours: hours })
      : this.api.create({ ...details, email, password, workingHours: hours });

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

  private createDay(day: number) {
    const saved = this.mechanic?.workingHours.find((x) => x.dayOfWeek === day);

    // A new mechanic works from Monday to Friday by default
    const isWorking = this.mechanic ? saved !== undefined : day >= 1 && day <= 5;

    return new FormGroup(
      {
        dayOfWeek: new FormControl(day, { nonNullable: true }),
        isWorking: new FormControl(isWorking, { nonNullable: true }),
        // The server returns "08:00:00", the form uses "08:00"
        startTime: new FormControl(saved?.startTime.slice(0, 5) ?? '08:00', { nonNullable: true }),
        endTime: new FormControl(saved?.endTime.slice(0, 5) ?? '16:00', { nonNullable: true }),
      },
      { validators: startBeforeEnd }
    );
  }
}

/** The start must be before the end, but only on a working day. */
function startBeforeEnd(group: AbstractControl): ValidationErrors | null {
  const { isWorking, startTime, endTime } = group.value;
  return isWorking && startTime >= endTime ? { startBeforeEnd: true } : null;
}

/** Every half hour from 06:00 to 22:00. */
function createTimes(): string[] {
  const times: string[] = [];

  for (let minutes = 6 * 60; minutes <= 22 * 60; minutes += 30) {
    const hour = String(Math.floor(minutes / 60)).padStart(2, '0');
    const minute = String(minutes % 60).padStart(2, '0');
    times.push(`${hour}:${minute}`);
  }

  return times;
}