import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import {
  enrollmentApi,
  type CreatePlanRequest,
  type UpdatePlanRequest,
} from "@/lib/enrollment-api";

/* ─── Query keys ──────────────────────────────────────── */

const planKeys = {
  all: ["admin-plans"] as const,
  detail: (id: string) => ["admin-plans", id] as const,
};

const enrollmentKeys = {
  all: ["admin-enrollments"] as const,
};

/* ─── Plan queries ────────────────────────────────────── */

export function useAdminPlans(includeInactive = true) {
  return useQuery({
    queryKey: planKeys.all,
    queryFn: () => enrollmentApi.listPlans(includeInactive),
  });
}

export function useAdminPlan(id: string) {
  return useQuery({
    queryKey: planKeys.detail(id),
    queryFn: () => enrollmentApi.getPlan(id),
    enabled: !!id,
  });
}

/* ─── Plan mutations ──────────────────────────────────── */

export function useCreatePlan() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (data: CreatePlanRequest) => enrollmentApi.createPlan(data),
    onSuccess: () => qc.invalidateQueries({ queryKey: planKeys.all }),
  });
}

export function useUpdatePlan() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: UpdatePlanRequest }) =>
      enrollmentApi.updatePlan(id, data),
    onSuccess: () => qc.invalidateQueries({ queryKey: planKeys.all }),
  });
}

export function useDeletePlan() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => enrollmentApi.deletePlan(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: planKeys.all }),
  });
}

/* ─── Enrollment queries ──────────────────────────────── */

export function useAdminEnrollments() {
  return useQuery({
    queryKey: enrollmentKeys.all,
    queryFn: () => enrollmentApi.listAllEnrollments(),
  });
}

export function useCancelEnrollment() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, reason }: { id: string; reason?: string }) =>
      enrollmentApi.cancelEnrollment(id, reason),
    onSuccess: () => qc.invalidateQueries({ queryKey: enrollmentKeys.all }),
  });
}
