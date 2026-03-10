import { useQuery } from "@tanstack/react-query";
import { catalogApi } from "@/lib/catalog-api";
import type { CourseStatus, PagedList, CourseListItem, CourseDetail, ExamTrack } from "@/lib/catalog-api";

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
