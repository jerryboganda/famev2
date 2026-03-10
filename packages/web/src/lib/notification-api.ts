import { apiClient } from "./api-client";

// ── Types ──────────────────────────────────────────────────

export interface NotificationDto {
  id: string;
  title: string;
  message: string;
  type: string;
  isRead: boolean;
  readAt: string | null;
  actionUrl: string | null;
  createdAt: string;
}

// ── API Client ─────────────────────────────────────────────

export const notificationApi = {
  /** List notifications (optionally only unread). */
  list: (unreadOnly = false) =>
    apiClient.get<NotificationDto[]>(
      `/api/notifications?unreadOnly=${unreadOnly}`
    ),

  /** Get unread notification count. */
  unreadCount: () =>
    apiClient.get<{ count: number }>("/api/notifications/unread-count"),

  /** Mark a single notification as read. */
  markRead: (id: string) =>
    apiClient.post<NotificationDto>(`/api/notifications/${id}/read`),

  /** Mark all notifications as read. */
  markAllRead: () =>
    apiClient.post<{ markedRead: number }>("/api/notifications/read-all"),

  /** Delete a notification. */
  delete: (id: string) =>
    apiClient.delete<void>(`/api/notifications/${id}`),
};
