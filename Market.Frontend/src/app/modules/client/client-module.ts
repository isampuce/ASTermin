import {NgModule} from '@angular/core';

import {ClientRoutingModule} from './client-routing-module';
import {SharedModule} from '../shared/shared-module';
import {ClientLayoutComponent} from './client-layout/client-layout.component';
import {ClientHomeComponent} from './client-home/client-home.component';
import {ClientOrdersComponent} from './client-orders/client-orders.component';
import {ClientOrderDetailsComponent} from './client-order-details/client-order-details.component';
import { ClientVehiclesComponent } from './client-vehicles/client-vehicles.component';
import { VehicleUpsertComponent } from './client-vehicles/vehicle-upsert/vehicle-upsert.component';
import { ClientReservationsComponent } from './client-reservations/client-reservations.component';
import { ReservationCreateComponent } from './reservation-create/reservation-create.component';
import { SlotPickerComponent } from './reservation-create/slot-picker/slot-picker.component';
import { ImagePickerComponent } from './reservation-create/image-picker/image-picker.component';
import { PaymentResultComponent } from './payment-result/payment-result.component';
import {AccountModule} from '../account/account-module';


@NgModule({
  declarations: [
    ClientLayoutComponent,
    ClientHomeComponent,
    ClientOrdersComponent,
    ClientOrderDetailsComponent,
    ClientVehiclesComponent,
    VehicleUpsertComponent,
    ClientReservationsComponent,
    ReservationCreateComponent,
    SlotPickerComponent,
    ImagePickerComponent,
    PaymentResultComponent
  ],
  imports: [
    SharedModule,
    ClientRoutingModule,
    // "Moj profil" (/client/profile) – ista stranica kao /admin/profile
    AccountModule
  ]
})
export class ClientModule { }
