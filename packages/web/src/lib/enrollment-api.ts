import { apiClient } from "./api-client";

// ─── Types ──────────────────────────────────────────────────

export type BillingInterval = "OneTime" | "Monthly" | "Quarterly" | "Yearly";
export type EnrollmentStatus = "Active" | "Expired" | "Cancelled" | "Suspended";

export interface SubscriptionPlan {
  id: string;
  name: string;
  slug: string;
  description: string | null;
  pricePkr: number;
  priceUsd: number | null;
  durationDays: number;
  interval: BillingInterval;
  examTrackId: string | null;
  isAllAccess: boolean;
  isActive: boolean;
  isFeatured: boolean;
  sortOrder: number;
  maxStudents: number | null;
  featuresJson: string | null;
}

export interface PlanFeatures {
  features: string[];
}

export interface CreatePlanRequest {
  name: string;
  slug: string;
  description?: string;
  pricePkr: number;
  priceUsd?: number;
  durationDays: number;
  interval: BillingInterval;
  examTrackId?: string;
  isAllAccess: boolean;
  maxStudents?: number;
  featuresJson?: string;
}

export interface UpdatePlanRequest {
  name?: string;
  slug?: string;
  description?: string;
  pricePkr?: number;
  priceUsd?: number;
  durationDays?: number;
  interval?: BillingInterval;
  examTrackId?: string;
  isAllAccess?: boolean;
  isFeatured?: boolean;
  sortOrder?: number;
  maxStudents?: number;
  featuresJson?: string;
}

export interface Enrollment {
  id: string;
  studentId: string;
  planId: string;
  planName: string;
  startDate: string;
  expiresAt: string | null;
  status: EnrollmentStatus;
  amountPaid: number;
  currency: string;
  isActiveNow: boolean;
}

export interface CourseProgress {
  id: string;
  studentId: string;
  courseId: string;
  totalLectures: number;
  completedLectures: number;
  percentComplete: number;
  lastAccessedAt: string;
  lastLectureId: string | null;
  lastPositionSeconds: number;
  totalTimeSeconds: number;
  isCompleted: boolean;
  completedAt: string | null;
}

// ─── API Functions ──────────────────────────────────────────

export const enrollmentApi = {
  // ── Plans ───────────────────────────────────────────────
  listPlans: (includeInactive = false) =>
    apiClient.get<SubscriptionPlan[]>(
      `/api/plans${includeInactive ? "?includeInactive=true" : ""}`
    ),

  getPlan: (id: string) =>
    apiClient.get<SubscriptionPlan>(`/api/plans/${id}`),

  // ── Enrollments ─────────────────────────────────────────
  enroll: (planId: string, amountPaid: number, currency = "PKR") =>
    apiClient.post<Enrollment>("/api/enrollments", {
      planId,
      amountPaid,
      currency,
    }),

  listMyEnrollments: () =>
    apiClient.get<Enrollment[]>("/api/enrollments/my"),

  cancelEnrollment: (enrollmentId: string, reason?: string) =>
    apiClient.post<{ message: string }>(
      `/api/enrollments/${enrollmentId}/cancel${reason ? `?reason=${encodeURIComponent(reason)}` : ""}`
    ),

  // ── Progress ────────────────────────────────────────────
  listMyProgress: () =>
    apiClient.get<CourseProgress[]>("/api/progress/my"),

  getCourseProgress: (courseId: string) =>
    apiClient.get<CourseProgress>(`/api/progress/my/${courseId}`),

  updateProgress: (
    courseId: string,
    lectureId?: string,
    positionSeconds = 0,
    timeSpent = 0
  ) =>
    apiClient.post<CourseProgress>("/api/progress/update", {
      courseId,
      lectureId,
      positionSeconds,
      timeSpent,
    }),

  completeLecture: (courseId: string, lectureId: string) =>
    apiClient.post<CourseProgress>("/api/progress/complete-lecture", {
      courseId,
      lectureId,
    }),

  // ── Admin Plans ─────────────────────────────────────────
  createPlan: (data: CreatePlanRequest) =>
    apiClient.post<SubscriptionPlan>("/api/plans", data),

  updatePlan: (id: string, data: UpdatePlanRequest) =>
    apiClient.put<SubscriptionPlan>(`/api/plans/${id}`, data),

  deletePlan: (id: string) =>
    apiClient.delete(`/api/plans/${id}`),

  // ── Admin Enrollments ───────────────────────────────────
  listAllEnrollments: () =>
    apiClient.get<Enrollment[]>("/api/enrollments"),
};
