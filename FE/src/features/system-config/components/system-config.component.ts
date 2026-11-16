import { Component } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-system-config',
  standalone: true,
  imports: [TranslatePipe],
  template: `
    <div class="p-6">
      <h1 class="text-xl font-bold text-gray-900 mb-4">{{ 'sidebar.items.systemConfig' | translate }}</h1>
      <div class="bg-white rounded-lg shadow-md p-6">
        <p class="text-gray-600">{{ 'sidebar.items.systemConfig' | translate }} content goes here.</p>
      </div>
    </div>
  `,
})
export class SystemConfigComponent {}