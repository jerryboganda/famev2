"use client";

import Image from "next/image";
import Link from "next/link";
import { useParams } from "next/navigation";
import { useBlogPost } from "@/hooks/use-content";

export default function BlogPostPage() {
  const { slug } = useParams<{ slug: string }>();
  const { data: post, isLoading, error } = useBlogPost(slug);

  /* ── helpers ───────────────────────────────────────────── */
  function formatDate(iso: string | null) {
    if (!iso) return "";
    return new Date(iso).toLocaleDateString("en-US", {
      year: "numeric",
      month: "long",
      day: "numeric",
    });
  }

  function parseTags(tags: string | null): string[] {
    if (!tags) return [];
    return tags
      .split(",")
      .map((t) => t.trim())
      .filter(Boolean);
  }

  /* ── loading ───────────────────────────────────────────── */
  if (isLoading) {
    return (
      <div className="mx-auto max-w-3xl px-4 py-12">
        <div className="animate-pulse">
          <div className="h-6 w-24 rounded bg-gray-200" />
          <div className="mt-6 h-10 w-3/4 rounded bg-gray-200" />
          <div className="mt-4 h-4 w-1/3 rounded bg-gray-200" />
          <div className="mt-8 h-64 rounded-xl bg-gray-200" />
          <div className="mt-8 space-y-3">
            <div className="h-4 w-full rounded bg-gray-200" />
            <div className="h-4 w-full rounded bg-gray-200" />
            <div className="h-4 w-5/6 rounded bg-gray-200" />
            <div className="h-4 w-full rounded bg-gray-200" />
            <div className="h-4 w-2/3 rounded bg-gray-200" />
          </div>
        </div>
      </div>
    );
  }

  /* ── error / not found ─────────────────────────────────── */
  if (error || !post) {
    return (
      <div className="mx-auto max-w-3xl px-4 py-24 text-center">
        <div className="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-gray-100">
          <svg
            className="h-8 w-8 text-gray-400"
            fill="none"
            viewBox="0 0 24 24"
            stroke="currentColor"
            strokeWidth={1.5}
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              d="M12 9v3.75m9-.75a9 9 0 11-18 0 9 9 0 0118 0zm-9 3.75h.008v.008H12v-.008z"
            />
          </svg>
        </div>
        <h2 className="mt-4 text-lg font-semibold text-gray-900">
          Article not found
        </h2>
        <p className="mt-1 text-sm text-gray-500">
          The article you&apos;re looking for doesn&apos;t exist or has been
          removed.
        </p>
        <Link
          href="/blog"
          className="mt-6 inline-block rounded-lg bg-teal-700 px-4 py-2 text-sm font-medium text-white hover:bg-teal-800 transition-colors"
        >
          Back to Blog
        </Link>
      </div>
    );
  }

  const tags = parseTags(post.tags);

  return (
    <article className="mx-auto max-w-3xl px-4 py-12 sm:px-6">
      {/* Breadcrumb */}
      <nav className="mb-8">
        <Link
          href="/blog"
          className="text-sm font-medium text-teal-700 hover:text-teal-800 transition-colors"
        >
          &larr; Back to Blog
        </Link>
      </nav>

      {/* Tags */}
      {tags.length > 0 && (
        <div className="mb-4 flex flex-wrap gap-2">
          {tags.map((tag) => (
            <span
              key={tag}
              className="rounded-full bg-teal-50 px-3 py-1 text-xs font-medium text-teal-700"
            >
              {tag}
            </span>
          ))}
        </div>
      )}

      {/* Title */}
      <h1 className="text-3xl font-bold tracking-tight text-gray-900 sm:text-4xl">
        {post.title}
      </h1>

      {/* Meta */}
      <div className="mt-4 flex items-center gap-4 text-sm text-gray-500">
        <div className="flex items-center gap-2">
          <div className="flex h-8 w-8 items-center justify-center rounded-full bg-teal-100 text-xs font-semibold text-teal-700">
            {post.authorName[0]}
          </div>
          <span className="font-medium text-gray-700">{post.authorName}</span>
        </div>
        {post.publishedAt && (
          <>
            <span className="text-gray-300">·</span>
            <time dateTime={post.publishedAt}>
              {formatDate(post.publishedAt)}
            </time>
          </>
        )}
      </div>

      {/* Featured Image */}
      {post.featuredImageUrl && (
        <div className="mt-8 overflow-hidden rounded-xl">
          <Image
            src={post.featuredImageUrl}
            alt={post.title}
            width={1200}
            height={630}
            className="h-auto w-full object-cover"
            unoptimized
          />
        </div>
      )}

      {/* Excerpt */}
      {post.excerpt && (
        <p className="mt-8 text-lg leading-relaxed text-gray-600 font-medium border-l-4 border-teal-200 pl-4">
          {post.excerpt}
        </p>
      )}

      {/* Body */}
      <div
        className="prose prose-gray mt-8 max-w-none prose-headings:text-gray-900 prose-a:text-teal-700 prose-a:no-underline hover:prose-a:underline prose-img:rounded-xl"
        dangerouslySetInnerHTML={{ __html: post.body }}
      />

      {/* Footer */}
      <div className="mt-12 border-t border-gray-200 pt-8">
        <Link
          href="/blog"
          className="text-sm font-medium text-teal-700 hover:text-teal-800 transition-colors"
        >
          &larr; Back to all articles
        </Link>
      </div>
    </article>
  );
}
