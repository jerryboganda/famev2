import { useQuery } from "@tanstack/react-query";
import { contentApi } from "@/lib/content-api";
import type { BlogPostListItem, BlogPost, Faq } from "@/lib/content-api";

const contentKeys = {
  blogPosts: ["blog-posts"] as const,
  blogPost: (slug: string) => ["blog-post", slug] as const,
  faqs: ["faqs"] as const,
};

export function useBlogPosts(tag?: string) {
  return useQuery<BlogPostListItem[]>({
    queryKey: tag ? [...contentKeys.blogPosts, tag] : contentKeys.blogPosts,
    queryFn: () => contentApi.listBlogPosts({ publishedOnly: true, tag }),
  });
}

export function useBlogPost(slug: string) {
  return useQuery<BlogPost>({
    queryKey: contentKeys.blogPost(slug),
    queryFn: () => contentApi.getBlogPostBySlug(slug),
    enabled: !!slug,
  });
}

export function useFaqs(category?: string) {
  return useQuery<Faq[]>({
    queryKey: category ? [...contentKeys.faqs, category] : contentKeys.faqs,
    queryFn: () => contentApi.listFaqs({ publishedOnly: true, category }),
  });
}
