import { Component, OnDestroy, computed, signal } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App implements OnDestroy {
  private readonly initialSeconds = 10;
  private intervalId: ReturnType<typeof setInterval> | null = null;

  protected readonly remainingSeconds = signal(this.initialSeconds);
  protected readonly status = signal('Ready to start');
  protected readonly isRunning = signal(false);

  protected readonly formattedTime = computed(() => {
    const total = this.remainingSeconds();
    const minutes = Math.floor(total / 60);
    const seconds = total % 60;
    return `${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`;
  });

  startTimer(): void {
    if (this.isRunning()) {
      return;
    }

    if (this.remainingSeconds() === 0) {
      this.remainingSeconds.set(this.initialSeconds);
    }

    this.isRunning.set(true);
    this.status.set('Timer is running...');

    this.intervalId = setInterval(() => {
      const next = this.remainingSeconds() - 1;
      if (next <= 0) {
        this.remainingSeconds.set(0);
        this.clearTimer();
        this.status.set("Time's up!");
      } else {
        this.remainingSeconds.set(next);
      }
    }, 1000);
  }

  stopTimer(): void {
    if (!this.isRunning()) {
      return;
    }

    this.clearTimer();
    this.status.set('Timer stopped');
  }

  resetTimer(): void {
    this.clearTimer();
    this.remainingSeconds.set(this.initialSeconds);
    this.status.set('Ready to start');
  }

  ngOnDestroy(): void {
    this.clearTimer();
  }

  private clearTimer(): void {
    if (this.intervalId !== null) {
      clearInterval(this.intervalId);
      this.intervalId = null;
    }
    this.isRunning.set(false);
  }
}
