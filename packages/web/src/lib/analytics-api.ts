import { apiClient } from "./api-client";

// ─── Types ──────────────────────────────────────────────────

export interface AuditLog {
  id: string;
  userId: string | null;
  userName: string | null;
  entityType: string;
  entityId: string;
  action: string;
  description: string | null;
  oldValues: string | null;
  newValues: string | null;
  ipAddress: string | null;
  timestamp: string;
}

export interface FeatureFlag {
  id: string;
  key: string;
  description: string | null;
  isEnabled: boolean;
  createdAt: string;
  modifiedAt: string | null;
}

export interface CreateFeatureFlagRequest {
  key: string;
  description?: string;
  isEnabled: boolean;
}

export interface UpdateFeatureFlagRequest {
  description?: string;
}

// ─── API ────────────────────────────────────────────────────

export const analyticsApi = {
  // ── Audit Logs ──
  listAuditLogs: (params?: {
    userId?: string;
    entityType?: string;
    action?: string;
    from?: string;
    to?: string;
  }) => {
    const qs = new URLSearchParams();
    if (params?.userId) qs.set("userId", params.userId);
    if (params?.entityType) qs.set("entityType", params.entityType);
    if (params?.action) qs.set("action", params.action);
    if (params?.from) qs.set("from", params.from);
    if (params?.to) qs.set("to", params.to);
    const query = qs.toString();
    return apiClient.get<AuditLog[]>(
      `/api/audit-logs${query ? `?${query}` : ""}`
    );
  },

  getAuditLog: (id: string) =>
    apiClient.get<AuditLog>(`/api/audit-logs/${id}`),

  // ── Feature Flags ──
  listFeatureFlags: () =>
    apiClient.get<FeatureFlag[]>("/api/feature-flags"),

  getFeatureFlag: (id: string) =>
    apiClient.get<FeatureFlag>(`/api/feature-flags/${id}`),

  createFeatureFlag: (data: CreateFeatureFlagRequest) =>
    apiClient.post<FeatureFlag>("/api/feature-flags", data),

  updateFeatureFlag: (id: string, data: UpdateFeatureFlagRequest) =>
    apiClient.put<void>(`/api/feature-flags/${id}`, data),

  enableFeatureFlag: (id: string) =>
    apiClient.post<void>(`/api/feature-flags/${id}/enable`, {}),

  disableFeatureFlag: (id: string) =>
    apiClient.post<void>(`/api/feature-flags/${id}/disable`, {}),

  deleteFeatureFlag: (id: string) =>
    apiClient.delete<void>(`/api/feature-flags/${id}`),
};
