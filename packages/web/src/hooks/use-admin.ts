import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { adminApi } from "@/lib/admin-api";
import type { DashboardStats, UserSummary, AssignRoleRequest, AdminOrder, OrderStatus } from "@/lib/admin-api";

// ─── Query Keys ─────────────────────────────────────────────

export const adminKeys = {
  all: ["admin"] as const,
  dashboardStats: () => [...adminKeys.all, "dashboard-stats"] as const,
  users: (params?: { search?: string; role?: string; page?: number; pageSize?: number }) =>
    [...adminKeys.all, "users", params ?? {}] as const,
  user: (id: string) => [...adminKeys.all, "user", id] as const,
  orders: (params?: { status?: OrderStatus; pageSize?: number; skip?: number }) =>
    [...adminKeys.all, "orders", params ?? {}] as const,
};

// ─── Hooks ──────────────────────────────────────────────────

export function useDashboardStats() {
  return useQuery<DashboardStats>({
    queryKey: adminKeys.dashboardStats(),
    queryFn: () => adminApi.getDashboardStats(),
  });
}

export function useAdminUsers(params?: {
  search?: string;
  role?: string;
  page?: number;
  pageSize?: number;
}) {
  return useQuery<UserSummary[]>({
    queryKey: adminKeys.users(params),
    queryFn: () => adminApi.listUsers(params),
  });
}

export function useAdminUser(id: string) {
  return useQuery<UserSummary>({
    queryKey: adminKeys.user(id),
    queryFn: () => adminApi.getUser(id),
    enabled: !!id,
  });
}

export function useAssignRole() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ userId, data }: { userId: string; data: AssignRoleRequest }) =>
      adminApi.assignRole(userId, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: adminKeys.users() });
    },
  });
}

export function useRemoveRole() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ userId, data }: { userId: string; data: AssignRoleRequest }) =>
      adminApi.removeRole(userId, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: adminKeys.users() });
    },
  });
}

export function useLockUser() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (userId: string) => adminApi.lockUser(userId),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: adminKeys.users() });
    },
  });
}

export function useUnlockUser() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (userId: string) => adminApi.unlockUser(userId),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: adminKeys.users() });
    },
  });
}

// ─── Order Hooks ────────────────────────────────────────────

export function useAdminOrders(params?: {
  status?: OrderStatus;
  pageSize?: number;
  skip?: number;
}) {
  return useQuery<AdminOrder[]>({
    queryKey: adminKeys.orders(params),
    queryFn: () => adminApi.listOrders(params),
  });
}

export function useConfirmOrder() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      id,
      data,
    }: {
      id: string;
      data?: { gatewayTransactionId?: string; gatewayResponse?: string };
    }) => adminApi.confirmOrder(id, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: adminKeys.orders() });
    },
  });
}
