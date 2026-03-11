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
};
