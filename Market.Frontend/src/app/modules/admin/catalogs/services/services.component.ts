import { Component, inject, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { ServicesApiService } from '../../../../api-services/services/services-api.service';
import { ServiceCategoriesApiService } from '../../../../api-services/service-categories/service-categories-api.service';
import {
  ListServiceCategoriesRequest,
  ServiceCategoryDto,
} from '../../../../api-services/service-categories/service-categories-api.model';
import {
  ListServicesRequest,
  ServiceDto,
} from '../../../../api-services/services/services-api.model';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { allItemsPaging } from '../../../../core/models/paging/paging-utils';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { ServiceUpsertComponent } from './service-upsert/service-upsert.component';

@Component({
  selector: 'app-services',
  standalone: false,
  templateUrl: './services.component.html',
  styleUrl: '../service-categories/service-categories.component.scss',
})
export class ServicesComponent
  extends BaseListPagedComponent<ServiceDto, ListServicesRequest>
  implements OnInit
{
  private api = inject(ServicesApiService);
  private categoriesApi = inject(ServiceCategoriesApiService);
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  displayedColumns = ['name', 'serviceCategoryName', 'durationMinutes', 'price', 'isEnabled', 'actions'];

  // Used by the category filter
  categories: ServiceCategoryDto[] = [];

  constructor() {
    super();
    this.request = new ListServicesRequest();
  }

  ngOnInit(): void {
    this.loadCategories();
    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: () => this.stopLoading(this.translate.instant('SERVICES.LOAD_ERROR')),
    });
  }

  onSearch(): void {
    // A new search always starts from the first page
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  openForm(service: ServiceDto | null): void {
    this.dialog
      .open(ServiceUpsertComponent, { width: '600px', maxWidth: '90vw', data: service })
      .afterClosed()
      .subscribe((saved) => {
        if (saved) {
          this.toaster.success(this.translate.instant('SERVICES.SAVED'));
          this.loadPagedData();
        }
      });
  }

  onDelete(service: ServiceDto): void {
    this.dialogHelper
      .confirmDelete(service.name, 'SERVICES.DELETE_CONFIRM')
      .subscribe((result) => {
        if (result?.button === DialogButton.DELETE) {
          this.deleteService(service.id);
        }
      });
  }

  private loadCategories(): void {
    const request = new ListServiceCategoriesRequest();
    request.paging = allItemsPaging;

    this.categoriesApi.list(request).subscribe({
      next: (response) => (this.categories = response.items),
      error: () => this.toaster.error(this.translate.instant('SERVICE_CATEGORIES.LOAD_ERROR')),
    });
  }

  private deleteService(id: number): void {
    this.api.delete(id).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('SERVICES.DELETED'));
        this.loadPagedData();
      },
      error: (err) =>
        this.toaster.error(
          err.error?.message ?? this.translate.instant('SERVICES.DELETE_ERROR')
        ),
    });
  }
}