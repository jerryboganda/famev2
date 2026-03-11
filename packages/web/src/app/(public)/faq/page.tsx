"use client";

import { useState, useMemo } from "react";
import { useFaqs } from "@/hooks/use-content";

export default function FaqPage() {
  const { data: faqs, isLoading } = useFaqs();
  const [search, setSearch] = useState("");
  const [activeCategory, setActiveCategory] = useState<string | null>(null);
  const [openId, setOpenId] = useState<string | null>(null);

  /* ── derive unique categories ──────────────────────────── */
  const categories = useMemo(() => {
    if (!faqs) return [];
    const set = new Set<string>();
    faqs.forEach((f) => {
      if (f.category) set.add(f.category);
    });
    return Array.from(set).sort();
  }, [faqs]);

  /* ── filter ────────────────────────────────────────────── */
  const filtered = useMemo(() => {
    if (!faqs) return [];
    return faqs
      .filter((f) => {
        const matchSearch =
          !search ||
          f.question.toLowerCase().includes(search.toLowerCase()) ||
          f.answer.toLowerCase().includes(search.toLowerCase());
        const matchCat = !activeCategory || f.category === activeCategory;
        return matchSearch && matchCat;
      })
      .sort((a, b) => a.sortOrder - b.sortOrder);
  }, [faqs, search, activeCategory]);

  /* ── group by category ─────────────────────────────────── */
  const grouped = useMemo(() => {
    const map = new Map<string, typeof filtered>();
    filtered.forEach((f) => {
      const cat = f.category || "General";
      if (!map.has(cat)) map.set(cat, []);
      map.get(cat)!.push(f);
    });
    return Array.from(map.entries());
  }, [filtered]);

  return (
    <div className="mx-auto max-w-4xl px-4 py-12 sm:px-6 lg:px-8">
      {/* Header */}
      <div className="text-center">
        <h1 className="text-3xl font-bold tracking-tight text-gray-900 sm:text-4xl">
          Frequently Asked Questions
        </h1>
        <p className="mt-3 text-lg text-gray-500">
          Find answers to common questions about our platform, courses, and exam
          preparation.
        </p>
      </div>

      {/* Search + Category filter */}
      <div className="mt-8 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <input
          type="text"
          placeholder="Search questions..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          className="w-full rounded-lg border border-gray-300 px-4 py-2.5 text-sm text-gray-900 placeholder-gray-400 focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500 sm:max-w-xs"
        />

        {categories.length > 0 && (
          <div className="flex flex-wrap gap-2">
            <button
              onClick={() => setActiveCategory(null)}
              className={`rounded-full px-3 py-1 text-xs font-medium transition-colors ${
                activeCategory === null
                  ? "bg-teal-700 text-white"
                  : "bg-gray-100 text-gray-600 hover:bg-gray-200"
              }`}
            >
              All
            </button>
            {categories.map((cat) => (
              <button
                key={cat}
                onClick={() =>
                  setActiveCategory(cat === activeCategory ? null : cat)
                }
                className={`rounded-full px-3 py-1 text-xs font-medium transition-colors ${
                  activeCategory === cat
                    ? "bg-teal-700 text-white"
                    : "bg-gray-100 text-gray-600 hover:bg-gray-200"
                }`}
              >
                {cat}
              </button>
            ))}
          </div>
        )}
      </div>

      {/* Content */}
      {isLoading ? (
        <div className="mt-10 space-y-4">
          {Array.from({ length: 6 }).map((_, i) => (
            <div key={i} className="animate-pulse rounded-lg border border-gray-200 p-5">
              <div className="h-4 w-3/4 rounded bg-gray-200" />
            </div>
          ))}
        </div>
      ) : grouped.length === 0 ? (
        <div className="mt-16 text-center">
          <div className="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-gray-100">
            <QuestionIcon />
          </div>
          <h3 className="mt-4 text-lg font-semibold text-gray-900">
            No questions found
          </h3>
          <p className="mt-1 text-sm text-gray-500">
            {search || activeCategory
              ? "Try adjusting your search or filter."
              : "FAQ items will appear here once published."}
          </p>
        </div>
      ) : (
        <div className="mt-10 space-y-8">
          {grouped.map(([category, items]) => (
            <div key={category}>
              {/* Category heading (only show if more than 1 category) */}
              {grouped.length > 1 && (
                <h2 className="mb-4 text-lg font-semibold text-gray-900">
                  {category}
                </h2>
              )}

              <div className="divide-y divide-gray-200 rounded-xl border border-gray-200 bg-white">
                {items.map((faq) => {
                  const isOpen = openId === faq.id;
                  return (
                    <div key={faq.id}>
                      <button
                        onClick={() => setOpenId(isOpen ? null : faq.id)}
                        className="flex w-full items-center justify-between px-5 py-4 text-left transition-colors hover:bg-gray-50"
                      >
                        <span className="pr-4 text-sm font-medium text-gray-900">
                          {faq.question}
                        </span>
                        <ChevronIcon
                          className={`h-5 w-5 shrink-0 text-gray-400 transition-transform ${
                            isOpen ? "rotate-180" : ""
                          }`}
                        />
                      </button>
                      {isOpen && (
                        <div className="border-t border-gray-100 bg-gray-50/50 px-5 py-4">
                          <div
                            className="prose prose-sm prose-gray max-w-none text-gray-600"
                            dangerouslySetInnerHTML={{ __html: faq.answer }}
                          />
                        </div>
                      )}
                    </div>
                  );
                })}
              </div>
            </div>
          ))}
        </div>
      )}

      {/* Contact CTA */}
      <div className="mt-12 rounded-xl border border-gray-200 bg-gradient-to-r from-teal-50 to-white p-8 text-center">
        <h3 className="text-lg font-semibold text-gray-900">
          Still have questions?
        </h3>
        <p className="mt-2 text-sm text-gray-500">
          Can&apos;t find the answer you&apos;re looking for? Contact our
          support team.
        </p>
        <a
          href="/contact"
          className="mt-4 inline-block rounded-lg bg-teal-700 px-5 py-2.5 text-sm font-medium text-white hover:bg-teal-800 transition-colors"
        >
          Contact Support
        </a>
      </div>
    </div>
  );
}

/* ─── Icons ───────────────────────────────────────────────── */

function ChevronIcon({ className }: { className?: string }) {
  return (
    <svg
      className={className}
      fill="none"
      viewBox="0 0 24 24"
      stroke="currentColor"
      strokeWidth={2}
    >
      <path
        strokeLinecap="round"
        strokeLinejoin="round"
        d="M19.5 8.25l-7.5 7.5-7.5-7.5"
      />
    </svg>
  );
}

function QuestionIcon() {
  return (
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
        d="M9.879 7.519c1.171-1.025 3.071-1.025 4.242 0 1.172 1.025 1.172 2.687 0 3.712-.203.179-.43.326-.67.442-.745.361-1.45.999-1.45 1.827v.75M21 12a9 9 0 11-18 0 9 9 0 0118 0zm-9 5.25h.008v.008H12v-.008z"
      />
    </svg>
  );
}
