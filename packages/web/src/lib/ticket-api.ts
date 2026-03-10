import { apiClient } from "./api-client";

export interface TicketListItemDto {
  id: string;
  subject: string;
  status: string;
  priority: string;
  category: string;
  studentId: string;
  assignedToId: string | null;
  messageCount: number;
  createdAt: string;
}

export interface TicketMessageDto {
  id: string;
  senderId: string;
  body: string;
  isStaff: boolean;
  sentAt: string;
  attachmentUrl: string | null;
}

export interface TicketDetailDto {
  id: string;
  subject: string;
  status: string;
  priority: string;
  category: string;
  studentId: string;
  assignedToId: string | null;
  resolvedAt: string | null;
  closedAt: string | null;
  createdAt: string;
  messages: TicketMessageDto[];
}

export interface CreateTicketDto {
  subject: string;
  category: string;
  priority: string;
  message: string;
}

export const ticketApi = {
  listMy: () => apiClient.get<TicketListItemDto[]>("/api/tickets/my"),

  getById: (id: string) => apiClient.get<TicketDetailDto>(`/api/tickets/${id}`),

  create: (data: CreateTicketDto) =>
    apiClient.post<TicketDetailDto>("/api/tickets", data),

  reply: (id: string, body: string) =>
    apiClient.post<TicketDetailDto>(`/api/tickets/${id}/reply`, { body }),

  reopen: (id: string) =>
    apiClient.post<TicketDetailDto>(`/api/tickets/${id}/reopen`, {}),
};

export const ticketCategories = [
  "General",
  "Technical",
  "Billing",
  "Content",
  "Account",
  "Exam",
  "Course",
] as const;

export const ticketPriorities = [
  "Low",
  "Normal",
  "High",
  "Urgent",
] as const;
