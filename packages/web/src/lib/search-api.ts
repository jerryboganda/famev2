import { apiClient } from "./api-client";

// ——— Types ———————————————————————————————————————————

export interface SearchResultItem {
  id: string;
  type: "course" | "question";
  title: string | null;
  description: string | null;
  url: string | null;
}

export interface UnifiedSearchResponse {
  query: string;
  courses: SearchResultItem[];
  questions: SearchResultItem[];
  totalHits: number;
  processingTimeMs: number;
}

export interface CourseHit {
  id: string;
  title: string;
  description: string | null;
  slug: string;
  status: string;
}

export interface QuestionHit {
  id: string;
  text: string;
  explanation: string | null;
}

export interface TypedSearchResponse<T> {
  query: string;
  hits: T[];
  totalHits: number;
  processingTimeMs: number;
}

// ——— API Functions ————————————————————————————————————

export const searchApi = {
  /** Unified search across courses and questions */
  search: (q: string, params?: { type?: "courses" | "questions" | "all"; limit?: number; offset?: number }) => {
    const sp = new URLSearchParams({ q });
    if (params?.type) sp.set("type", params.type);
    if (params?.limit) sp.set("limit", String(params.limit));
    if (params?.offset) sp.set("offset", String(params.offset));
    return apiClient.get<UnifiedSearchResponse>(`/api/search?${sp.toString()}`);
  },

  /** Search only courses */
  searchCourses: (q: string, limit = 10, offset = 0) =>
    apiClient.get<TypedSearchResponse<CourseHit>>(
      `/api/search?q=${encodeURIComponent(q)}&type=courses&limit=${limit}&offset=${offset}`
    ),

  /** Search only questions */
  searchQuestions: (q: string, limit = 10, offset = 0) =>
    apiClient.get<TypedSearchResponse<QuestionHit>>(
      `/api/search?q=${encodeURIComponent(q)}&type=questions&limit=${limit}&offset=${offset}`
    ),
};
