import { Component, input, output } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-modal-dialog',
  standalone: true,
  imports: [TranslatePipe],
  templateUrl: './modal-dialog.component.html',
  host: {
    '(document:keydown.escape)': 'onEscape()',
  },
})
export class ModalDialogComponent {
  readonly open = input<boolean>(false);
  readonly title = input<string>('');
  readonly showClose = input<boolean>(true);

  readonly close = output<void>();

  onClose(): void {
    this.close.emit();
  }

  onEscape(): void {
    if (this.open()) {
      this.onClose();
    }
  }
}