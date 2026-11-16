import { Component, inject, signal, computed } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { injectQuery, injectMutation } from '@tanstack/angular-query-experimental';
import { TranslatePipe } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';

import { environment } from '../../../environments/environment';
import { ToastService } from '../../shared/services/toast.service';
import { ModalDialogComponent } from '../../shared/components/modal-dialog/modal-dialog.component';
import { GradeLevel } from '../types/grade-level.types';
import { GradeLevelService } from '../services/grade-level.service';
import { GradeStage } from '../../grade-stages/types/grade-stage.types';
import { GradeStageService } from '../../grade-stages/services/grade-stage.service';
import { CreateGradeLevelRequest, UpdateGradeLevelRequest, mapGradeLevelFromApi } from '../types/grade-level.types';

interface GradeLevelFormData {
  gradeStageId: string;
  nameAr: string;
  nameEn: string;
  levelNumber: number;
}

@Component({
  selector: 'app-grade-levels-list',
  standalone: true,
  imports: [FormsModule, TranslatePipe, ModalDialogComponent],
  templateUrl: './grade-levels-list.component.html',
})
export class GradeLevelsListComponent {
  readonly gradeLevelService = inject(GradeLevelService);
  readonly gradeStageService = inject(GradeStageService);
  readonly toast = inject(ToastService);
  readonly http = inject(HttpClient);
  readonly apiUrl = environment.apiUrl;

  readonly isModalOpen = signal<boolean>(false);
  readonly isEditMode = signal<boolean>(false);
  readonly editingId = signal<string | null>(null);

  readonly formData = signal<GradeLevelFormData>({
    gradeStageId: '',
    nameAr: '',
    nameEn: '',
    levelNumber: 1,
  });

  readonly modalTitle = computed(() => (this.isEditMode() ? 'gradeLevels.actions.edit' : 'gradeLevels.actions.create'));

  readonly gradeStages = injectQuery(() => ({
    queryKey: ['grade-stages'],
    queryFn: async (): Promise<GradeStage[]> => {
      const stages = await firstValueFrom(this.gradeStageService.listGradeStages());
      return stages;
    },
  }));

  readonly gradeLevels = injectQuery(() => ({
    queryKey: ['grade-levels'],
    queryFn: async (): Promise<GradeLevel[]> => {
      const levels = await firstValueFrom(
        this.gradeLevelService.listGradeLevels(this.formData().gradeStageId || undefined),
      );
      return levels;
    },
  }));

  readonly items = computed(() => this.gradeLevels.data() ?? []);
  readonly isLoading = computed(() => this.gradeLevels.isLoading());
  readonly stages = computed(() => this.gradeStages.data() ?? []);

  readonly createMutation = injectMutation(() => ({
    mutationFn: (request: CreateGradeLevelRequest) => firstValueFrom(this.gradeLevelService.createGradeLevel(request)),
    onSuccess: () => {
      this.isModalOpen.set(false);
      this.resetForm();
      this.gradeLevels.refetch();
      this.toast.success('gradeLevels.messages.created', 'gradeLevels.messages.createdDetail');
    },
    onError: (err: unknown) => {
      this.handleError(err);
    },
  }));

  readonly updateMutation = injectMutation(() => ({
    mutationFn: ({ id, request }: { id: string; request: UpdateGradeLevelRequest }) =>
      firstValueFrom(this.gradeLevelService.updateGradeLevel(id, request)),
    onSuccess: () => {
      this.isModalOpen.set(false);
      this.resetForm();
      this.gradeLevels.refetch();
      this.toast.success('gradeLevels.messages.updated', 'gradeLevels.messages.updatedDetail');
    },
    onError: (err: unknown) => {
      this.handleError(err);
    },
  }));

  readonly deleteMutation = injectMutation(() => ({
    mutationFn: (id: string) => firstValueFrom(this.gradeLevelService.deleteGradeLevel(id)),
    onSuccess: () => {
      this.gradeLevels.refetch();
      this.toast.success('gradeLevels.messages.deleted', 'gradeLevels.messages.deletedDetail');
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

  openEdit(item: GradeLevel): void {
    this.isEditMode.set(true);
    this.editingId.set(item.id);
    this.formData.set({
      gradeStageId: item.gradeStageId,
      nameAr: item.nameAr,
      nameEn: item.nameEn,
      levelNumber: item.levelNumber,
    });
    this.isModalOpen.set(true);
  }

  deleteItem(item: GradeLevel): void {
    if (!confirm('gradeLevels.messages.confirmDelete')) {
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
          levelNumber: form.levelNumber,
        },
      });
    } else {
      this.createMutation.mutate({
        gradeStageId: form.gradeStageId,
        nameAr: form.nameAr,
        nameEn: form.nameEn,
        levelNumber: form.levelNumber,
      });
    }
  }

  resetForm(): void {
    this.formData.set({
      gradeStageId: '',
      nameAr: '',
      nameEn: '',
      levelNumber: 1,
    });
  }

  private handleError(err: unknown): void {
    const code = (err as { error?: { code?: string; details?: Record<string, unknown> } })?.error
      ?.code;
    const details = (err as { error?: { details?: Record<string, unknown> } })?.error?.details;

    if (code === 'ACADEMIC_YEAR_NOT_FOUND') {
      this.toast.error('gradeLevels.messages.error', 'gradeLevels.messages.errorDetail');
    } else if (details) {
      this.toast.error('gradeLevels.messages.validationError', Object.values(details).join(', '));
    } else {
      this.toast.error('gradeLevels.messages.error', 'gradeLevels.messages.errorDetail');
    }
  }
}
