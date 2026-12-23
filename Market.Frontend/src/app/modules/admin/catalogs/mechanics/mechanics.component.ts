import { Component, inject, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { MechanicsApiService } from '../../../../api-services/mechanics/mechanics-api.service';
import {
  ListMechanicsRequest,
  MechanicDto,
  MechanicWorkingHour,
} from '../../../../api-services/mechanics/mechanics-api.model';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { MechanicUpsertComponent } from './mechanic-upsert/mechanic-upsert.component';

@Component({
  selector: 'app-mechanics',
  standalone: false,
  templateUrl: './mechanics.component.html',
  styleUrl: '../service-categories/service-categories.component.scss',
})
export class MechanicsComponent
  extends BaseListPagedComponent<MechanicDto, ListMechanicsRequest>
  implements OnInit
{
  private api = inject(MechanicsApiService);
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  displayedColumns = ['name', 'email', 'specialization', 'workingHours', 'isActive', 'actions'];

  constructor() {
    super();
    this.request = new ListMechanicsRequest();
  }

  ngOnInit(): void {
    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        response.items.forEach((x) => this.sortFromMonday(x.workingHours));
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: () => this.stopLoading(this.translate.instant('MECHANICS.LOAD_ERROR')),
    });
  }

  onSearch(): void {
    // A new search always starts from the first page
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  openForm(mechanic: MechanicDto | null): void {
    this.dialog
      .open(MechanicUpsertComponent, { width: '700px', maxWidth: '90vw', data: mechanic })
      .afterClosed()
      .subscribe((saved) => {
        if (saved) {
          this.toaster.success(this.translate.instant('MECHANICS.SAVED'));
          this.loadPagedData();
        }
      });
  }

  onDelete(mechanic: MechanicDto): void {
    this.dialogHelper
      .confirmDelete(`${mechanic.firstname} ${mechanic.lastname}`, 'MECHANICS.DELETE_CONFIRM')
      .subscribe((result) => {
        if (result?.button === DialogButton.DELETE) {
          this.deleteMechanic(mechanic.id);
        }
      });
  }

  // Sunday is 0 on the server, but here it is the last day of the week
  private sortFromMonday(hours: MechanicWorkingHour[]): void {
    hours.sort((a, b) => ((a.dayOfWeek + 6) % 7) - ((b.dayOfWeek + 6) % 7));
  }

  private deleteMechanic(id: number): void {
    this.api.delete(id).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('MECHANICS.DELETED'));
        this.loadPagedData();
      },
      error: (err) =>
        this.toaster.error(err.error?.message ?? this.translate.instant('MECHANICS.DELETE_ERROR')),
    });
  }
}