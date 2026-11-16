import { Component, inject, signal } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { injectMutation } from '@tanstack/angular-query-experimental';
import { TranslatePipe } from '@ngx-translate/core';

import { AuthService } from '../services/auth.service';
import { AuthStore } from '../../../store/auth.store';
import { LocaleService } from '../../../lib/locale.service';
import { isTenantSelectionResponse } from '../../../types/auth.types';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, TranslatePipe],
  templateUrl: './login.component.html',
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly authStore = inject(AuthStore);
  private readonly router = inject(Router);
  private readonly locale = inject(LocaleService);

  readonly errorMessage = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
  });

  readonly loginMutation = injectMutation(() => ({
    mutationFn: (values: { email: string; password: string }) =>
      firstValueFrom(this.authService.login(values.email, values.password)),
    onSuccess: (result) => {
      this.authStore.setLoginResult(result);
      if (isTenantSelectionResponse(result)) {
        void this.router.navigate(['/auth/select-tenant']);
      } else {
        void this.router.navigate(['/dashboard']);
      }
    },
    onError: (err: unknown) => {
      this.errorMessage.set(this.mapError(err));
    },
  }));

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.errorMessage.set(null);
    this.loginMutation.mutate(this.form.getRawValue());
  }

  toggleLang(): void {
    this.locale.setLanguage(this.locale.currentLang() === 'ar' ? 'en' : 'ar');
  }

  currentLangLabel(): string {
    return this.locale.currentLang() === 'ar' ? 'EN' : 'AR';
  }

  private mapError(err: unknown): string {
    const code = (err as { error?: { error?: { code?: string } } })?.error?.error?.code;
    if (code === 'INVALID_CREDENTIALS') return 'errors.INVALID_CREDENTIALS';
    if (code === 'NO_TENANT_MEMBERSHIP') return 'errors.NO_TENANT_MEMBERSHIP';
    return 'errors.GENERIC';
  }
}