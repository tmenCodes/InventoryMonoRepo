import { Component, input, signal } from '@angular/core';

@Component({
  selector: 'app-item-id',
  imports: [],
  templateUrl: './item-id.html',
  styleUrl: './item-id.css',
})
export class ItemId {
  value = input.required<string>();

  copied = signal(false);

  async copy(event: MouseEvent): Promise<void> {
    event.stopPropagation();

    await navigator.clipboard.writeText(this.value());

    this.copied.set(true);
    setTimeout(() => this.copied.set(false), 1500);
  }
}
