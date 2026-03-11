import { apiClient } from "./api-client";

// ─── Enums / Literals ───────────────────────────────────────

export type DifficultyLevel = "Easy" | "Medium" | "Hard";
export type ExamStatus = "Draft" | "Published" | "Archived";
export type ExamType =
  | "Practice"
  | "Mock"
  | "ChapterTest"
  | "FinalExam"
  | "CustomTest";
export type AttemptStatus =
  | "InProgress"
  | "Submitted"
  | "TimedOut"
  | "Abandoned";

// ─── Question Bank ──────────────────────────────────────────

export interface QuestionBank {
  id: string;
  name: string;
  slug: string;
  description: string | null;
  examTrackId: string | null;
  isActive: boolean;
  sortOrder: number;
  questionCount: number;
}

// ─── Exam ───────────────────────────────────────────────────

export interface ExamListItem {
  id: string;
  title: string;
  slug: string;
  description: string | null;
  totalQuestions: number;
  timeLimitMinutes: number;
  passingPercentage: number;
  status: ExamStatus;
  type: ExamType;
  availableFrom: string | null;
  availableUntil: string | null;
  examTrackId: string | null;
  questionBankId: string | null;
  courseId: string | null;
}

export interface ExamDetail extends ExamListItem {
  shuffleQuestions: boolean;
  shuffleOptions: boolean;
  showAnswersAfterSubmission: boolean;
  showExplanations: boolean;
  maxAttempts: number;
  questions: ExamQuestionDto[];
}

export interface ExamQuestionDto {
  id: string;
  questionId: string;
  sortOrder: number;
}

// ─── Exam Session (returned on attempt start) ───────────────

export interface ExamSession {
  attemptId: string;
  examId: string;
  examTitle: string;
  timeLimitMinutes: number;
  startedAt: string;
  totalQuestions: number;
  questions: ExamSessionQuestion[];
}

export interface ExamSessionQuestion {
  questionId: string;
  stem: string;
  imageUrl: string | null;
  sortOrder: number;
  options: ExamSessionOption[];
}

export interface ExamSessionOption {
  optionId: string;
  label: string;
  text: string;
  sortOrder: number;
}

// ─── Attempt ────────────────────────────────────────────────

export interface AttemptListItem {
  id: string;
  examId: string;
  examTitle: string;
  startedAt: string;
  submittedAt: string | null;
  scorePercentage: number;
  passed: boolean;
  status: AttemptStatus;
  attemptNumber: number;
  totalQuestions: number;
  correctCount: number;
  incorrectCount: number;
  skippedCount: number;
  timeSpentSeconds: number;
}

export interface AttemptDetail extends AttemptListItem {
  answers: AttemptAnswer[];
}

export interface AttemptAnswer {
  questionId: string;
  stem: string;
  selectedOptionId: string | null;
  selectedOptionLabel: string | null;
  correctOptionId: string;
  correctOptionLabel: string;
  isCorrect: boolean;
  explanation: string | null;
  timeSpentSeconds: number;
  isFlagged: boolean;
  options: AnswerOption[];
}

export interface AnswerOption {
  optionId: string;
  label: string;
  text: string;
  isCorrect: boolean;
}

// ─── Resume Session ─────────────────────────────────────────

export interface PreviousAnswer {
  questionId: string;
  selectedOptionId: string | null;
  isFlagged: boolean;
}

export interface ResumeSession {
  session: ExamSession;
  previousAnswers: PreviousAnswer[];
}

// ─── Paged List ─────────────────────────────────────────────

export interface PagedList<T> {
  items: T[];
  totalCount: number;
  hasNextPage: boolean;
  nextCursor: string | null;
  pageSize: number;
}

// ─── API Functions ──────────────────────────────────────────

export const assessmentApi = {
  // ── Exams (public) ──────────────────────────────────────
  listExams: (params?: {
    examTrackId?: string;
    status?: ExamStatus;
    type?: ExamType;
    search?: string;
    pageSize?: number;
    after?: string;
  }) => {
    const sp = new URLSearchParams();
    if (params?.examTrackId) sp.set("examTrackId", params.examTrackId);
    if (params?.status) sp.set("status", params.status);
    if (params?.type) sp.set("type", params.type);
    if (params?.search) sp.set("search", params.search);
    if (params?.pageSize) sp.set("pageSize", String(params.pageSize));
    if (params?.after) sp.set("after", params.after);
    const qs = sp.toString();
    return apiClient.get<PagedList<ExamListItem>>(
      `/api/exams${qs ? `?${qs}` : ""}`
    );
  },

  getExam: (id: string) =>
    apiClient.get<ExamDetail>(`/api/exams/${id}`),

  getExamBySlug: (slug: string) =>
    apiClient.get<ExamDetail>(`/api/exams/by-slug/${slug}`),

  // ── Attempts (authenticated) ────────────────────────────
  startExam: (examId: string) =>
    apiClient.post<ExamSession>("/api/exam-attempts/start", { examId }),

  submitAnswer: (attemptId: string, questionId: string, selectedOptionId: string) =>
    apiClient.post<{ isCorrect: boolean; correctOptionId: string | null }>(
      `/api/exam-attempts/${attemptId}/answer`,
      { questionId, selectedOptionId }
    ),

  submitAttempt: (attemptId: string) =>
    apiClient.post<AttemptDetail>(`/api/exam-attempts/${attemptId}/submit`),

  getAttempt: (attemptId: string) =>
    apiClient.get<AttemptDetail>(`/api/exam-attempts/${attemptId}`),

  resumeAttempt: (attemptId: string) =>
    apiClient.get<ResumeSession>(`/api/exam-attempts/${attemptId}/resume`),

  listMyAttempts: () =>
    apiClient.get<AttemptListItem[]>("/api/exam-attempts/my"),
};
