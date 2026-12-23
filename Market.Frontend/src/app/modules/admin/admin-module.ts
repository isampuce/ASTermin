import {NgModule} from '@angular/core';

import {AdminRoutingModule} from './admin-routing-module';
import {ProductsComponent} from './catalogs/products/products.component';
import {ProductsAddComponent} from './catalogs/products/products-add/products-add.component';
import {ProductsEditComponent} from './catalogs/products/products-edit/products-edit.component';
import {AdminLayoutComponent} from './admin-layout/admin-layout.component';
import {ProductCategoriesComponent} from './catalogs/product-categories/product-categories.component';
import {
  ProductCategoryUpsertComponent
} from './catalogs/product-categories/product-category-upsert/product-category-upsert.component';
import {AdminOrdersComponent} from './orders/admin-orders.component';
import {SharedModule} from '../shared/shared-module';
import {AccountModule} from '../account/account-module';
import { OrderDetailsDialogComponent } from './orders/admin-orders-details-dialog/order-details-dialog.component';
import { ChangeStatusDialogComponent } from './orders/change-status-dialog/change-status-dialog.component';
import { ProductImageComponent } from './catalogs/products/product-image/product-image.component';
import { PromotionsComponent } from './catalogs/promotions/promotions.component';
import { PromotionUpsertComponent } from './catalogs/promotions/promotion-upsert/promotion-upsert.component';
import { OrderEditComponent } from './orders/order-edit/order-edit.component';
import { ProductAutocompleteComponent } from './orders/order-edit/product-autocomplete/product-autocomplete.component';
import { ExchangeRatesComponent } from './finance/exchange-rates/exchange-rates.component';
import { AdminSettingsComponent } from './admin-settings/admin-settings.component';
import { ServiceCategoryUpsertComponent } from './catalogs/service-categories/service-category-upsert/service-category-upsert.component';
import { ServiceCategoriesComponent } from './catalogs/service-categories/service-categories.component';
import { ServicesComponent } from './catalogs/services/services.component';
import { ServiceUpsertComponent } from './catalogs/services/service-upsert/service-upsert.component';
import { VehicleMakesComponent } from './catalogs/vehicle-makes/vehicle-makes.component';
import { VehicleModelsComponent } from './catalogs/vehicle-models/vehicle-models.component';
import { VehicleMakeUpsertComponent } from './catalogs/vehicle-makes/vehicle-make-upsert/vehicle-make-upsert.component';
import { VehicleModelUpsertComponent } from './catalogs/vehicle-models/vehicle-model-upsert/vehicle-model-upsert.component';
import { MechanicsComponent } from './catalogs/mechanics/mechanics.component';
import { MechanicUpsertComponent } from './catalogs/mechanics/mechanic-upsert/mechanic-upsert.component';



@NgModule({
  declarations: [
    ProductsComponent,
    ProductsAddComponent,
    ProductsEditComponent,
    AdminLayoutComponent,
    ProductCategoriesComponent,
    ProductCategoryUpsertComponent,
    AdminOrdersComponent,
    OrderDetailsDialogComponent,
    ChangeStatusDialogComponent,
    ProductImageComponent,
    PromotionsComponent,
    PromotionUpsertComponent,
    OrderEditComponent,
    ProductAutocompleteComponent,
    ExchangeRatesComponent,
    AdminSettingsComponent,
    ServiceCategoryUpsertComponent,
    ServiceCategoriesComponent,
    ServicesComponent,
    ServiceUpsertComponent,
    VehicleMakesComponent,
    VehicleMakeUpsertComponent,
    VehicleModelsComponent,
    VehicleModelUpsertComponent,
    MechanicsComponent,
    MechanicUpsertComponent
  ],
  imports: [
    AdminRoutingModule,
    SharedModule,
    // "Moj profil" (/admin/profile) – ista stranica kao /client/profile
    AccountModule,
  ]
})
export class AdminModule { }
