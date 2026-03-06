import { Injectable, computed, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class LoadingService {
  private readonly _counter = signal(0);

  readonly isLoading = computed(() => this._counter() > 0);
  readonly pendingCount = computed(() => this._counter());

  increment(): void {
    this._counter.update(v => v + 1);
  }

  decrement(): void {
    this._counter.update(v => (v > 0 ? v - 1 : 0));
  }

  reset(): void {
    this._counter.set(0);
  }
}
