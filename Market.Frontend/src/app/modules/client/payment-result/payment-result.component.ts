import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ReservationsApiService } from '../../../api-services/reservations/reservations-api.service';
import { ConfirmPaymentResponse } from '../../../api-services/reservations/reservations-api.model';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';

/** Stripe returns the client here after payment (/client/payment-result?sessionId=...). */
@Component({
  selector: 'app-payment-result',
  standalone: false,
  templateUrl: './payment-result.component.html',
  styleUrl: './payment-result.component.scss',
})
export class PaymentResultComponent extends BaseComponent implements OnInit {
  private api = inject(ReservationsApiService);
  private route = inject(ActivatedRoute);

  result: ConfirmPaymentResponse | null = null;

  ngOnInit(): void {
    const sessionId = this.route.snapshot.queryParamMap.get('sessionId') ?? '';

    this.startLoading();

    // Opening this page does not mean that the deposit is paid, the server checks it with Stripe
    this.api.confirmPayment(sessionId).subscribe({
      next: (result) => {
        this.result = result;
        this.stopLoading();
      },
      error: (err: HttpErrorResponse) => this.stopLoading(getErrorMessage(err)),
    });
  }
}