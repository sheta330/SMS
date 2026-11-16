import { Component } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-classrooms',
  standalone: true,
  imports: [TranslatePipe],
  template: `
    <div class="p-6">
      <h1 class="text-xl font-bold text-gray-900 mb-4">{{ 'sidebar.items.classroomsGrades' | translate }}</h1>
      <div class="bg-white rounded-lg shadow-md p-6">
        <p class="text-gray-600">{{ 'sidebar.items.classroomsGrades' | translate }} content goes here.</p>
      </div>
    </div>
  `,
})
export class ClassroomsComponent {}