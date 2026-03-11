import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { catalogApi } from "@/lib/catalog-api";
import type {
  CourseStatus, PagedList, CourseListItem, CourseDetail, ExamTrack,
  CreateCourseRequest, UpdateCourseRequest,
  CreateExamTrackRequest, UpdateExamTrackRequest,
} from "@/lib/catalog-api";

// ─── Query Keys ─────────────────────────────────────────────

export const catalogKeys = {
  all: ["catalog"] as const,
  examTracks: (includeInactive?: boolean) =>
    [...catalogKeys.all, "exam-tracks", { includeInactive }] as const,
  courses: (params?: { examTrackId?: string; status?: CourseStatus; search?: string; pageSize?: number; after?: string }) =>
    [...catalogKeys.all, "courses", params ?? {}] as const,
  course: (id: string) => [...catalogKeys.all, "course", id] as const,
  courseBySlug: (slug: string) => [...catalogKeys.all, "course-slug", slug] as const,
};

// ─── Hooks ──────────────────────────────────────────────────

export function useExamTracks(includeInactive = false) {
  return useQuery<ExamTrack[]>({
    queryKey: catalogKeys.examTracks(includeInactive),
    queryFn: () => catalogApi.listExamTracks(includeInactive),
  });
}

export function useCourses(params?: {
  examTrackId?: string;
  status?: CourseStatus;
  search?: string;
  pageSize?: number;
  after?: string;
}) {
  return useQuery<PagedList<CourseListItem>>({
    queryKey: catalogKeys.courses(params),
    queryFn: () => catalogApi.listCourses(params),
  });
}

export function useCourse(id: string) {
  return useQuery<CourseDetail>({
    queryKey: catalogKeys.course(id),
    queryFn: () => catalogApi.getCourse(id),
    enabled: !!id,
  });
}

export function useCourseBySlug(slug: string) {
  return useQuery<CourseDetail>({
    queryKey: catalogKeys.courseBySlug(slug),
    queryFn: () => catalogApi.getCourseBySlug(slug),
    enabled: !!slug,
  });
}

// ─── Admin Mutations ────────────────────────────────────────

export function useCreateCourse() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (data: CreateCourseRequest) => catalogApi.createCourse(data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: catalogKeys.all });
    },
  });
}

export function useUpdateCourse() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: UpdateCourseRequest }) =>
      catalogApi.updateCourse(id, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: catalogKeys.all });
    },
  });
}

export function usePublishCourse() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => catalogApi.publishCourse(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: catalogKeys.all });
    },
  });
}

export function useDeleteCourse() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => catalogApi.deleteCourse(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: catalogKeys.all });
    },
  });
}

export function useCreateExamTrack() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (data: CreateExamTrackRequest) => catalogApi.createExamTrack(data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: catalogKeys.all });
    },
  });
}

export function useUpdateExamTrack() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: UpdateExamTrackRequest }) =>
      catalogApi.updateExamTrack(id, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: catalogKeys.all });
    },
  });
}

export function useDeleteExamTrack() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => catalogApi.deleteExamTrack(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: catalogKeys.all });
    },
  });
}
