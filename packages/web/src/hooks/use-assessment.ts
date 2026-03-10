import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { assessmentApi } from "@/lib/assessment-api";
import type {
  ExamStatus,
  ExamType,
  ExamListItem,
  ExamDetail,
  AttemptListItem,
  AttemptDetail,
  ExamSession,
  PagedList,
} from "@/lib/assessment-api";

// ─── Query Keys ─────────────────────────────────────────────

export const assessmentKeys = {
  all: ["assessment"] as const,
  exams: (params?: {
    examTrackId?: string;
    status?: ExamStatus;
    type?: ExamType;
    search?: string;
    pageSize?: number;
    after?: string;
  }) => [...assessmentKeys.all, "exams", params ?? {}] as const,
  exam: (id: string) => [...assessmentKeys.all, "exam", id] as const,
  examBySlug: (slug: string) => [...assessmentKeys.all, "exam-slug", slug] as const,
  myAttempts: () => [...assessmentKeys.all, "my-attempts"] as const,
  attempt: (id: string) => [...assessmentKeys.all, "attempt", id] as const,
};

// ─── Hooks ──────────────────────────────────────────────────

export function useExams(params?: {
  examTrackId?: string;
  status?: ExamStatus;
  type?: ExamType;
  search?: string;
  pageSize?: number;
  after?: string;
}) {
  return useQuery<PagedList<ExamListItem>>({
    queryKey: assessmentKeys.exams(params),
    queryFn: () => assessmentApi.listExams(params),
  });
}

export function useExam(id: string) {
  return useQuery<ExamDetail>({
    queryKey: assessmentKeys.exam(id),
    queryFn: () => assessmentApi.getExam(id),
    enabled: !!id,
  });
}

export function useExamBySlug(slug: string) {
  return useQuery<ExamDetail>({
    queryKey: assessmentKeys.examBySlug(slug),
    queryFn: () => assessmentApi.getExamBySlug(slug),
    enabled: !!slug,
  });
}

export function useMyAttempts() {
  return useQuery<AttemptListItem[]>({
    queryKey: assessmentKeys.myAttempts(),
    queryFn: () => assessmentApi.listMyAttempts(),
  });
}

export function useAttempt(attemptId: string) {
  return useQuery<AttemptDetail>({
    queryKey: assessmentKeys.attempt(attemptId),
    queryFn: () => assessmentApi.getAttempt(attemptId),
    enabled: !!attemptId,
  });
}

export function useStartExam() {
  const queryClient = useQueryClient();

  return useMutation<ExamSession, Error, string>({
    mutationFn: (examId: string) => assessmentApi.startExam(examId),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: assessmentKeys.myAttempts() });
    },
  });
}

export function useSubmitAttempt() {
  const queryClient = useQueryClient();

  return useMutation<AttemptDetail, Error, string>({
    mutationFn: (attemptId: string) => assessmentApi.submitAttempt(attemptId),
    onSuccess: (_data, attemptId) => {
      queryClient.invalidateQueries({ queryKey: assessmentKeys.attempt(attemptId) });
      queryClient.invalidateQueries({ queryKey: assessmentKeys.myAttempts() });
    },
  });
}
