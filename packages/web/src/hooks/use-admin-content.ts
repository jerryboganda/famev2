import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { contentApi } from "@/lib/content-api";
import type {
  BlogPostListItem,
  BlogPost,
  Faq,
  CmsPage,
  CreateBlogPostRequest,
  UpdateBlogPostRequest,
  CreateFaqRequest,
  UpdateFaqRequest,
  CreatePageRequest,
  UpdatePageRequest,
} from "@/lib/content-api";

const keys = {
  blogPosts: ["admin-blog-posts"] as const,
  faqs: ["admin-faqs"] as const,
  pages: ["admin-pages"] as const,
};

// ── Blog hooks ──────────────────────────────────────────────

export function useAdminBlogPosts() {
  return useQuery<BlogPostListItem[]>({
    queryKey: keys.blogPosts,
    queryFn: () => contentApi.listBlogPosts(),
  });
}

export function useAdminBlogPost(id: string) {
  return useQuery<BlogPost>({
    queryKey: [...keys.blogPosts, id],
    queryFn: () => contentApi.getBlogPost(id),
    enabled: !!id,
  });
}

export function useCreateBlogPost() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (data: CreateBlogPostRequest) => contentApi.createBlogPost(data),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.blogPosts }),
  });
}

export function useUpdateBlogPost() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: UpdateBlogPostRequest }) =>
      contentApi.updateBlogPost(id, data),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.blogPosts }),
  });
}

export function usePublishBlogPost() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => contentApi.publishBlogPost(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.blogPosts }),
  });
}

export function useUnpublishBlogPost() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => contentApi.unpublishBlogPost(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.blogPosts }),
  });
}

export function useDeleteBlogPost() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => contentApi.deleteBlogPost(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.blogPosts }),
  });
}

// ── FAQ hooks ───────────────────────────────────────────────

export function useAdminFaqs() {
  return useQuery<Faq[]>({
    queryKey: keys.faqs,
    queryFn: () => contentApi.listFaqs(),
  });
}

export function useCreateFaq() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (data: CreateFaqRequest) => contentApi.createFaq(data),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.faqs }),
  });
}

export function useUpdateFaq() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: UpdateFaqRequest }) =>
      contentApi.updateFaq(id, data),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.faqs }),
  });
}

export function usePublishFaq() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => contentApi.publishFaq(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.faqs }),
  });
}

export function useUnpublishFaq() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => contentApi.unpublishFaq(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.faqs }),
  });
}

export function useDeleteFaq() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => contentApi.deleteFaq(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.faqs }),
  });
}

// ── Page hooks ──────────────────────────────────────────────

export function useAdminPages() {
  return useQuery<CmsPage[]>({
    queryKey: keys.pages,
    queryFn: () => contentApi.listPages(),
  });
}

export function useCreatePage() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (data: CreatePageRequest) => contentApi.createPage(data),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.pages }),
  });
}

export function useUpdatePage() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: UpdatePageRequest }) =>
      contentApi.updatePage(id, data),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.pages }),
  });
}

export function usePublishPage() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => contentApi.publishPage(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.pages }),
  });
}

export function useUnpublishPage() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => contentApi.unpublishPage(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.pages }),
  });
}

export function useDeletePage() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => contentApi.deletePage(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.pages }),
  });
}
