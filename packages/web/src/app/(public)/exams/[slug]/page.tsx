"use client";

import Link from "next/link";
import { useParams, useRouter } from "next/navigation";
import { useEffect, useState } from "react";
import { assessmentApi, type ExamDetail, type ExamType } from "@/lib/assessment-api";
import { useAuthStore } from "@/lib/auth-store";

const EXAM_TYPE_LABELS: Record<ExamType, string> = {
  Practice: "Practice",
  Mock: "Mock Exam",
  ChapterTest: "Chapter Test",
  FinalExam: "Final Exam",
  CustomTest: "Custom Test",
};

export default function ExamDetailPage() {
  const params = useParams<{ slug: string }>();
  const router = useRouter();
  const { user } = useAuthStore();
  const [exam, setExam] = useState<ExamDetail | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [isStarting, setIsStarting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!params.slug) return;
    setIsLoading(true);
    assessmentApi
      .getExamBySlug(params.slug)
      .then(setExam)
      .catch(() => setError("Exam not found."))
      .finally(() => setIsLoading(false));
  }, [params.slug]);

  const handleStartExam = async () => {
    if (!exam) return;
    if (!user) {
      router.push(`/login?redirect=/exams/${params.slug}`);
      return;
    }
    setIsStarting(true);
    try {
      const session = await assessmentApi.startExam(exam.id);
      // Cache session for the take-exam page
      sessionStorage.setItem(
        `exam_session_${session.attemptId}`,
        JSON.stringify(session)
      );
      router.push(`/exams/take/${session.attemptId}`);
    } catch (err: unknown) {
      const apiErr = err as { message?: string };
      setError(apiErr.message || "Failed to start exam.");
      setIsStarting(false);
    }
  };

  if (isLoading) {
    return (
      <div className="flex min-h-screen items-center justify-center bg-gray-50">
        <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
      </div>
    );
  }

  if (error || !exam) {
    return (
      <div className="flex min-h-screen flex-col items-center justify-center bg-gray-50 gap-4">
        <p className="text-gray-500">{error || "Exam not found."}</p>
        <Link href="/exams" className="text-sm text-teal-700 hover:underline">
          Back to Exams
        </Link>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header */}
      <header className="border-b bg-white shadow-sm">
        <div className="mx-auto flex max-w-4xl items-center gap-4 px-6 py-4">
          <Link
            href="/exams"
            className="flex items-center gap-1 text-sm text-gray-500 hover:text-teal-700"
          >
            <svg className="h-4 w-4" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" d="M15.75 19.5L8.25 12l7.5-7.5" />
            </svg>
            Exams
          </Link>
        </div>
      </header>

      <main className="mx-auto max-w-4xl px-6 py-10">
        {/* Exam Info Card */}
        <div className="rounded-xl border border-gray-200 bg-white p-8 shadow-sm">
          {/* Badge row */}
          <div className="mb-4 flex flex-wrap items-center gap-3">
            <span className="inline-flex items-center rounded-md bg-teal-50 px-2.5 py-1 text-xs font-medium text-teal-700 ring-1 ring-inset ring-teal-600/20">
              {EXAM_TYPE_LABELS[exam.type]}
            </span>
            {exam.timeLimitMinutes > 0 && (
              <span className="flex items-center gap-1 text-sm text-gray-500">
                <svg className="h-4 w-4" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
                  <path strokeLinecap="round" strokeLinejoin="round" d="M12 6v6h4.5m4.5 0a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
                {exam.timeLimitMinutes} minutes
              </span>
            )}
          </div>

          <h1 className="mb-2 text-2xl font-bold text-gray-900">{exam.title}</h1>
          {exam.description && (
            <p className="mb-6 text-gray-600 leading-relaxed">{exam.description}</p>
          )}

          {/* Stats grid */}
          <div className="mb-8 grid grid-cols-2 gap-4 sm:grid-cols-4">
            <div className="rounded-lg border border-gray-100 bg-gray-50 p-4 text-center">
              <p className="text-2xl font-bold text-gray-900">{exam.totalQuestions}</p>
              <p className="text-xs text-gray-500">Questions</p>
            </div>
            <div className="rounded-lg border border-gray-100 bg-gray-50 p-4 text-center">
              <p className="text-2xl font-bold text-gray-900">{exam.passingPercentage}%</p>
              <p className="text-xs text-gray-500">Passing Score</p>
            </div>
            <div className="rounded-lg border border-gray-100 bg-gray-50 p-4 text-center">
              <p className="text-2xl font-bold text-gray-900">
                {exam.timeLimitMinutes > 0 ? `${exam.timeLimitMinutes}m` : "∞"}
              </p>
              <p className="text-xs text-gray-500">Time Limit</p>
            </div>
            <div className="rounded-lg border border-gray-100 bg-gray-50 p-4 text-center">
              <p className="text-2xl font-bold text-gray-900">
                {exam.maxAttempts > 0 ? exam.maxAttempts : "∞"}
              </p>
              <p className="text-xs text-gray-500">Max Attempts</p>
            </div>
          </div>

          {/* Features list */}
          <div className="mb-8 space-y-2">
            {exam.shuffleQuestions && (
              <div className="flex items-center gap-2 text-sm text-gray-600">
                <svg className="h-4 w-4 text-teal-600" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
                  <path strokeLinecap="round" strokeLinejoin="round" d="M9 12.75L11.25 15 15 9.75M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
                Questions are shuffled each attempt
              </div>
            )}
            {exam.shuffleOptions && (
              <div className="flex items-center gap-2 text-sm text-gray-600">
                <svg className="h-4 w-4 text-teal-600" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
                  <path strokeLinecap="round" strokeLinejoin="round" d="M9 12.75L11.25 15 15 9.75M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
                Answer options are shuffled
              </div>
            )}
            {exam.showAnswersAfterSubmission && (
              <div className="flex items-center gap-2 text-sm text-gray-600">
                <svg className="h-4 w-4 text-teal-600" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
                  <path strokeLinecap="round" strokeLinejoin="round" d="M9 12.75L11.25 15 15 9.75M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
                Answers shown after submission
              </div>
            )}
            {exam.showExplanations && (
              <div className="flex items-center gap-2 text-sm text-gray-600">
                <svg className="h-4 w-4 text-teal-600" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
                  <path strokeLinecap="round" strokeLinejoin="round" d="M9 12.75L11.25 15 15 9.75M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
                Explanations provided after review
              </div>
            )}
          </div>

          {/* Start button */}
          <button
            onClick={handleStartExam}
            disabled={isStarting}
            className="w-full rounded-lg bg-teal-700 px-6 py-3 text-center text-sm font-semibold text-white transition-colors hover:bg-teal-800 disabled:opacity-50"
          >
            {isStarting ? (
              <span className="flex items-center justify-center gap-2">
                <span className="h-4 w-4 animate-spin rounded-full border-2 border-white/30 border-t-white" />
                Starting...
              </span>
            ) : user ? (
              "Start Exam"
            ) : (
              "Login to Start"
            )}
          </button>

          {error && (
            <p className="mt-3 text-center text-sm text-red-600">{error}</p>
          )}
        </div>
      </main>
    </div>
  );
}
