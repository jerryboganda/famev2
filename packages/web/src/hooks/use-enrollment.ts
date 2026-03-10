import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { enrollmentApi } from "@/lib/enrollment-api";
import type {
  SubscriptionPlan,
  Enrollment,
  CourseProgress,
} from "@/lib/enrollment-api";

// ─── Query Keys ─────────────────────────────────────────────

export const enrollmentKeys = {
  all: ["enrollment"] as const,
  plans: (includeInactive?: boolean) =>
    [...enrollmentKeys.all, "plans", { includeInactive }] as const,
  plan: (id: string) => [...enrollmentKeys.all, "plan", id] as const,
  myEnrollments: () => [...enrollmentKeys.all, "my-enrollments"] as const,
  myProgress: () => [...enrollmentKeys.all, "my-progress"] as const,
  courseProgress: (courseId: string) =>
    [...enrollmentKeys.all, "progress", courseId] as const,
};

// ─── Hooks ──────────────────────────────────────────────────

export function usePlans(includeInactive = false) {
  return useQuery<SubscriptionPlan[]>({
    queryKey: enrollmentKeys.plans(includeInactive),
    queryFn: () => enrollmentApi.listPlans(includeInactive),
  });
}

export function useMyEnrollments() {
  return useQuery<Enrollment[]>({
    queryKey: enrollmentKeys.myEnrollments(),
    queryFn: () => enrollmentApi.listMyEnrollments(),
  });
}

export function useMyProgress() {
  return useQuery<CourseProgress[]>({
    queryKey: enrollmentKeys.myProgress(),
    queryFn: () => enrollmentApi.listMyProgress(),
  });
}

export function useCourseProgress(courseId: string) {
  return useQuery<CourseProgress>({
    queryKey: enrollmentKeys.courseProgress(courseId),
    queryFn: () => enrollmentApi.getCourseProgress(courseId),
    enabled: !!courseId,
  });
}

export function useEnroll() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      planId,
      amountPaid,
      currency,
    }: {
      planId: string;
      amountPaid: number;
      currency?: string;
    }) => enrollmentApi.enroll(planId, amountPaid, currency),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: enrollmentKeys.myEnrollments() });
    },
  });
}

export function useCancelEnrollment() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ enrollmentId, reason }: { enrollmentId: string; reason?: string }) =>
      enrollmentApi.cancelEnrollment(enrollmentId, reason),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: enrollmentKeys.myEnrollments() });
    },
  });
}

export function useUpdateProgress() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      courseId,
      lectureId,
      positionSeconds,
      timeSpent,
    }: {
      courseId: string;
      lectureId?: string;
      positionSeconds?: number;
      timeSpent?: number;
    }) => enrollmentApi.updateProgress(courseId, lectureId, positionSeconds, timeSpent),
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({
        queryKey: enrollmentKeys.courseProgress(variables.courseId),
      });
      queryClient.invalidateQueries({ queryKey: enrollmentKeys.myProgress() });
    },
  });
}

export function useCompleteLecture() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ courseId, lectureId }: { courseId: string; lectureId: string }) =>
      enrollmentApi.completeLecture(courseId, lectureId),
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({
        queryKey: enrollmentKeys.courseProgress(variables.courseId),
      });
      queryClient.invalidateQueries({ queryKey: enrollmentKeys.myProgress() });
    },
  });
}
