import { Component, inject, signal, computed } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { injectQuery, injectMutation } from '@tanstack/angular-query-experimental';
import { TranslatePipe } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';

import { environment } from '../../../environments/environment';
import { ToastService } from '../../shared/services/toast.service';
import { ModalDialogComponent } from '../../shared/components/modal-dialog/modal-dialog.component';
import { AcademicYear } from '../../../types/academic.types';
import { Term, TermType, CreateTermRequest, UpdateTermRequest, mapTermFromApi } from '../types/term.types';
import { TermService } from '../services/term.service';

@Component({
  selector: 'app-terms-list',
  standalone: true,
  imports: [FormsModule, ReactiveFormsModule, TranslatePipe, ModalDialogComponent],
  templateUrl: './terms-list.component.html',
})
export class TermsListComponent {
  readonly service = inject(TermService);
  readonly toast = inject(ToastService);
  readonly http = inject(HttpClient);
  readonly apiUrl = environment.apiUrl;
  private readonly fb = inject(FormBuilder);

  readonly termForm: FormGroup = this.fb.group({
    academicYearId: ['', Validators.required],
    name: ['', Validators.required],
    termType: [TermType.First, Validators.required],
    startDate: ['', Validators.required],
    endDate: ['', Validators.required],
    isCurrent: [false],
  });

  readonly isModalOpen = signal<boolean>(false);
  readonly isEditMode = signal<boolean>(false);
  readonly editingId = signal<string | null>(null);

  readonly modalTitle = computed(() => (this.isEditMode() ? 'terms.actions.edit' : 'terms.actions.create'));

  // Academic years (for the term form selector)
  readonly academicYearQuery = injectQuery(() => ({
    queryKey: ['academic-years'],
    queryFn: async (): Promise<AcademicYear[]> => {
      const response = await firstValueFrom<{ data: AcademicYear[]; meta: unknown }>(
        this.http.get<{ data: AcademicYear[]; meta: unknown }>(`${this.apiUrl}/academic-years`, {
          params: { page: '1', pageSize: '500' },
        }),
      );
      return (response.data ?? []).map((year) => ({
        id: year.id,
        yearName: year.yearName,
        startDate: year.startDate,
        endDate: year.endDate,
        isCurrent: year.isCurrent,
      }));
    },
  }));

  readonly academicYears = computed<AcademicYear[]>(() => this.academicYearQuery.data() ?? []);

  // Query for list
  readonly query = injectQuery(() => ({
    queryKey: ['terms'],
    queryFn: async (): Promise<Term[]> => {
      const response = await firstValueFrom<{ data: Term[]; meta: { total: number } }>(
        this.http.get<{ data: Term[]; meta: { total: number } }>(`${this.apiUrl}/terms`, {
          params: { page: '1', pageSize: '50' },
        }),
      );
      return (response.data ?? []).map((item) => mapTermFromApi(item));
    },
  }));

  readonly items = computed(() => this.query.data() ?? []);
  readonly isLoading = computed(() => this.query.isLoading());

  readonly createMutation = injectMutation(() => ({
    mutationFn: (request: CreateTermRequest) => firstValueFrom(this.service.createTerm(request)),
    onSuccess: () => {
      this.isModalOpen.set(false);
      this.resetForm();
      this.query.refetch();
      this.toast.success('terms.messages.created', 'terms.messages.createdDetail');
    },
    onError: (err: unknown) => {
      this.handleError(err);
    },
  }));

  readonly updateMutation = injectMutation(() => ({
    mutationFn: ({ id, request }: { id: string; request: UpdateTermRequest }) =>
      firstValueFrom(this.service.updateTerm(id, request)),
    onSuccess: () => {
      this.isModalOpen.set(false);
      this.resetForm();
      this.query.refetch();
      this.toast.success('terms.messages.updated', 'terms.messages.updatedDetail');
    },
    onError: (err: unknown) => {
      this.handleError(err);
    },
  }));

  readonly deleteMutation = injectMutation(() => ({
    mutationFn: (id: string) => firstValueFrom(this.service.deleteTerm(id)),
    onSuccess: () => {
      this.query.refetch();
      this.toast.success('terms.messages.deleted', 'terms.messages.deletedDetail');
    },
    onError: (err: unknown) => {
      this.handleError(err);
    },
  }));

  openCreate(): void {
    this.isEditMode.set(false);
    this.editingId.set(null);
    this.termForm.reset({
      academicYearId: '',
      name: '',
      termType: TermType.First,
      startDate: '',
      endDate: '',
      isCurrent: false,
    });
    this.isModalOpen.set(true);
  }

  openEdit(item: Term): void {
    this.isEditMode.set(true);
    this.editingId.set(item.id);
    this.termForm.setValue({
      academicYearId: item.academicYearId,
      name: item.name,
      termType: item.termType,
      startDate: item.startDate,
      endDate: item.endDate,
      isCurrent: item.isCurrent,
    });
    this.isModalOpen.set(true);
  }

  deleteItem(item: Term): void {
    if (!confirm('terms.messages.confirmDelete')) {
      return;
    }
    this.deleteMutation.mutate(item.id);
  }

  onSubmit(): void {
    if (this.termForm.invalid) {
      this.termForm.markAllAsTouched();
      return;
    }
    const form = this.termForm.value;
    const payload = {
      academicYearId: String(form.academicYearId ?? ''),
      name: String(form.name ?? ''),
      termType: Number(form.termType ?? TermType.First),
      startDate: String(form.startDate ?? ''),
      endDate: String(form.endDate ?? ''),
      isCurrent: !!form.isCurrent,
    };
    if (this.isEditMode() && this.editingId()) {
      this.updateMutation.mutate({
        id: this.editingId()!,
        request: {
          name: payload.name,
          termType: payload.termType,
          startDate: payload.startDate,
          endDate: payload.endDate,
          isCurrent: payload.isCurrent,
        },
      });
    } else {
      this.createMutation.mutate(payload);
    }
  }

  resetForm(): void {
    this.termForm.reset({
      academicYearId: '',
      name: '',
      termType: TermType.First,
      startDate: '',
      endDate: '',
      isCurrent: false,
    });
  }

  private handleError(err: unknown): void {
    const code = (err as { error?: { code?: string; details?: Record<string, unknown> } })?.error
      ?.code;
    const details = (err as { error?: { details?: Record<string, unknown> } })?.error?.details;

    if (code === 'ACADEMIC_YEAR_NOT_FOUND') {
      this.toast.error('terms.messages.error', 'terms.messages.errorDetail');
    } else if (details) {
      this.toast.error('terms.messages.validationError', Object.values(details).join(', '));
    } else {
      this.toast.error('terms.messages.error', 'terms.messages.errorDetail');
    }
  }

  formatDate(dateStr: string | null | undefined): string {
    if (!dateStr) return '';
    const d = new Date(dateStr);
    if (isNaN(d.getTime())) return dateStr;
    return d.toISOString().split('T')[0];
  }
}
