import { Component, inject, signal } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { injectMutation } from '@tanstack/angular-query-experimental';
import { TranslatePipe } from '@ngx-translate/core';
import { z } from 'zod';

import { AuthService } from '../../auth/services/auth.service';
import { AuthStore } from '../../../store/auth.store';
import { LocaleService } from '../../../lib/locale.service';
import { InstitutionRegisterResponse, mapInstitutionRegisterRequest } from '../../../types/auth.types';

const slugRegex = /^[a-z0-9]+(?:-[a-z0-9]+)*$/;

const onboardingSchema = z.object({
  institutionName: z.string().min(1).max(200),
  slug: z.string().min(1).max(100).regex(slugRegex, {
    message: 'Slug must be lowercase alphanumeric with hyphens only (e.g., "my-school").',
  }),
  adminEmail: z.string().email(),
  adminPassword: z.string().min(8),
  adminFullName: z.string().min(1).max(200),
});

@Component({
  selector: 'app-organization-onboarding',
  standalone: true,
  imports: [ReactiveFormsModule, TranslatePipe],
  templateUrl: './organization-onboarding.component.html',
})
export class OrganizationOnboardingComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly authStore = inject(AuthStore);
  readonly router = inject(Router);
  private readonly locale = inject(LocaleService);

  readonly step = signal<'org' | 'admin' | 'success'>('org');
  readonly errorMessage = signal<string | null>(null);
  readonly submitting = signal<boolean>(false);

  readonly form = this.fb.nonNullable.group({
    institutionName: ['', [Validators.required, Validators.maxLength(200)]],
    slug: ['', [Validators.required, Validators.maxLength(100), Validators.pattern(slugRegex)]],
    adminEmail: ['', [Validators.required, Validators.email]],
    adminPassword: ['', [Validators.required, Validators.minLength(8)]],
    adminFullName: ['', [Validators.required, Validators.maxLength(200)]],
  });

  readonly onboardingMutation = injectMutation(() => ({
    mutationFn: () => {
      const parsed = onboardingSchema.safeParse(this.form.getRawValue());
      if (!parsed.success) {
        throw new Error('VALIDATION_ERROR');
      }
      const payload = mapInstitutionRegisterRequest(this.form.getRawValue());
      return firstValueFrom(this.authService.registerInstitution(payload));
    },
    onSuccess: (res: unknown) => {
      const data = (res as { data: InstitutionRegisterResponse }).data;
      this.authStore.setInstitutionRegisterResult(data);
      this.submitting.set(false);
      this.step.set('success');
      void this.router.navigate(['/dashboard']);
    },
    onError: (err: unknown) => {
      this.submitting.set(false);
      const code = (err as { error?: { error?: { code?: string } } })?.error?.error?.code;
      if (code === 'SLUG_ALREADY_EXIST') {
        this.errorMessage.set('errors.SLUG_ALREADY_EXIST');
      } else if (code === 'EMAIL_ALREADY_EXIST') {
        this.errorMessage.set('errors.EMAIL_ALREADY_EXIST');
      } else {
        this.errorMessage.set('errors.GENERIC');
      }
    },
  }));

  nextStep(): void {
    if (this.step() === 'org') {
      this.step.set('admin');
    }
  }

  prevStep(): void {
    if (this.step() === 'admin') {
      this.step.set('org');
    }
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.errorMessage.set(null);
    this.submitting.set(true);
    this.onboardingMutation.mutate();
  }

  toggleLang(): void {
    this.locale.setLanguage(this.locale.currentLang() === 'ar' ? 'en' : 'ar');
  }

  currentLangLabel(): string {
    return this.locale.currentLang() === 'ar' ? 'EN' : 'AR';
  }

  get isOrgStep(): boolean {
    return this.step() === 'org';
  }

  get isAdminStep(): boolean {
    return this.step() === 'admin';
  }

  get isSuccessStep(): boolean {
    return this.step() === 'success';
  }

  get institutionNameError(): string | null {
    const control = this.form.get('institutionName');
    if (control?.errors && control.touched) {
      if (control.errors['required']) return 'organizations.errors.required';
      if (control.errors['maxlength']) return 'organizations.errors.maxLength';
    }
    return null;
  }

  get slugError(): string | null {
    const control = this.form.get('slug');
    if (control?.errors && control.touched) {
      if (control.errors['required']) return 'organizations.errors.required';
      if (control.errors['maxlength']) return 'organizations.errors.maxLength';
      if (control.errors['pattern']) return 'organizations.errors.invalidSlug';
    }
    return null;
  }

  get adminEmailError(): string | null {
    const control = this.form.get('adminEmail');
    if (control?.errors && control.touched) {
      if (control.errors['required']) return 'organizations.errors.required';
      if (control.errors['email']) return 'organizations.errors.invalidEmail';
    }
    return null;
  }

  get adminPasswordError(): string | null {
    const control = this.form.get('adminPassword');
    if (control?.errors && control.touched) {
      if (control.errors['required']) return 'organizations.errors.required';
      if (control.errors['minlength']) return 'organizations.errors.passwordTooShort';
    }
    return null;
  }

  get adminFullNameError(): string | null {
    const control = this.form.get('adminFullName');
    if (control?.errors && control.touched) {
      if (control.errors['required']) return 'organizations.errors.required';
      if (control.errors['maxlength']) return 'organizations.errors.maxLength';
    }
    return null;
  }
}