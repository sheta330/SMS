import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';

import { LocaleService } from '../lib/locale.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  constructor() {
    inject(LocaleService);
  }
}