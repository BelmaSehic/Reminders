import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateReminderRequest, Reminder } from '../models/reminder.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ReminderService {
  private readonly apiUrl = `${environment.apiBaseUrl}/reminders`;

  constructor(private http: HttpClient) {}

  getReminders(): Observable<Reminder[]> {
    return this.http.get<Reminder[]>(this.apiUrl);
  }

  createReminder(request: CreateReminderRequest): Observable<Reminder> {
    return this.http.post<Reminder>(this.apiUrl, request);
  }
}