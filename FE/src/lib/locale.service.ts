import { Injectable, signal, effect, inject } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

@Injectable({ providedIn: 'root' })
export class LocaleService {
  private readonly translate = inject(TranslateService);
  readonly currentLang = signal<'ar' | 'en'>('ar');

  constructor() {
    // Restore persisted language or default to Arabic
    const saved = this.getSavedLang();
    const lang: 'ar' | 'en' = saved === 'en' ? 'en' : 'ar';
    this.currentLang.set(lang);

    this.translate.setFallbackLang('en');
    this.translate.use(lang);
    this.applyDirection(lang);

    effect(() => {
      const current = this.currentLang();
      this.translate.use(current);
      this.applyDirection(current);
      this.persistLang(current);
    });
  }

  setLanguage(lang: 'ar' | 'en'): void {
    this.currentLang.set(lang);
  }

  private applyDirection(lang: 'ar' | 'en'): void {
    const html = document.documentElement;
    html.lang = lang;
    html.dir = lang === 'ar' ? 'rtl' : 'ltr';
  }

  private getSavedLang(): 'ar' | 'en' | null {
    try {
      const raw = localStorage.getItem('sms-lang');
      return raw === 'en' ? 'en' : raw === 'ar' ? 'ar' : null;
    } catch {
      return null;
    }
  }

  private persistLang(lang: 'ar' | 'en'): void {
    try {
      localStorage.setItem('sms-lang', lang);
    } catch {
      // ignore storage errors
    }
  }
}