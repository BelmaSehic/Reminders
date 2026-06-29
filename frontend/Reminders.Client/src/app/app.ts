import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Reminder } from './models/reminder.model';
import { ReminderService } from './services/reminder.service';

@Component({
  selector: 'app-root',
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit, OnDestroy {
  reminders: Reminder[] = [];

  message = '';
  sendAt = '';
  email = '';

  isLoading = false;
  errorMessage = '';
  successMessage = '';

  /** Ticking reference clock — the frame every reminder's countdown resolves against. */
  now = new Date();
  private clockId: ReturnType<typeof setInterval> | undefined;

  constructor(private reminderService: ReminderService) {}

  ngOnInit(): void {
    this.loadReminders();
    this.clockId = setInterval(() => (this.now = new Date()), 1000);
  }

  ngOnDestroy(): void {
    if (this.clockId) {
      clearInterval(this.clockId);
    }
  }

  // --- data ----------------------------------------------------------------

  loadReminders(): void {
    this.reminderService.getReminders().subscribe({
      next: (reminders) => (this.reminders = reminders),
      error: () =>
        (this.errorMessage = "Couldn't reach the API. Make sure the backend is running.")
    });
  }

  createReminder(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (!this.message.trim()) {
      this.errorMessage = 'Add a message before scheduling.';
      return;
    }

    if (!this.sendAt) {
      this.errorMessage = 'Pick a date and time to send.';
      return;
    }

    const sendAtUtc = new Date(this.sendAt).toISOString();
    this.isLoading = true;

    this.reminderService
      .createReminder({
        message: this.message.trim(),
        sendAt: sendAtUtc,
        email: this.email.trim() || null
      })
      .subscribe({
        next: () => {
          this.successMessage = 'Reminder scheduled.';
          this.message = '';
          this.sendAt = '';
          this.email = '';
          this.isLoading = false;
          this.loadReminders();
        },
        error: (error) => {
          this.errorMessage = error?.error?.error || 'Could not schedule the reminder.';
          this.isLoading = false;
        }
      });
  }

  refresh(): void {
    this.errorMessage = '';
    this.loadReminders();
  }

  // --- derived view state --------------------------------------------------

  get scheduledCount(): number {
    return this.reminders.filter((r) => r.status === 'Scheduled').length;
  }

  get sentCount(): number {
    return this.reminders.filter((r) => r.status === 'Sent').length;
  }

  /** Wall-clock time in Bosnia and Herzegovina (Europe/Sarajevo), independent of the host TZ. */
  get clockTime(): string {
    return new Intl.DateTimeFormat('en-GB', {
      timeZone: 'Europe/Sarajevo',
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit',
      hour12: false
    }).format(this.now);
  }

  get clockDate(): string {
    return new Intl.DateTimeFormat('en-CA', {
      timeZone: 'Europe/Sarajevo',
      year: 'numeric',
      month: '2-digit',
      day: '2-digit'
    }).format(this.now);
  }

  // --- send-at helpers (intuitive scheduling) ------------------------------

  /** Quick presets relative to now, e.g. "+1h". Fills the datetime field for the user. */
  quickIn(minutes: number): void {
    const d = new Date(this.now.getTime() + minutes * 60_000);
    d.setSeconds(0, 0);
    this.sendAt = this.toLocalInput(d);
  }

  /** Next occurrence of a given local hour (today if still ahead, otherwise tomorrow). */
  quickAt(hour: number): void {
    const d = new Date(this.now);
    d.setHours(hour, 0, 0, 0);
    if (d.getTime() <= this.now.getTime()) {
      d.setDate(d.getDate() + 1);
    }
    this.sendAt = this.toLocalInput(d);
  }

  /** Human preview of the chosen time: when it fires + the UTC value that gets stored. */
  get sendPreview(): string | null {
    if (!this.sendAt) {
      return null;
    }
    const d = new Date(this.sendAt);
    if (isNaN(d.getTime())) {
      return null;
    }
    const diff = d.getTime() - this.now.getTime();
    const when = diff <= 0 ? 'in the past' : `fires in ${this.humanize(diff)}`;
    return `${when} · stored as ${this.stamp(d.toISOString())}`;
  }

  /** Format a Date as the local "YYYY-MM-DDTHH:mm" string a datetime-local input expects. */
  private toLocalInput(d: Date): string {
    return (
      `${d.getFullYear()}-${this.pad(d.getMonth() + 1)}-${this.pad(d.getDate())}` +
      `T${this.pad(d.getHours())}:${this.pad(d.getMinutes())}`
    );
  }

  /** Render a timestamp as compact ISO-8601 UTC (drops fractional seconds, keeps the Z). */
  stamp(iso: string | null): string {
    if (!iso) {
      return '—';
    }
    const d = new Date(iso);
    if (isNaN(d.getTime())) {
      return iso;
    }
    return (
      `${d.getUTCFullYear()}-${this.pad(d.getUTCMonth() + 1)}-${this.pad(d.getUTCDate())}` +
      `T${this.pad(d.getUTCHours())}:${this.pad(d.getUTCMinutes())}:${this.pad(d.getUTCSeconds())}Z`
    );
  }

  channel(r: Reminder): string {
    return r.email && r.email.trim() ? r.email : 'console';
  }

  /** A scheduled reminder whose time has passed but hasn't been delivered yet. */
  isDue(r: Reminder): boolean {
    return r.status === 'Scheduled' && new Date(r.sendAt).getTime() - this.now.getTime() <= 0;
  }

  relative(r: Reminder): string {
    if (r.status === 'Sent') {
      const ref = r.sentAt ? new Date(r.sentAt).getTime() : new Date(r.sendAt).getTime();
      return `delivered ${this.humanize(this.now.getTime() - ref)} ago`;
    }
    if (r.status === 'Failed') {
      return 'delivery failed';
    }
    const diff = new Date(r.sendAt).getTime() - this.now.getTime();
    return diff <= 0 ? 'due now' : `in ${this.humanize(diff)}`;
  }

  private humanize(ms: number): string {
    const s = Math.max(0, Math.floor(ms / 1000));
    const d = Math.floor(s / 86400);
    const h = Math.floor((s % 86400) / 3600);
    const m = Math.floor((s % 3600) / 60);
    const sec = s % 60;
    if (d > 0) return `${d}d ${h}h`;
    if (h > 0) return `${h}h ${m}m`;
    if (m > 0) return `${m}m ${sec}s`;
    return `${sec}s`;
  }

  private pad(n: number): string {
    return n.toString().padStart(2, '0');
  }
}
