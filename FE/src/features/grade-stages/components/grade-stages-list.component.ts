import { Component, inject, signal, computed } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { injectQuery, injectMutation } from '@tanstack/angular-query-experimental';
import { TranslatePipe } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';

import { environment } from '../../../environments/environment';
import { ToastService } from '../../shared/services/toast.service';
import { ModalDialogComponent } from '../../shared/components/modal-dialog/modal-dialog.component';
import { GradeStage, GradeStageType, CreateGradeStageRequest, UpdateGradeStageRequest, mapGradeStageFromApi } from '../types/grade-stage.types';
import { GradeStageService } from '../services/grade-stage.service';

interface GradeStageFormData {
  nameAr: string;
  nameEn: string;
  stageCode: string;
  stage: GradeStageType;
  order: number;
}

@Component({
  selector: 'app-grade-stages-list',
  standalone: true,
  imports: [FormsModule, TranslatePipe, ModalDialogComponent],
  templateUrl: './grade-stages-list.component.html',
})
export class GradeStagesListComponent {
  readonly service = inject(GradeStageService);
  readonly toast = inject(ToastService);
  readonly http = inject(HttpClient);
  readonly apiUrl = environment.apiUrl;

  readonly isModalOpen = signal<boolean>(false);
  readonly isEditMode = signal<boolean>(false);
  readonly editingId = signal<string | null>(null);

  readonly formData = signal<GradeStageFormData>({
    nameAr: '',
    nameEn: '',
    stageCode: '',
    stage: GradeStageType.Primary,
    order: 1,
  });

  readonly modalTitle = computed(() => (this.isEditMode() ? 'gradeStages.actions.edit' : 'gradeStages.actions.create'));

  readonly query = injectQuery(() => ({
    queryKey: ['grade-stages'],
    queryFn: async (): Promise<GradeStage[]> => {
      const stages = await firstValueFrom(this.service.listGradeStages());
      return stages;
    },
  }));

  readonly items = computed(() => this.query.data() ?? []);
  readonly isLoading = computed(() => this.query.isLoading());

  readonly createMutation = injectMutation(() => ({
    mutationFn: (request: CreateGradeStageRequest) => firstValueFrom(this.service.createGradeStage(request)),
    onSuccess: () => {
      this.isModalOpen.set(false);
      this.resetForm();
      this.query.refetch();
      this.toast.success('gradeStages.messages.created', 'gradeStages.messages.createdDetail');
    },
    onError: (err: unknown) => {
      this.handleError(err);
    },
  }));

  readonly updateMutation = injectMutation(() => ({
    mutationFn: ({ id, request }: { id: string; request: UpdateGradeStageRequest }) =>
      firstValueFrom(this.service.updateGradeStage(id, request)),
    onSuccess: () => {
      this.isModalOpen.set(false);
      this.resetForm();
      this.query.refetch();
      this.toast.success('gradeStages.messages.updated', 'gradeStages.messages.updatedDetail');
    },
    onError: (err: unknown) => {
      this.handleError(err);
    },
  }));

  readonly deleteMutation = injectMutation(() => ({
    mutationFn: (id: string) => firstValueFrom(this.service.deleteGradeStage(id)),
    onSuccess: () => {
      this.query.refetch();
      this.toast.success('gradeStages.messages.deleted', 'gradeStages.messages.deletedDetail');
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

  openEdit(item: GradeStage): void {
    this.isEditMode.set(true);
    this.editingId.set(item.id);
    this.formData.set({
      nameAr: item.nameAr,
      nameEn: item.nameEn,
      stageCode: item.stageCode,
      stage: item.stageType,
      order: item.order,
    });
    this.isModalOpen.set(true);
  }

  deleteItem(item: GradeStage): void {
    if (!confirm('gradeStages.messages.confirmDelete')) {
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
          nameAr: form.nameAr,
          nameEn: form.nameEn,
          stageCode: form.stageCode,
          stage: form.stage,
          order: form.order,
        },
      });
    } else {
      this.createMutation.mutate({
        nameAr: form.nameAr,
        nameEn: form.nameEn,
        stageCode: form.stageCode,
        stage: form.stage,
        order: form.order,
      });
    }
  }

  resetForm(): void {
    this.formData.set({
      nameAr: '',
      nameEn: '',
      stageCode: '',
      stage: GradeStageType.Primary,
      order: 1,
    });
  }

  private handleError(err: unknown): void {
    const code = (err as { error?: { code?: string; details?: Record<string, unknown> } })?.error
      ?.code;
    const details = (err as { error?: { details?: Record<string, unknown> } })?.error?.details;

    if (code === 'ACADEMIC_YEAR_NOT_FOUND') {
      this.toast.error('gradeStages.messages.error', 'gradeStages.messages.errorDetail');
    } else if (details) {
      this.toast.error('gradeStages.messages.validationError', Object.values(details).join(', '));
    } else {
      this.toast.error('gradeStages.messages.error', 'gradeStages.messages.errorDetail');
    }
  }
}
