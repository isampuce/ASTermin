import { Component, inject, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { ServiceCategoriesApiService } from '../../../../api-services/service-categories/service-categories-api.service';
import {
  ListServiceCategoriesRequest,
  ServiceCategoryDto,
} from '../../../../api-services/service-categories/service-categories-api.model';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { ServiceCategoryUpsertComponent } from './service-category-upsert/service-category-upsert.component';

@Component({
  selector: 'app-service-categories',
  standalone: false,
  templateUrl: './service-categories.component.html',
  styleUrl: './service-categories.component.scss',
})
export class ServiceCategoriesComponent
  extends BaseListPagedComponent<ServiceCategoryDto, ListServiceCategoriesRequest>
  implements OnInit
{
  private api = inject(ServiceCategoriesApiService);
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  displayedColumns = ['name', 'isEnabled', 'actions'];

  constructor() {
    super();
    this.request = new ListServiceCategoriesRequest();
  }

  ngOnInit(): void {
    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: () => this.stopLoading(this.translate.instant('SERVICE_CATEGORIES.LOAD_ERROR')),
    });
  }

  onSearch(): void {
    // A new search always starts from the first page
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  openForm(category: ServiceCategoryDto | null): void {
    this.dialog
      .open(ServiceCategoryUpsertComponent, { width: '500px', maxWidth: '90vw', data: category })
      .afterClosed()
      .subscribe((saved) => {
        if (saved) {
          this.toaster.success(this.translate.instant('SERVICE_CATEGORIES.SAVED'));
          this.loadPagedData();
        }
      });
  }

  onDelete(category: ServiceCategoryDto): void {
    this.dialogHelper
      .confirmDelete(category.name, 'SERVICE_CATEGORIES.DELETE_CONFIRM')
      .subscribe((result) => {
        if (result?.button === DialogButton.DELETE) {
          this.deleteCategory(category.id);
        }
      });
  }

  private deleteCategory(id: number): void {
    this.api.delete(id).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('SERVICE_CATEGORIES.DELETED'));
        this.loadPagedData();
      },
      error: (err) =>
        this.toaster.error(
          err.error?.message ?? this.translate.instant('SERVICE_CATEGORIES.DELETE_ERROR')
        ),
    });
  }
}