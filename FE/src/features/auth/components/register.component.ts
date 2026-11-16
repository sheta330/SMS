import { Component, inject, signal } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { injectMutation } from '@tanstack/angular-query-experimental';
import { TranslatePipe } from '@ngx-translate/core';
import { z } from 'zod';

import { AuthService } from '../services/auth.service';
import { AuthStore } from '../../../store/auth.store';
import { LinkingCodeRole } from '../../../types/auth.types';
import { LocaleService } from '../../../lib/locale.service';

const registerSchema = z.object({
  email: z.string().email(),
  password: z.string().min(8),
  fullName: z.string().min(1).max(200),
  phoneNumber: z.string().optional(),
  role: z.number(),
});

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, TranslatePipe],
  templateUrl: './register.component.html',
})
export class RegisterComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly authStore = inject(AuthStore);
  private readonly router = inject(Router);
  private readonly locale = inject(LocaleService);

  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
    fullName: ['', [Validators.required, Validators.maxLength(200)]],
    phoneNumber: [''],
    role: [LinkingCodeRole.Student as number, [Validators.required]],
  });

  readonly registerMutation = injectMutation(() => ({
    mutationFn: (values: {
      email: string;
      password: string;
      fullName: string;
      phoneNumber?: string;
      role: number;
    }) => {
      const parsed = registerSchema.safeParse(values);
      if (!parsed.success) {
        throw new Error('VALIDATION_ERROR');
      }
      return firstValueFrom(
        this.authService.selfRegister({
          email: values.email,
          password: values.password,
          fullName: values.fullName,
          phoneNumber: values.phoneNumber || undefined,
          role: values.role as LinkingCodeRole,
        }),
      );
    },
    onSuccess: (res: unknown) => {
      const userId = (res as { data: { userId: string } }).data.userId;
      const values = this.form.getRawValue();
      this.authStore.setUserProfile({
        id: userId,
        email: values.email,
        fullName: values.fullName,
        phoneNumber: values.phoneNumber || undefined,
      });
      this.successMessage.set('auth.registerSuccess');
      void this.router.navigate(['/login']);
    },
    onError: (err: unknown) => {
      const code = (err as { error?: { error?: { code?: string } } })?.error?.error?.code;
      if (code === 'EMAIL_ALREADY_EXIST') {
        this.errorMessage.set('errors.EMAIL_ALREADY_EXIST');
      } else {
        this.errorMessage.set('errors.GENERIC');
      }
    },
  }));

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.errorMessage.set(null);
    this.successMessage.set(null);
    this.registerMutation.mutate(this.form.getRawValue());
  }

  toggleLang(): void {
    this.locale.setLanguage(this.locale.currentLang() === 'ar' ? 'en' : 'ar');
  }

  currentLangLabel(): string {
    return this.locale.currentLang() === 'ar' ? 'EN' : 'AR';
  }
}