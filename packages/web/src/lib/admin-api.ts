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

export type OrderStatus = "Pending" | "Paid" | "Failed" | "Refunded" | "Cancelled";

export interface AdminOrder {
  id: string;
  userId: string;
  userEmail: string;
  planName: string;
  gateway: string;
  currency: string;
  amount: number;
  discountAmount: number;
  finalAmount: number;
  status: OrderStatus;
  createdAt: string;
  paidAt: string | null;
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

  /** List all payment orders (admin) */
  listOrders: (params?: { status?: OrderStatus; pageSize?: number; skip?: number }) => {
    const q = new URLSearchParams();
    if (params?.status) q.set("status", params.status);
    if (params?.pageSize) q.set("pageSize", String(params.pageSize));
    if (params?.skip) q.set("skip", String(params.skip));
    const qs = q.toString();
    return apiClient.get<AdminOrder[]>(`/api/orders${qs ? `?${qs}` : ""}`);
  },

  /** Confirm a payment order */
  confirmOrder: (id: string, data?: { gatewayTransactionId?: string; gatewayResponse?: string }) =>
    apiClient.post<MessageResponse>(`/api/orders/${id}/confirm`, data ?? {}),
};
