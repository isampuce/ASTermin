import { formatDate } from '@angular/common';
import { Component, EventEmitter, inject, Input, OnChanges, OnDestroy, Output } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { Subscription } from 'rxjs';
import { ReservationsApiService } from '../../../../api-services/reservations/reservations-api.service';
import { AvailableDayDto } from '../../../../api-services/reservations/reservations-api.model';
import { BaseComponent } from '../../../../core/components/base-classes/base-component';

export interface SelectedSlot {
  date: string;
  time: string;
}

/** Weekly calendar with free appointments of one mechanic. */
@Component({
  selector: 'app-slot-picker',
  standalone: false,
  templateUrl: './slot-picker.component.html',
  styleUrl: './slot-picker.component.scss',
})
export class SlotPickerComponent extends BaseComponent implements OnChanges, OnDestroy {
  private api = inject(ReservationsApiService);
  private translate = inject(TranslateService);
  private subscription?: Subscription;

  @Input({ required: true }) mechanicId!: number;
  @Input({ required: true }) serviceIds!: number[];
  @Output() slotChange = new EventEmitter<SelectedSlot | null>();

  days: AvailableDayDto[] = [];
  selected: SelectedSlot | null = null;

  // 0 = the week that starts today, 1 = the next one...
  weekOffset = 0;

  // Other services or another mechanic have different free appointments
  ngOnChanges(): void {
    this.load();
  }

  ngOnDestroy(): void {
    this.subscription?.unsubscribe();
  }

  load(): void {
    this.select(null);
    this.startLoading();

    const from = new Date();
    from.setDate(from.getDate() + this.weekOffset * 7);

    // Cancel the previous request, so an old response can't replace a newer one
    this.subscription?.unsubscribe();
    this.subscription = this.api
      .listAvailableSlots({
        mechanicId: this.mechanicId,
        serviceIds: this.serviceIds,
        fromDate: formatDate(from, 'yyyy-MM-dd', 'en'),
      })
      .subscribe({
        next: (days) => {
          this.days = days;
          this.stopLoading();
        },
        error: () => this.stopLoading(this.translate.instant('RESERVATIONS.LOAD_ERROR')),
      });
  }

  changeWeek(step: number): void {
    this.weekOffset += step;
    this.load();
  }

  select(slot: SelectedSlot | null): void {
    this.selected = slot;
    this.slotChange.emit(slot);
  }

  isSelected(date: string, time: string): boolean {
    return this.selected?.date === date && this.selected.time === time;
  }

  // 0 = Sunday, the same as in C#
  dayOfWeek(date: string): number {
    return new Date(`${date}T00:00:00`).getDay();
  }
}