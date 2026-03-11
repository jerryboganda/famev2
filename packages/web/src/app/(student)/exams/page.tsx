"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState } from "react";
import { useExams, useStartExam, useMyAttempts } from "@/hooks/use-assessment";
import type { ExamListItem } from "@/lib/assessment-api";

type ExamMode = "study" | "practice" | "exam";

export default function ExamsPage() {
  const router = useRouter();
  const { data: examsData, isLoading } = useExams({ status: "Published" });
  const { data: attempts = [] } = useMyAttempts();
  const startExam = useStartExam();
  const [startingExamId, setStartingExamId] = useState<string | null>(null);
  const [search, setSearch] = useState("");

  const exams = examsData?.items ?? [];
  const filtered = search
    ? exams.filter(
        (e) =>
          e.title.toLowerCase().includes(search.toLowerCase()) ||
          e.description?.toLowerCase().includes(search.toLowerCase()),
      )
    : exams;

  const handleStart = async (exam: ExamListItem, mode: ExamMode) => {
    if (startingExamId) return;
    setStartingExamId(exam.id);

    try {
      const session = await startExam.mutateAsync(exam.id);

      // Cache session to sessionStorage
      sessionStorage.setItem(
        `exam_session_${session.attemptId}`,
        JSON.stringify(session),
      );

      // Route based on mode
      if (mode === "study") {
        router.push(`/exams/study/${session.attemptId}`);
      } else {
        router.push(`/exams/take/${session.attemptId}`);
      }
    } catch (err: unknown) {
      const apiErr = err as { message?: string };
      alert(apiErr.message || "Failed to start exam.");
      setStartingExamId(null);
    }
  };

  const getAttemptCount = (examId: string) =>
    attempts.filter((a) => a.examId === examId).length;

  const getBestScore = (examId: string) => {
    const examAttempts = attempts.filter((a) => a.examId === examId && a.submittedAt);
    if (examAttempts.length === 0) return null;
    return Math.max(...examAttempts.map((a) => a.scorePercentage));
  };

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header */}
      <header className="border-b bg-white shadow-sm">
        <div className="mx-auto flex max-w-6xl items-center justify-between px-6 py-4">
          <div>
            <h1 className="text-2xl font-bold text-gray-900">Exams</h1>
            <p className="mt-1 text-sm text-gray-500">
              Choose an exam and your preferred study mode
            </p>
          </div>
          <Link
            href="/dashboard/my-exams"
            className="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50"
          >
            My Attempts
          </Link>
        </div>
      </header>

      <main className="mx-auto max-w-6xl px-6 py-8">
        {/* Search */}
        <div className="mb-8">
          <input
            type="text"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Search exams..."
            className="w-full max-w-md rounded-lg border border-gray-300 px-4 py-2.5 text-sm text-gray-900 placeholder:text-gray-400 focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
          />
        </div>

        {isLoading ? (
          <div className="flex items-center justify-center py-20">
            <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
          </div>
        ) : filtered.length === 0 ? (
          <div className="rounded-xl border-2 border-dashed border-gray-200 py-20 text-center">
            <p className="text-sm text-gray-500">
              {search ? "No exams match your search." : "No exams available yet."}
            </p>
          </div>
        ) : (
          <div className="space-y-6">
            {filtered.map((exam) => {
              const attemptCount = getAttemptCount(exam.id);
              const bestScore = getBestScore(exam.id);
              const isStarting = startingExamId === exam.id;

              return (
                <div
                  key={exam.id}
                  className="overflow-hidden rounded-xl border border-gray-200 bg-white shadow-sm"
                >
                  {/* Exam info */}
                  <div className="border-b border-gray-100 px-6 py-5">
                    <div className="flex items-start justify-between">
                      <div className="flex-1">
                        <h2 className="text-lg font-bold text-gray-900">
                          {exam.title}
                        </h2>
                        {exam.description && (
                          <p className="mt-1 text-sm text-gray-500 line-clamp-2">
                            {exam.description}
                          </p>
                        )}
                        <div className="mt-3 flex flex-wrap gap-3">
                          <span className="inline-flex items-center rounded-full bg-gray-100 px-2.5 py-0.5 text-xs font-medium text-gray-600">
                            {exam.totalQuestions} Questions
                          </span>
                          {exam.timeLimitMinutes && (
                            <span className="inline-flex items-center rounded-full bg-blue-50 px-2.5 py-0.5 text-xs font-medium text-blue-700">
                              {exam.timeLimitMinutes} min
                            </span>
                          )}
                          {exam.passingPercentage && (
                            <span className="inline-flex items-center rounded-full bg-amber-50 px-2.5 py-0.5 text-xs font-medium text-amber-700">
                              Pass: {exam.passingPercentage}%
                            </span>
                          )}
                          <span className="inline-flex items-center rounded-full bg-teal-50 px-2.5 py-0.5 text-xs font-medium text-teal-700">
                            {exam.type}
                          </span>
                        </div>
                      </div>

                      {/* Stats */}
                      {attemptCount > 0 && (
                        <div className="ml-4 text-right">
                          <p className="text-xs text-gray-500">
                            {attemptCount} attempt{attemptCount !== 1 && "s"}
                          </p>
                          {bestScore !== null && (
                            <p
                              className={`text-lg font-bold ${
                                bestScore >= 70
                                  ? "text-green-600"
                                  : bestScore >= 50
                                    ? "text-amber-600"
                                    : "text-red-600"
                              }`}
                            >
                              Best: {Math.round(bestScore)}%
                            </p>
                          )}
                        </div>
                      )}
                    </div>
                  </div>

                  {/* Mode buttons */}
                  <div className="grid grid-cols-1 gap-px bg-gray-100 sm:grid-cols-3">
                    {/* Study */}
                    <button
                      onClick={() => handleStart(exam, "study")}
                      disabled={isStarting}
                      className="flex items-center gap-3 bg-white px-6 py-4 text-left transition-colors hover:bg-sky-50 disabled:opacity-50"
                    >
                      <div className="flex h-10 w-10 flex-shrink-0 items-center justify-center rounded-xl bg-sky-100 text-sky-600">
                        <svg className="h-5 w-5" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
                          <path strokeLinecap="round" strokeLinejoin="round" d="M12 6.042A8.967 8.967 0 006 3.75c-1.052 0-2.062.18-3 .512v14.25A8.987 8.987 0 016 18c2.305 0 4.408.867 6 2.292m0-14.25a8.966 8.966 0 016-2.292c1.052 0 2.062.18 3 .512v14.25A8.987 8.987 0 0018 18a8.967 8.967 0 00-6 2.292m0-14.25v14.25" />
                        </svg>
                      </div>
                      <div>
                        <p className="text-sm font-semibold text-gray-900">
                          Study Mode
                        </p>
                        <p className="text-xs text-gray-500">
                          Instant feedback &amp; explanations
                        </p>
                      </div>
                    </button>

                    {/* Practice */}
                    <button
                      onClick={() => handleStart(exam, "practice")}
                      disabled={isStarting}
                      className="flex items-center gap-3 bg-white px-6 py-4 text-left transition-colors hover:bg-indigo-50 disabled:opacity-50"
                    >
                      <div className="flex h-10 w-10 flex-shrink-0 items-center justify-center rounded-xl bg-indigo-100 text-indigo-600">
                        <svg className="h-5 w-5" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
                          <path strokeLinecap="round" strokeLinejoin="round" d="M4.26 10.147a60.438 60.438 0 00-.491 6.347A48.62 48.62 0 0112 20.904a48.62 48.62 0 018.232-4.41 60.46 60.46 0 00-.491-6.347m-15.482 0a50.636 50.636 0 00-2.658-.813A59.906 59.906 0 0112 3.493a59.903 59.903 0 0110.399 5.84c-.896.248-1.783.52-2.658.814m-15.482 0A50.717 50.717 0 0112 13.489a50.702 50.702 0 017.74-3.342M6.75 15a.75.75 0 100-1.5.75.75 0 000 1.5zm0 0v-3.675A55.378 55.378 0 0112 8.443m-7.007 11.55A5.981 5.981 0 006.75 15.75v-1.5" />
                        </svg>
                      </div>
                      <div>
                        <p className="text-sm font-semibold text-gray-900">
                          Practice Quiz
                        </p>
                        <p className="text-xs text-gray-500">
                          Feedback at the end only
                        </p>
                      </div>
                    </button>

                    {/* Timed Exam */}
                    <button
                      onClick={() => handleStart(exam, "exam")}
                      disabled={isStarting}
                      className="flex items-center gap-3 bg-white px-6 py-4 text-left transition-colors hover:bg-rose-50 disabled:opacity-50"
                    >
                      <div className="flex h-10 w-10 flex-shrink-0 items-center justify-center rounded-xl bg-rose-100 text-rose-600">
                        <svg className="h-5 w-5" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
                          <path strokeLinecap="round" strokeLinejoin="round" d="M12 6v6h4.5m4.5 0a9 9 0 11-18 0 9 9 0 0118 0z" />
                        </svg>
                      </div>
                      <div>
                        <p className="text-sm font-semibold text-gray-900">
                          Timed Exam
                        </p>
                        <p className="text-xs text-gray-500">
                          Full exam simulation with timer
                        </p>
                      </div>
                    </button>
                  </div>
                </div>
              );
            })}
          </div>
        )}
      </main>
    </div>
  );
}
