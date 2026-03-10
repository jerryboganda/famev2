"use client";

import { useState, useEffect, useRef, useCallback } from "react";
import { useRouter } from "next/navigation";
import { useSearch } from "@/hooks/use-search";

// ——— Search Command Palette (Ctrl+K / Cmd+K) ————————————

export function SearchPalette() {
  const [open, setOpen] = useState(false);
  const [query, setQuery] = useState("");
  const [selectedIndex, setSelectedIndex] = useState(0);
  const inputRef = useRef<HTMLInputElement>(null);
  const router = useRouter();

  const { data, isLoading } = useSearch(query, open);

  // Flatten results for keyboard navigation
  const results = [
    ...(data?.courses ?? []).map((c) => ({ ...c, _kind: "course" as const })),
    ...(data?.questions ?? []).map((q) => ({ ...q, _kind: "question" as const })),
  ];

  // Global keyboard shortcut
  useEffect(() => {
    const handler = (e: KeyboardEvent) => {
      if ((e.metaKey || e.ctrlKey) && e.key === "k") {
        e.preventDefault();
        setOpen((prev) => !prev);
      }
      if (e.key === "Escape") {
        setOpen(false);
      }
    };
    document.addEventListener("keydown", handler);
    return () => document.removeEventListener("keydown", handler);
  }, []);

  // Focus input on open
  useEffect(() => {
    if (open) {
      setQuery("");
      setSelectedIndex(0);
      // Small delay to let the DOM render
      setTimeout(() => inputRef.current?.focus(), 50);
    }
  }, [open]);

  // Reset selected index when results change
  useEffect(() => {
    setSelectedIndex(0);
  }, [query]);

  const navigateTo = useCallback(
    (url: string | null) => {
      if (url) {
        setOpen(false);
        router.push(url);
      }
    },
    [router]
  );

  const handleKeyDown = (e: React.KeyboardEvent) => {
    if (e.key === "ArrowDown") {
      e.preventDefault();
      setSelectedIndex((i) => Math.min(i + 1, results.length - 1));
    } else if (e.key === "ArrowUp") {
      e.preventDefault();
      setSelectedIndex((i) => Math.max(i - 1, 0));
    } else if (e.key === "Enter" && results.length > 0) {
      e.preventDefault();
      const item = results[selectedIndex];
      navigateTo(item?.url ?? null);
    }
  };

  if (!open) return null;

  return (
    <div className="fixed inset-0 z-50 overflow-y-auto">
      {/* Backdrop */}
      <div
        className="fixed inset-0 bg-black/50 backdrop-blur-sm"
        onClick={() => setOpen(false)}
      />

      {/* Dialog */}
      <div className="relative mx-auto mt-[15vh] w-full max-w-lg">
        <div className="rounded-xl border border-gray-200 bg-white shadow-2xl dark:border-gray-700 dark:bg-gray-900">
          {/* Search input */}
          <div className="flex items-center gap-3 border-b border-gray-200 px-4 py-3 dark:border-gray-700">
            <SearchIcon className="h-5 w-5 text-gray-400" />
            <input
              ref={inputRef}
              type="text"
              value={query}
              onChange={(e) => setQuery(e.target.value)}
              onKeyDown={handleKeyDown}
              placeholder="Search courses, questions..."
              className="flex-1 bg-transparent text-sm text-gray-900 placeholder-gray-400 outline-none dark:text-gray-100"
            />
            <kbd className="hidden rounded-md border border-gray-200 px-1.5 py-0.5 text-xs text-gray-400 sm:inline dark:border-gray-600">
              ESC
            </kbd>
          </div>

          {/* Results */}
          <div className="max-h-80 overflow-y-auto p-2">
            {isLoading && query.length >= 2 && (
              <div className="py-8 text-center text-sm text-gray-400">
                Searching...
              </div>
            )}

            {!isLoading && query.length >= 2 && results.length === 0 && (
              <div className="py-8 text-center text-sm text-gray-400">
                No results for &ldquo;{query}&rdquo;
              </div>
            )}

            {query.length < 2 && (
              <div className="py-8 text-center text-sm text-gray-400">
                Type at least 2 characters to search
              </div>
            )}

            {/* Course results */}
            {data && data.courses.length > 0 && (
              <div>
                <div className="px-2 py-1.5 text-xs font-semibold uppercase tracking-wider text-gray-400">
                  Courses
                </div>
                {data.courses.map((item, idx) => {
                  const globalIdx = idx;
                  return (
                    <button
                      key={item.id}
                      type="button"
                      onClick={() => navigateTo(item.url)}
                      onMouseEnter={() => setSelectedIndex(globalIdx)}
                      className={`flex w-full items-center gap-3 rounded-lg px-3 py-2 text-left text-sm ${
                        selectedIndex === globalIdx
                          ? "bg-teal-50 text-teal-700 dark:bg-teal-900/30 dark:text-teal-300"
                          : "text-gray-700 hover:bg-gray-50 dark:text-gray-300 dark:hover:bg-gray-800"
                      }`}
                    >
                      <BookIcon className="h-4 w-4 flex-shrink-0 opacity-50" />
                      <div className="min-w-0 flex-1">
                        <div className="truncate font-medium">{item.title}</div>
                        {item.description && (
                          <div className="truncate text-xs opacity-60">
                            {item.description}
                          </div>
                        )}
                      </div>
                    </button>
                  );
                })}
              </div>
            )}

            {/* Question results */}
            {data && data.questions.length > 0 && (
              <div>
                <div className="px-2 py-1.5 text-xs font-semibold uppercase tracking-wider text-gray-400">
                  Questions
                </div>
                {data.questions.map((item, idx) => {
                  const globalIdx = (data?.courses?.length ?? 0) + idx;
                  return (
                    <button
                      key={item.id}
                      type="button"
                      onClick={() => navigateTo(item.url)}
                      onMouseEnter={() => setSelectedIndex(globalIdx)}
                      className={`flex w-full items-center gap-3 rounded-lg px-3 py-2 text-left text-sm ${
                        selectedIndex === globalIdx
                          ? "bg-teal-50 text-teal-700 dark:bg-teal-900/30 dark:text-teal-300"
                          : "text-gray-700 hover:bg-gray-50 dark:text-gray-300 dark:hover:bg-gray-800"
                      }`}
                    >
                      <QuestionIcon className="h-4 w-4 flex-shrink-0 opacity-50" />
                      <div className="min-w-0 flex-1">
                        <div className="truncate font-medium">{item.title}</div>
                        {item.description && (
                          <div className="truncate text-xs opacity-60">
                            {item.description}
                          </div>
                        )}
                      </div>
                    </button>
                  );
                })}
              </div>
            )}
          </div>

          {/* Footer */}
          {data && results.length > 0 && (
            <div className="border-t border-gray-200 px-4 py-2 text-xs text-gray-400 dark:border-gray-700">
              {data.totalHits} result{data.totalHits !== 1 ? "s" : ""} in{" "}
              {data.processingTimeMs}ms &middot; Use ↑↓ to navigate, Enter to
              select
            </div>
          )}
        </div>
      </div>
    </div>
  );
}

// ——— Search trigger button for the header ————————————

export function SearchTrigger() {
  return (
    <button
      type="button"
      onClick={() => {
        // Dispatch the keyboard shortcut programmatically
        document.dispatchEvent(
          new KeyboardEvent("keydown", {
            key: "k",
            ctrlKey: true,
            bubbles: true,
          })
        );
      }}
      className="flex items-center gap-2 rounded-lg border border-gray-200 bg-gray-50 px-3 py-1.5 text-sm text-gray-400 transition hover:border-gray-300 hover:bg-gray-100 dark:border-gray-700 dark:bg-gray-800 dark:hover:border-gray-600"
    >
      <SearchIcon className="h-4 w-4" />
      <span className="hidden md:inline">Search...</span>
      <kbd className="hidden rounded border border-gray-200 px-1 text-xs md:inline dark:border-gray-600">
        ⌘K
      </kbd>
    </button>
  );
}

// ——— Icons ———————————————————————————————————————————

function SearchIcon({ className }: { className?: string }) {
  return (
    <svg
      className={className}
      fill="none"
      viewBox="0 0 24 24"
      strokeWidth={1.5}
      stroke="currentColor"
    >
      <path
        strokeLinecap="round"
        strokeLinejoin="round"
        d="m21 21-5.197-5.197m0 0A7.5 7.5 0 1 0 5.196 5.196a7.5 7.5 0 0 0 10.607 10.607Z"
      />
    </svg>
  );
}

function BookIcon({ className }: { className?: string }) {
  return (
    <svg
      className={className}
      fill="none"
      viewBox="0 0 24 24"
      strokeWidth={1.5}
      stroke="currentColor"
    >
      <path
        strokeLinecap="round"
        strokeLinejoin="round"
        d="M12 6.042A8.967 8.967 0 0 0 6 3.75c-1.052 0-2.062.18-3 .512v14.25A8.987 8.987 0 0 1 6 18c2.305 0 4.408.867 6 2.292m0-14.25a8.966 8.966 0 0 1 6-2.292c1.052 0 2.062.18 3 .512v14.25A8.987 8.987 0 0 0 18 18a8.967 8.967 0 0 0-6 2.292m0-14.25v14.25"
      />
    </svg>
  );
}

function QuestionIcon({ className }: { className?: string }) {
  return (
    <svg
      className={className}
      fill="none"
      viewBox="0 0 24 24"
      strokeWidth={1.5}
      stroke="currentColor"
    >
      <path
        strokeLinecap="round"
        strokeLinejoin="round"
        d="M9.879 7.519c1.171-1.025 3.071-1.025 4.242 0 1.172 1.025 1.172 2.687 0 3.712-.203.179-.43.326-.67.442-.745.361-1.45.999-1.45 1.827v.75M21 12a9 9 0 1 1-18 0 9 9 0 0 1 18 0Zm-9 5.25h.008v.008H12v-.008Z"
      />
    </svg>
  );
}
