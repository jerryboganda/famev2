import { apiClient } from "./api-client";

// ─── Types ──────────────────────────────────────────────────

export interface DashboardStats {
  totalUsers: number;
  totalCourses: number;
  totalExamTracks: number;
  totalEnrollments: number;
  totalCertificates: number;
  totalPayments: number;
  totalTickets: number;
  totalBlogPosts: number;
  totalFaqs: number;
}

export interface UserSummary {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  isActive: boolean;
  emailConfirmed: boolean;
  roles: string[];
  createdAt: string;
}

export interface AssignRoleRequest {
  roleName: string;
}

export interface MessageResponse {
  message: string;
}

// ─── API ────────────────────────────────────────────────────

export const adminApi = {
  /** Get dashboard stats (counts) */
  getDashboardStats: () =>
    apiClient.get<DashboardStats>("/api/admin/dashboard/stats"),

  /** List all users */
  listUsers: (params?: { search?: string; role?: string; page?: number; pageSize?: number }) => {
    const q = new URLSearchParams();
    if (params?.search) q.set("search", params.search);
    if (params?.role) q.set("role", params.role);
    if (params?.page) q.set("page", String(params.page));
    if (params?.pageSize) q.set("pageSize", String(params.pageSize));
    const qs = q.toString();
    return apiClient.get<UserSummary[]>(`/api/admin/users${qs ? `?${qs}` : ""}`);
  },

  /** Get user by ID */
  getUser: (id: string) => apiClient.get<UserSummary>(`/api/admin/users/${id}`),

  /** Assign a role to a user */
  assignRole: (userId: string, data: AssignRoleRequest) =>
    apiClient.post<MessageResponse>(`/api/admin/users/${userId}/assign-role`, data),

  /** Remove a role from a user */
  removeRole: (userId: string, data: AssignRoleRequest) =>
    apiClient.post<MessageResponse>(`/api/admin/users/${userId}/remove-role`, data),

  /** Lock a user account */
  lockUser: (userId: string) =>
    apiClient.post<MessageResponse>(`/api/admin/users/${userId}/lock`),

  /** Unlock a user account */
  unlockUser: (userId: string) =>
    apiClient.post<MessageResponse>(`/api/admin/users/${userId}/unlock`),
};
