import { apiClient } from "./api-client";

// ─── Types ──────────────────────────────────────────────────

export type PageStatus = "Draft" | "Published" | "Archived";

export interface CmsPage {
  id: string;
  title: string;
  slug: string;
  body: string;
  metaTitle: string | null;
  metaDescription: string | null;
  status: PageStatus;
  publishedAt: string | null;
  createdAt: string;
}

export interface BlogPostListItem {
  id: string;
  title: string;
  slug: string;
  excerpt: string | null;
  thumbnailUrl: string | null;
  authorName: string | null;
  tags: string[];
  status: PageStatus;
  publishedAt: string | null;
  createdAt: string;
}

export interface BlogPost extends BlogPostListItem {
  body: string;
  authorId: string;
  metaTitle: string | null;
  metaDescription: string | null;
}

export interface Faq {
  id: string;
  question: string;
  answer: string;
  category: string;
  sortOrder: number;
  isPublished: boolean;
  createdAt: string;
}

export interface MessageResponse {
  message: string;
}

// ─── API ────────────────────────────────────────────────────

export const contentApi = {
  // ── Pages ──
  listPages: () => apiClient.get<CmsPage[]>("/api/content/pages"),
  getPage: (id: string) => apiClient.get<CmsPage>(`/api/content/pages/${id}`),
  getPageBySlug: (slug: string) =>
    apiClient.get<CmsPage>(`/api/content/pages/by-slug/${slug}`),

  // ── Blog ──
  listBlogPosts: (params?: { tag?: string }) => {
    const q = new URLSearchParams();
    if (params?.tag) q.set("tag", params.tag);
    const qs = q.toString();
    return apiClient.get<BlogPostListItem[]>(
      `/api/content/blog${qs ? `?${qs}` : ""}`
    );
  },
  getBlogPost: (id: string) =>
    apiClient.get<BlogPost>(`/api/content/blog/${id}`),
  getBlogPostBySlug: (slug: string) =>
    apiClient.get<BlogPost>(`/api/content/blog/by-slug/${slug}`),

  // ── FAQs ──
  listFaqs: (params?: { category?: string }) => {
    const q = new URLSearchParams();
    if (params?.category) q.set("category", params.category);
    const qs = q.toString();
    return apiClient.get<Faq[]>(`/api/content/faqs${qs ? `?${qs}` : ""}`);
  },
  getFaq: (id: string) => apiClient.get<Faq>(`/api/content/faqs/${id}`),
};
