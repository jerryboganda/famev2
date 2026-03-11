import { apiClient } from "./api-client";

// ─── Types ──────────────────────────────────────────────────

export interface ExamTrack {
  id: string;
  name: string;
  slug: string;
  description: string | null;
  iconUrl: string | null;
  sortOrder: number;
  isActive: boolean;
  courseCount: number;
}

export type DifficultyLevel = "Beginner" | "Intermediate" | "Advanced";
export type CourseStatus = "Draft" | "Published" | "Archived";
export type LectureType = "Video" | "Text" | "Quiz" | "Pdf";
export type ResourceType = "Document" | "Slides" | "Image" | "Audio" | "Other";

export interface CourseListItem {
  id: string;
  title: string;
  slug: string;
  subtitle: string | null;
  thumbnailUrl: string | null;
  level: DifficultyLevel;
  durationMinutes: number;
  lectureCount: number;
  pricePkr: number | null;
  priceUsd: number | null;
  status: CourseStatus;
  isFeatured: boolean;
  instructorName: string | null;
  examTrackId: string;
  examTrackName: string;
  publishedAt: string | null;
}

export interface CourseDetail extends CourseListItem {
  description: string | null;
  previewVideoUrl: string | null;
  sortOrder: number;
  instructorId: string | null;
  createdAt: string;
  sections: SectionDto[];
  tags: string[];
}

export interface SectionDto {
  id: string;
  title: string;
  description: string | null;
  sortOrder: number;
  isPublished: boolean;
  lectures: LectureDto[];
}

export interface LectureDto {
  id: string;
  title: string;
  description: string | null;
  type: LectureType;
  videoUrl: string | null;
  durationMinutes: number;
  isFreePreview: boolean;
  isPublished: boolean;
  sortOrder: number;
  resources: ResourceDto[];
}

export interface ResourceDto {
  id: string;
  fileName: string;
  originalFileName: string;
  url: string;
  contentType: string;
  sizeBytes: number;
  type: ResourceType;
  sortOrder: number;
}

export interface PagedList<T> {
  items: T[];
  totalCount: number;
  hasNextPage: boolean;
  nextCursor: string | null;
  pageSize: number;
}

// ─── Admin Request DTOs ─────────────────────────────────

export interface CreateCourseRequest {
  title: string;
  slug: string;
  examTrackId: string;
  subtitle?: string | null;
  description?: string | null;
  thumbnailUrl?: string | null;
  level?: DifficultyLevel;
  pricePkr?: number | null;
  priceUsd?: number | null;
  instructorId?: string | null;
  instructorName?: string | null;
}

export interface UpdateCourseRequest {
  title: string;
  slug: string;
  subtitle?: string | null;
  description?: string | null;
  thumbnailUrl?: string | null;
  previewVideoUrl?: string | null;
  level: DifficultyLevel;
  pricePkr?: number | null;
  priceUsd?: number | null;
  instructorId?: string | null;
  instructorName?: string | null;
  isFeatured: boolean;
  sortOrder: number;
}

export interface CreateExamTrackRequest {
  name: string;
  slug: string;
  description?: string | null;
  iconUrl?: string | null;
  sortOrder?: number;
}

export interface UpdateExamTrackRequest {
  name: string;
  slug: string;
  description?: string | null;
  iconUrl?: string | null;
  sortOrder: number;
}

// ─── API Functions ──────────────────────────────────────────

export const catalogApi = {
  // Exam Tracks
  listExamTracks: (includeInactive = false) =>
    apiClient.get<ExamTrack[]>(
      `/api/exam-tracks${includeInactive ? "?includeInactive=true" : ""}`
    ),

  getExamTrack: (id: string) =>
    apiClient.get<ExamTrack>(`/api/exam-tracks/${id}`),

  // Courses
  listCourses: (params?: {
    examTrackId?: string;
    status?: CourseStatus;
    search?: string;
    pageSize?: number;
    after?: string;
  }) => {
    const searchParams = new URLSearchParams();
    if (params?.examTrackId) searchParams.set("examTrackId", params.examTrackId);
    if (params?.status) searchParams.set("status", params.status);
    if (params?.search) searchParams.set("search", params.search);
    if (params?.pageSize) searchParams.set("pageSize", String(params.pageSize));
    if (params?.after) searchParams.set("after", params.after);
    const qs = searchParams.toString();
    return apiClient.get<PagedList<CourseListItem>>(
      `/api/courses${qs ? `?${qs}` : ""}`
    );
  },

  getCourse: (id: string) =>
    apiClient.get<CourseDetail>(`/api/courses/${id}`),

  getCourseBySlug: (slug: string) =>
    apiClient.get<CourseDetail>(`/api/courses/by-slug/${slug}`),

  // ── Admin mutations ──

  createCourse: (data: CreateCourseRequest) =>
    apiClient.post<CourseDetail>("/api/courses", data),

  updateCourse: (id: string, data: UpdateCourseRequest) =>
    apiClient.put<{ message: string }>(`/api/courses/${id}`, data),

  publishCourse: (id: string) =>
    apiClient.post<{ message: string }>(`/api/courses/${id}/publish`),

  deleteCourse: (id: string) =>
    apiClient.delete<{ message: string }>(`/api/courses/${id}`),

  createExamTrack: (data: CreateExamTrackRequest) =>
    apiClient.post<ExamTrack>("/api/exam-tracks", data),

  updateExamTrack: (id: string, data: UpdateExamTrackRequest) =>
    apiClient.put<{ message: string }>(`/api/exam-tracks/${id}`, data),

  deleteExamTrack: (id: string) =>
    apiClient.delete<{ message: string }>(`/api/exam-tracks/${id}`),
};
