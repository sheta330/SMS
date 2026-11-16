import { Component, inject, signal, computed } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import {
  injectQuery,
  injectMutation,
} from '@tanstack/angular-query-experimental';
import { TranslatePipe } from '@ngx-translate/core';

import { environment } from '../../../environments/environment';
import { ToastService } from '../../shared/services/toast.service';
import { ModalDialogComponent } from '../../shared/components/modal-dialog/modal-dialog.component';
import { AcademicYearService } from '../services/academic-year.service';
import {
  AcademicYear,
  AcademicYearDto,
  CreateAcademicYearRequest,
  UpdateAcademicYearRequest,
  mapAcademicYearFromApi,
} from '../types/academic-year.types';

interface AcademicYearFormData {
  yearName: string;
  startDate: string;
  endDate: string;
  isCurrent: boolean;
}

@Component({
  selector: 'app-academic-years-list',
  standalone: true,
  imports: [FormsModule, TranslatePipe, ModalDialogComponent],
  templateUrl: './academic-years-list.component.html',
})
export class AcademicYearsListComponent {
  readonly service = inject(AcademicYearService);
  readonly toast = inject(ToastService);

  readonly isModalOpen = signal<boolean>(false);
  readonly isEditMode = signal<boolean>(false);
  readonly editingId = signal<string | null>(null);

  readonly formMode = computed(() => (this.isEditMode() ? 'edit' : 'create'));
  readonly modalTitle = computed(() => (this.isEditMode() ? 'academicYears.actions.edit' : 'academicYears.actions.create'));

  readonly formData = signal<AcademicYearFormData>({
    yearName: '',
    startDate: '',
    endDate: '',
    isCurrent: true,
  });

  // Query for list
  readonly query = injectQuery(() => ({
    queryKey: ['academic-years'],
    queryFn: async (): Promise<AcademicYear[]> => {
      const response = await firstValueFrom<{
        data: AcademicYearDto[];
        meta: {
          page: number;
          pageSize: number;
          total: number;
          totalPages: number;
        };
      }>(
        this.service.http.get<{
          data: AcademicYearDto[];
          meta: {
            page: number;
            pageSize: number;
            total: number;
            totalPages: number;
          };
        }>(`${environment.apiUrl}/academic-years`, {
          params: { page: '1', pageSize: '50' },
        }),
      );
      return (response.data ?? []).map((item) => mapAcademicYearFromApi(item));
    },
  }));

  // Mutations
  readonly createMutation = injectMutation(() => ({
    mutationFn: (request: CreateAcademicYearRequest) =>
      firstValueFrom(this.service.createAcademicYear(request)),
    onSuccess: () => {
      this.isModalOpen.set(false);
      this.resetForm();
      this.query.refetch();
      this.toast.success(
        'academicYears.messages.created',
        'academicYears.messages.createdDetail',
      );
    },
    onError: (err: unknown) => {
      this.handleError(err);
    },
  }));

  readonly updateMutation = injectMutation(() => ({
    mutationFn: ({
      id,
      request,
    }: { id: string; request: UpdateAcademicYearRequest }) =>
      firstValueFrom(this.service.updateAcademicYear(id, request)),
    onSuccess: () => {
      this.isModalOpen.set(false);
      this.resetForm();
      this.query.refetch();
      this.toast.success(
        'academicYears.messages.updated',
        'academicYears.messages.updatedDetail',
      );
    },
    onError: (err: unknown) => {
      this.handleError(err);
    },
  }));

  readonly deleteMutation = injectMutation(() => ({
    mutationFn: (id: string) =>
      firstValueFrom(this.service.deleteAcademicYear(id)),
    onSuccess: () => {
      this.query.refetch();
      this.toast.success(
        'academicYears.messages.deleted',
        'academicYears.messages.deletedDetail',
      );
    },
    onError: (err: unknown) => {
      this.handleError(err);
    },
  }));

  readonly items = computed(() => this.query.data() ?? []);
  readonly isLoading = computed(() => this.query.isLoading());

  openCreate(): void {
    this.isEditMode.set(false);
    this.editingId.set(null);
    this.resetForm();
    this.isModalOpen.set(true);
  }

  openEdit(item: AcademicYear): void {
    this.isEditMode.set(true);
    this.editingId.set(item.id);
    this.formData.set({
      yearName: item.yearName,
      startDate: item.startDate,
      endDate: item.endDate,
      isCurrent: item.isCurrent,
    });
    this.isModalOpen.set(true);
  }

  deleteItem(item: AcademicYear): void {
    if (!confirm('academicYears.messages.confirmDelete')) {
      return;
    }
    this.deleteMutation.mutate(item.id);
  }

  onSubmit(): void {
    const form = this.formData();
    if (this.isEditMode() && this.editingId()) {
      this.updateMutation.mutate({
        id: this.editingId()!,
        request: {
          yearName: form.yearName,
          startDate: form.startDate,
          endDate: form.endDate,
          isCurrent: form.isCurrent,
        },
      });
    } else {
      this.createMutation.mutate({
        yearName: form.yearName,
        startDate: form.startDate,
        endDate: form.endDate,
        isCurrent: form.isCurrent,
      });
    }
  }

  resetForm(): void {
    this.formData.set({
      yearName: '',
      startDate: '',
      endDate: '',
      isCurrent: true,
    });
  }

  private handleError(err: unknown): void {
    const code = (err as { error?: { code?: string; details?: Record<string, unknown> } })?.error
      ?.code;
    const details = (err as { error?: { details?: Record<string, unknown> } })?.error
      ?.details;

    if (code === 'EMAIL_ALREADY_EXIST') {
      this.toast.error(
        'academicYears.messages.duplicate',
        'academicYears.messages.duplicateDetail',
      );
    } else if (details) {
      this.toast.error(
        'academicYears.messages.validationError',
        Object.values(details).join(', '),
      );
    } else {
      this.toast.error(
        'academicYears.messages.error',
        'academicYears.messages.errorDetail',
      );
    }
  }

  formatDate(dateStr: string | null | undefined): string {
    if (!dateStr) return '';
    const d = new Date(dateStr);
    if (isNaN(d.getTime())) return dateStr;
    return d.toISOString().split('T')[0];
  }
}