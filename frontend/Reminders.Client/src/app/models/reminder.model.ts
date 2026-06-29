export interface Reminder {
  id: string;
  message: string;
  sendAt: string;
  email: string | null;
  status: string;
  createdAt: string;
  sentAt: string | null;
}

export interface CreateReminderRequest {
  message: string;
  sendAt: string;
  email: string | null;
}