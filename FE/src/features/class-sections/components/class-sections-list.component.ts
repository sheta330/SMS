import { Component, inject, signal, computed } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { injectQuery, injectMutation } from '@tanstack/angular-query-experimental';
import { TranslatePipe } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';

import { environment } from '../../../environments/environment';
import { ToastService } from '../../shared/services/toast.service';
import { ModalDialogComponent } from '../../shared/components/modal-dialog/modal-dialog.component';
import { AuthStore } from '../../../store/auth.store';
import { AcademicYear } from '../../../types/academic.types';
import { GradeLevel } from '../../grade-levels/types/grade-level.types';
import { GradeStage } from '../../grade-stages/types/grade-stage.types';
import { ClassSection, CreateClassSectionRequest, UpdateClassSectionRequest, mapClassSectionFromApi } from '../types/class-section.types';
import { ClassSectionService } from '../services/class-section.service';
import { GradeLevelService } from '../../grade-levels/services/grade-level.service';
import { GradeStageService } from '../../grade-stages/services/grade-stage.service';

interface ClassSectionFormData {
  gradeLevelId: string;
  academicYearId: string;
  name: string;
  capacity: number;
  isActive: boolean;
}

@Component({
  selector: 'app-class-sections-list',
  standalone: true,
  imports: [FormsModule, TranslatePipe, ModalDialogComponent],
  templateUrl: './class-sections-list.component.html',
})
export class ClassSectionsListComponent {
  readonly classSectionService = inject(ClassSectionService);
  readonly authStore = inject(AuthStore);
  readonly gradeLevelService = inject(GradeLevelService);
  readonly toast = inject(ToastService);
  readonly http = inject(HttpClient);
  readonly apiUrl = environment.apiUrl;

  readonly tenantId = computed(() => this.authStore.activeTenantId() ?? '');

  readonly isModalOpen = signal<boolean>(false);
  readonly isEditMode = signal<boolean>(false);
  readonly editingId = signal<string | null>(null);

  readonly formData = signal<ClassSectionFormData>({
    gradeLevelId: '',
    academicYearId: '',
    name: '',
    capacity: 0,
    isActive: true,
  });

  readonly modalTitle = computed(() => (this.isEditMode() ? 'classSections.actions.edit' : 'classSections.actions.create'));

  readonly academicYears = injectQuery(() => ({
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

  readonly gradeLevels = injectQuery(() => ({
    queryKey: ['grade-levels'],
    queryFn: async (): Promise<GradeLevel[]> => {
      const levels = await firstValueFrom(this.gradeLevelService.listGradeLevels());
      return levels;
    },
  }));

  readonly classSections = injectQuery(() => ({
    queryKey: ['class-sections'],
    queryFn: async (): Promise<ClassSection[]> => {
      const sections = await firstValueFrom(
        this.classSectionService.listClassSections(this.tenantId(), {
          academicYearId: this.formData().academicYearId || undefined,
        }),
      );
      return sections;
    },
  }));

  readonly items = computed(() => this.classSections.data() ?? []);
  readonly isLoading = computed(() => this.classSections.isLoading());
  readonly years = computed(() => this.academicYears.data() ?? []);
  readonly levels = computed(() => this.gradeLevels.data() ?? []);

  readonly createMutation = injectMutation(() => ({
    mutationFn: (request: CreateClassSectionRequest) =>
      firstValueFrom(this.classSectionService.createClassSection(this.tenantId(), request)),
    onSuccess: () => {
      this.isModalOpen.set(false);
      this.resetForm();
      this.classSections.refetch();
      this.toast.success('classSections.messages.created', 'classSections.messages.createdDetail');
    },
    onError: (err: unknown) => {
      this.handleError(err);
    },
  }));

  readonly updateMutation = injectMutation(() => ({
    mutationFn: ({ id, request }: { id: string; request: UpdateClassSectionRequest }) =>
      firstValueFrom(this.classSectionService.updateClassSection(this.tenantId(), id, request)),
    onSuccess: () => {
      this.isModalOpen.set(false);
      this.resetForm();
      this.classSections.refetch();
      this.toast.success('classSections.messages.updated', 'classSections.messages.updatedDetail');
    },
    onError: (err: unknown) => {
      this.handleError(err);
    },
  }));

  readonly deleteMutation = injectMutation(() => ({
    mutationFn: (id: string) => firstValueFrom(this.classSectionService.deleteClassSection(this.tenantId(), id)),
    onSuccess: () => {
      this.classSections.refetch();
      this.toast.success('classSections.messages.deleted', 'classSections.messages.deletedDetail');
    },
    onError: (err: unknown) => {
      this.handleError(err);
    },
  }));

  openCreate(): void {
    this.isEditMode.set(false);
    this.editingId.set(null);
    this.resetForm();
    this.isModalOpen.set(true);
  }

  openEdit(item: ClassSection): void {
    this.isEditMode.set(true);
    this.editingId.set(item.id);
    this.formData.set({
      gradeLevelId: item.gradeLevelId,
      academicYearId: item.academicYearId,
      name: item.name,
      capacity: item.capacity,
      isActive: item.isActive,
    });
    this.isModalOpen.set(true);
  }

  deleteItem(item: ClassSection): void {
    if (!confirm('classSections.messages.confirmDelete')) {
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
          name: form.name,
          capacity: form.capacity,
          isActive: form.isActive,
        },
      });
    } else {
      this.createMutation.mutate({
        gradeLevelId: form.gradeLevelId,
        academicYearId: form.academicYearId,
        name: form.name,
        capacity: form.capacity,
        isActive: form.isActive,
      });
    }
  }

  resetForm(): void {
    this.formData.set({
      gradeLevelId: '',
      academicYearId: '',
      name: '',
      capacity: 0,
      isActive: true,
    });
  }

  private handleError(err: unknown): void {
    const code = (err as { error?: { code?: string; details?: Record<string, unknown> } })?.error
      ?.code;
    const details = (err as { error?: { details?: Record<string, unknown> } })?.error?.details;

    if (code === 'ACADEMIC_YEAR_NOT_FOUND') {
      this.toast.error('classSections.messages.error', 'classSections.messages.errorDetail');
    } else if (details) {
      this.toast.error('classSections.messages.validationError', Object.values(details).join(', '));
    } else {
      this.toast.error('classSections.messages.error', 'classSections.messages.errorDetail');
    }
  }
}
