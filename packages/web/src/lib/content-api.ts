import { apiClient } from "./api-client";

// ─── Types ──────────────────────────────────────────────────

export type ContentStatus = "Draft" | "Published" | "Archived";

export interface CmsPage {
  id: string;
  title: string;
  slug: string;
  body: string;
  metaDescription: string | null;
  status: string;
  sortOrder: number;
  createdAt: string;
}

export interface BlogPostListItem {
  id: string;
  title: string;
  slug: string;
  excerpt: string;
  featuredImageUrl: string | null;
  status: string;
  authorName: string;
  publishedAt: string | null;
  tags: string | null;
}

export interface BlogPost {
  id: string;
  title: string;
  slug: string;
  excerpt: string;
  body: string;
  featuredImageUrl: string | null;
  metaDescription: string | null;
  status: string;
  authorId: string;
  authorName: string;
  publishedAt: string | null;
  tags: string | null;
  createdAt: string;
}

export interface Faq {
  id: string;
  question: string;
  answer: string;
  category: string;
  sortOrder: number;
  isPublished: boolean;
}

// ─── API ────────────────────────────────────────────────────

export const contentApi = {
  // ── Pages ──
  listPages: () => apiClient.get<CmsPage[]>("/api/pages"),
  getPage: (id: string) => apiClient.get<CmsPage>(`/api/pages/${id}`),
  getPageBySlug: (slug: string) =>
    apiClient.get<CmsPage>(`/api/pages/slug/${slug}`),

  // ── Blog ──
  listBlogPosts: (params?: { publishedOnly?: boolean; tag?: string }) => {
    const q = new URLSearchParams();
    if (params?.publishedOnly !== undefined)
      q.set("publishedOnly", String(params.publishedOnly));
    if (params?.tag) q.set("tag", params.tag);
    const qs = q.toString();
    return apiClient.get<BlogPostListItem[]>(
      `/api/blog${qs ? `?${qs}` : ""}`
    );
  },
  getBlogPost: (id: string) => apiClient.get<BlogPost>(`/api/blog/${id}`),
  getBlogPostBySlug: (slug: string) =>
    apiClient.get<BlogPost>(`/api/blog/slug/${slug}`),

  // ── FAQs ──
  listFaqs: (params?: { publishedOnly?: boolean; category?: string }) => {
    const q = new URLSearchParams();
    if (params?.publishedOnly !== undefined)
      q.set("publishedOnly", String(params.publishedOnly));
    if (params?.category) q.set("category", params.category);
    const qs = q.toString();
    return apiClient.get<Faq[]>(`/api/faqs${qs ? `?${qs}` : ""}`);
  },
  getFaq: (id: string) => apiClient.get<Faq>(`/api/faqs/${id}`),

  // ── Admin: Blog mutations ──
  createBlogPost: (data: CreateBlogPostRequest) =>
    apiClient.post<BlogPost>("/api/blog", data),
  updateBlogPost: (id: string, data: UpdateBlogPostRequest) =>
    apiClient.put<BlogPost>(`/api/blog/${id}`, data),
  publishBlogPost: (id: string) =>
    apiClient.post<BlogPost>(`/api/blog/${id}/publish`, {}),
  unpublishBlogPost: (id: string) =>
    apiClient.post<BlogPost>(`/api/blog/${id}/unpublish`, {}),
  archiveBlogPost: (id: string) =>
    apiClient.post<BlogPost>(`/api/blog/${id}/archive`, {}),
  deleteBlogPost: (id: string) => apiClient.delete(`/api/blog/${id}`),

  // ── Admin: FAQ mutations ──
  createFaq: (data: CreateFaqRequest) =>
    apiClient.post<Faq>("/api/faqs", data),
  updateFaq: (id: string, data: UpdateFaqRequest) =>
    apiClient.put<Faq>(`/api/faqs/${id}`, data),
  publishFaq: (id: string) =>
    apiClient.post<Faq>(`/api/faqs/${id}/publish`, {}),
  unpublishFaq: (id: string) =>
    apiClient.post<Faq>(`/api/faqs/${id}/unpublish`, {}),
  deleteFaq: (id: string) => apiClient.delete(`/api/faqs/${id}`),

  // ── Admin: Page mutations ──
  createPage: (data: CreatePageRequest) =>
    apiClient.post<CmsPage>("/api/pages", data),
  updatePage: (id: string, data: UpdatePageRequest) =>
    apiClient.put<CmsPage>(`/api/pages/${id}`, data),
  publishPage: (id: string) =>
    apiClient.post<CmsPage>(`/api/pages/${id}/publish`, {}),
  unpublishPage: (id: string) =>
    apiClient.post<CmsPage>(`/api/pages/${id}/unpublish`, {}),
  archivePage: (id: string) =>
    apiClient.post<CmsPage>(`/api/pages/${id}/archive`, {}),
  deletePage: (id: string) => apiClient.delete(`/api/pages/${id}`),
};

// ─── Admin Request Types ────────────────────────────────────

export interface CreateBlogPostRequest {
  title: string;
  slug: string;
  excerpt: string;
  body: string;
  featuredImageUrl?: string;
  metaDescription?: string;
  tags?: string;
}

export interface UpdateBlogPostRequest {
  title: string;
  slug: string;
  excerpt: string;
  body: string;
  featuredImageUrl?: string;
  metaDescription?: string;
  tags?: string;
}

export interface CreateFaqRequest {
  question: string;
  answer: string;
  category: string;
  sortOrder: number;
}

export interface UpdateFaqRequest {
  question: string;
  answer: string;
  category: string;
  sortOrder: number;
}

export interface CreatePageRequest {
  title: string;
  slug: string;
  body: string;
  metaDescription?: string;
  sortOrder: number;
}

export interface UpdatePageRequest {
  title: string;
  slug: string;
  body: string;
  metaDescription?: string;
  sortOrder: number;
}
