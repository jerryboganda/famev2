import { apiClient } from "./api-client";

// ─── Types ──────────────────────────────────────────────────

export interface Announcement {
  id: string;
  title: string;
  content: string;
  audience: string;
  isPublished: boolean;
  publishedAt: string | null;
  expiresAt: string | null;
  isPinned: boolean;
  isActive: boolean;
  createdAt: string;
}

export interface CreateAnnouncementRequest {
  title: string;
  content: string;
  audience: string;
  expiresAt?: string;
  isPinned: boolean;
}

export interface UpdateAnnouncementRequest {
  title: string;
  content: string;
  audience: string;
  expiresAt?: string;
  isPinned: boolean;
}

// ─── API ────────────────────────────────────────────────────

export const announcementApi = {
  list: () => apiClient.get<Announcement[]>("/api/announcements"),

  getById: (id: string) =>
    apiClient.get<Announcement>(`/api/announcements/${id}`),

  create: (data: CreateAnnouncementRequest) =>
    apiClient.post<Announcement>("/api/announcements", data),

  update: (id: string, data: UpdateAnnouncementRequest) =>
    apiClient.put<void>(`/api/announcements/${id}`, data),

  publish: (id: string) =>
    apiClient.post<void>(`/api/announcements/${id}/publish`, {}),

  unpublish: (id: string) =>
    apiClient.post<void>(`/api/announcements/${id}/unpublish`, {}),

  delete: (id: string) =>
    apiClient.delete<void>(`/api/announcements/${id}`),
};
