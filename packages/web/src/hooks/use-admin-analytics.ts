import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import {
  analyticsApi,
  type AuditLog,
  type FeatureFlag,
  type CreateFeatureFlagRequest,
  type UpdateFeatureFlagRequest,
} from "@/lib/analytics-api";

const keys = {
  auditLogs: ["admin-audit-logs"] as const,
  featureFlags: ["admin-feature-flags"] as const,
};

// ── Audit Log hooks ─────────────────────────────────────────

export function useAuditLogs(params?: {
  userId?: string;
  entityType?: string;
  action?: string;
  from?: string;
  to?: string;
}) {
  return useQuery<AuditLog[]>({
    queryKey: [...keys.auditLogs, params],
    queryFn: () => analyticsApi.listAuditLogs(params),
  });
}

// ── Feature Flag hooks ──────────────────────────────────────

export function useFeatureFlags() {
  return useQuery<FeatureFlag[]>({
    queryKey: keys.featureFlags,
    queryFn: () => analyticsApi.listFeatureFlags(),
  });
}

export function useCreateFeatureFlag() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (data: CreateFeatureFlagRequest) =>
      analyticsApi.createFeatureFlag(data),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.featureFlags }),
  });
}

export function useUpdateFeatureFlag() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({
      id,
      data,
    }: {
      id: string;
      data: UpdateFeatureFlagRequest;
    }) => analyticsApi.updateFeatureFlag(id, data),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.featureFlags }),
  });
}

export function useEnableFeatureFlag() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => analyticsApi.enableFeatureFlag(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.featureFlags }),
  });
}

export function useDisableFeatureFlag() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => analyticsApi.disableFeatureFlag(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.featureFlags }),
  });
}

export function useDeleteFeatureFlag() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => analyticsApi.deleteFeatureFlag(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.featureFlags }),
  });
}
