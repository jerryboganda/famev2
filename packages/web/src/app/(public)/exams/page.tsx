"use client";

import Link from "next/link";
import { useEffect, useState } from "react";
import {
  assessmentApi,
  type ExamListItem,
  type ExamType,
  type PagedList,
} from "@/lib/assessment-api";
import { catalogApi, type ExamTrack } from "@/lib/catalog-api";

const EXAM_TYPE_LABELS: Record<ExamType, string> = {
  Practice: "Practice",
  Mock: "Mock Exam",
  ChapterTest: "Chapter Test",
  FinalExam: "Final Exam",
  CustomTest: "Custom Test",
};

const TYPE_COLORS: Record<ExamType, string> = {
  Practice: "bg-blue-50 text-blue-700 ring-blue-600/20",
  Mock: "bg-purple-50 text-purple-700 ring-purple-600/20",
  ChapterTest: "bg-amber-50 text-amber-700 ring-amber-600/20",
  FinalExam: "bg-red-50 text-red-700 ring-red-600/20",
  CustomTest: "bg-gray-50 text-gray-700 ring-gray-600/20",
};

export default function ExamsPage() {
  const [tracks, setTracks] = useState<ExamTrack[]>([]);
  const [exams, setExams] = useState<PagedList<ExamListItem> | null>(null);
  const [selectedTrack, setSelectedTrack] = useState<string | null>(null);
  const [selectedType, setSelectedType] = useState<ExamType | null>(null);
  const [search, setSearch] = useState("");
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    catalogApi.listExamTracks().then(setTracks).catch(() => {});
  }, []);

  useEffect(() => {
    setIsLoading(true);
    assessmentApi
      .listExams({
        examTrackId: selectedTrack ?? undefined,
        status: "Published",
        type: selectedType ?? undefined,
        search: search || undefined,
        pageSize: 24,
      })
      .then(setExams)
      .catch(() => {})
      .finally(() => setIsLoading(false));
  }, [selectedTrack, selectedType, search]);

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header */}
      <header className="border-b bg-white shadow-sm">
        <div className="mx-auto flex max-w-7xl items-center justify-between px-6 py-4">
          <div className="flex items-center gap-3">
            <Link href="/" className="flex items-center gap-3">
              <div className="flex h-9 w-9 items-center justify-center rounded-lg bg-teal-700 text-sm font-bold text-white">
                F
              </div>
              <span className="text-lg font-semibold text-gray-900">Exams</span>
            </Link>
          </div>
          <div className="relative w-80">
            <input
              type="text"
              placeholder="Search exams..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              className="w-full rounded-lg border border-gray-300 py-2 pl-10 pr-4 text-sm text-gray-900 placeholder:text-gray-400 focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
            />
            <svg
              className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-gray-400"
              fill="none"
              viewBox="0 0 24 24"
              strokeWidth={2}
              stroke="currentColor"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                d="M21 21l-5.197-5.197m0 0A7.5 7.5 0 105.196 5.196a7.5 7.5 0 0010.607 10.607z"
              />
            </svg>
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-7xl px-6 py-8">
        {/* Exam Track Filter */}
        <div className="mb-4 flex flex-wrap items-center gap-2">
          <button
            onClick={() => setSelectedTrack(null)}
            className={`rounded-full px-4 py-1.5 text-sm font-medium transition-colors ${
              !selectedTrack
                ? "bg-teal-700 text-white"
                : "border border-gray-300 bg-white text-gray-600 hover:border-teal-500"
            }`}
          >
            All Tracks
          </button>
          {tracks.map((track) => (
            <button
              key={track.id}
              onClick={() => setSelectedTrack(track.id)}
              className={`rounded-full px-4 py-1.5 text-sm font-medium transition-colors ${
                selectedTrack === track.id
                  ? "bg-teal-700 text-white"
                  : "border border-gray-300 bg-white text-gray-600 hover:border-teal-500"
              }`}
            >
              {track.name}
            </button>
          ))}
        </div>

        {/* Exam Type Filter */}
        <div className="mb-6 flex flex-wrap items-center gap-2">
          <span className="mr-1 text-xs font-medium uppercase tracking-wider text-gray-500">
            Type:
          </span>
          <button
            onClick={() => setSelectedType(null)}
            className={`rounded-full px-3 py-1 text-xs font-medium transition-colors ${
              !selectedType
                ? "bg-gray-900 text-white"
                : "border border-gray-200 bg-white text-gray-500 hover:border-gray-400"
            }`}
          >
            All
          </button>
          {(Object.keys(EXAM_TYPE_LABELS) as ExamType[]).map((type) => (
            <button
              key={type}
              onClick={() => setSelectedType(type)}
              className={`rounded-full px-3 py-1 text-xs font-medium transition-colors ${
                selectedType === type
                  ? "bg-gray-900 text-white"
                  : "border border-gray-200 bg-white text-gray-500 hover:border-gray-400"
              }`}
            >
              {EXAM_TYPE_LABELS[type]}
            </button>
          ))}
        </div>

        {/* Exam cards */}
        {isLoading ? (
          <div className="flex items-center justify-center py-20">
            <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
          </div>
        ) : !exams || exams.items.length === 0 ? (
          <div className="rounded-xl border-2 border-dashed border-gray-200 py-20 text-center">
            <svg
              className="mx-auto h-12 w-12 text-gray-300"
              fill="none"
              viewBox="0 0 24 24"
              strokeWidth={1.5}
              stroke="currentColor"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                d="M9 12h3.75M9 15h3.75M9 18h3.75m3 .75H18a2.25 2.25 0 002.25-2.25V6.108c0-1.135-.845-2.098-1.976-2.192a48.424 48.424 0 00-1.123-.08m-5.801 0c-.065.21-.1.433-.1.664 0 .414.336.75.75.75h4.5a.75.75 0 00.75-.75 2.25 2.25 0 00-.1-.664m-5.8 0A2.251 2.251 0 0113.5 2.25H15a2.25 2.25 0 012.15 1.586m-5.8 0c-.376.023-.75.05-1.124.08C9.095 4.01 8.25 4.973 8.25 6.108V8.25m0 0H4.875c-.621 0-1.125.504-1.125 1.125v11.25c0 .621.504 1.125 1.125 1.125h9.75c.621 0 1.125-.504 1.125-1.125V9.375c0-.621-.504-1.125-1.125-1.125H8.25zM6.75 12h.008v.008H6.75V12zm0 3h.008v.008H6.75V15zm0 3h.008v.008H6.75V18z"
              />
            </svg>
            <p className="mt-3 text-sm text-gray-500">No exams found.</p>
          </div>
        ) : (
          <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {exams.items.map((exam) => (
              <Link
                key={exam.id}
                href={`/exams/${exam.slug}`}
                className="group rounded-xl border border-gray-200 bg-white p-5 shadow-sm transition-all hover:border-teal-300 hover:shadow-md"
              >
                <div className="mb-3 flex items-start justify-between">
                  <span
                    className={`inline-flex items-center rounded-md px-2 py-1 text-xs font-medium ring-1 ring-inset ${TYPE_COLORS[exam.type]}`}
                  >
                    {EXAM_TYPE_LABELS[exam.type]}
                  </span>
                  {exam.timeLimitMinutes > 0 && (
                    <span className="flex items-center gap-1 text-xs text-gray-500">
                      <svg
                        className="h-3.5 w-3.5"
                        fill="none"
                        viewBox="0 0 24 24"
                        strokeWidth={2}
                        stroke="currentColor"
                      >
                        <path
                          strokeLinecap="round"
                          strokeLinejoin="round"
                          d="M12 6v6h4.5m4.5 0a9 9 0 11-18 0 9 9 0 0118 0z"
                        />
                      </svg>
                      {exam.timeLimitMinutes} min
                    </span>
                  )}
                </div>

                <h3 className="mb-1 text-base font-semibold text-gray-900 group-hover:text-teal-700">
                  {exam.title}
                </h3>
                {exam.description && (
                  <p className="mb-4 line-clamp-2 text-sm text-gray-500">
                    {exam.description}
                  </p>
                )}

                <div className="flex items-center justify-between border-t border-gray-100 pt-3">
                  <span className="text-sm font-medium text-gray-700">
                    {exam.totalQuestions} Questions
                  </span>
                  <span className="text-xs text-gray-500">
                    Pass: {exam.passingPercentage}%
                  </span>
                </div>
              </Link>
            ))}
          </div>
        )}

        {/* Load more */}
        {exams?.hasNextPage && (
          <div className="mt-8 flex justify-center">
            <button
              onClick={() => {
                if (exams.nextCursor) {
                  assessmentApi
                    .listExams({
                      examTrackId: selectedTrack ?? undefined,
                      status: "Published",
                      type: selectedType ?? undefined,
                      search: search || undefined,
                      pageSize: 24,
                      after: exams.nextCursor,
                    })
                    .then((more) =>
                      setExams((prev) =>
                        prev
                          ? {
                              ...more,
                              items: [...prev.items, ...more.items],
                            }
                          : more
                      )
                    );
                }
              }}
              className="rounded-lg border border-gray-300 px-6 py-2 text-sm font-medium text-gray-700 hover:border-teal-500 hover:text-teal-700"
            >
              Load More
            </button>
          </div>
        )}
      </main>
    </div>
  );
}
