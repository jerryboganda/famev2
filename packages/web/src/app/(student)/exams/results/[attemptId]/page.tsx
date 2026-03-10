"use client";

import Link from "next/link";
import { useParams } from "next/navigation";
import { useEffect, useState } from "react";
import { assessmentApi, type AttemptDetail, type AttemptAnswer } from "@/lib/assessment-api";

export default function ExamResultsPage() {
  const params = useParams<{ attemptId: string }>();
  const [attempt, setAttempt] = useState<AttemptDetail | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [reviewIndex, setReviewIndex] = useState<number | null>(null);

  useEffect(() => {
    if (!params.attemptId) return;
    assessmentApi
      .getAttempt(params.attemptId)
      .then(setAttempt)
      .catch(() => {})
      .finally(() => setIsLoading(false));
  }, [params.attemptId]);

  if (isLoading) {
    return (
      <div className="flex min-h-screen items-center justify-center bg-gray-50">
        <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
      </div>
    );
  }

  if (!attempt) {
    return (
      <div className="flex min-h-screen flex-col items-center justify-center gap-4 bg-gray-50">
        <p className="text-gray-500">Result not found.</p>
        <Link href="/exams" className="text-sm text-teal-700 hover:underline">
          Back to Exams
        </Link>
      </div>
    );
  }

  const scoreColor = attempt.passed
    ? "text-green-600"
    : attempt.scorePercentage >= 50
    ? "text-amber-600"
    : "text-red-600";

  const formatDuration = (seconds: number) => {
    const m = Math.floor(seconds / 60);
    const s = seconds % 60;
    return `${m}m ${s}s`;
  };

  const reviewQuestion: AttemptAnswer | null =
    reviewIndex !== null ? attempt.answers[reviewIndex] : null;

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header */}
      <header className="border-b bg-white shadow-sm">
        <div className="mx-auto flex max-w-4xl items-center justify-between px-6 py-4">
          <Link href="/exams" className="flex items-center gap-1 text-sm text-gray-500 hover:text-teal-700">
            <svg className="h-4 w-4" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" d="M15.75 19.5L8.25 12l7.5-7.5" />
            </svg>
            Back to Exams
          </Link>
          <Link
            href="/dashboard/my-exams"
            className="text-sm font-medium text-teal-700 hover:underline"
          >
            My Exams
          </Link>
        </div>
      </header>

      <main className="mx-auto max-w-4xl px-6 py-10">
        {/* Score card */}
        <div className="mb-8 rounded-xl border border-gray-200 bg-white p-8 text-center shadow-sm">
          <h1 className="mb-1 text-xl font-bold text-gray-900">{attempt.examTitle}</h1>
          <p className="mb-6 text-sm text-gray-500">
            Attempt #{attempt.attemptNumber} &middot; {formatDuration(attempt.timeSpentSeconds)}
          </p>

          {/* Score circle */}
          <div className="mb-6 inline-flex flex-col items-center">
            <div
              className={`flex h-32 w-32 items-center justify-center rounded-full border-4 ${
                attempt.passed ? "border-green-300 bg-green-50" : "border-red-300 bg-red-50"
              }`}
            >
              <span className={`text-4xl font-bold ${scoreColor}`}>
                {Math.round(attempt.scorePercentage)}%
              </span>
            </div>
            <span
              className={`mt-3 inline-flex items-center rounded-full px-3 py-1 text-sm font-semibold ${
                attempt.passed
                  ? "bg-green-100 text-green-700"
                  : "bg-red-100 text-red-700"
              }`}
            >
              {attempt.passed ? "PASSED" : "FAILED"}
            </span>
          </div>

          {/* Stats */}
          <div className="grid grid-cols-2 gap-4 sm:grid-cols-4">
            <div className="rounded-lg bg-green-50 p-3">
              <p className="text-2xl font-bold text-green-700">{attempt.correctCount}</p>
              <p className="text-xs text-green-600">Correct</p>
            </div>
            <div className="rounded-lg bg-red-50 p-3">
              <p className="text-2xl font-bold text-red-700">{attempt.incorrectCount}</p>
              <p className="text-xs text-red-600">Incorrect</p>
            </div>
            <div className="rounded-lg bg-gray-50 p-3">
              <p className="text-2xl font-bold text-gray-700">{attempt.skippedCount}</p>
              <p className="text-xs text-gray-500">Skipped</p>
            </div>
            <div className="rounded-lg bg-blue-50 p-3">
              <p className="text-2xl font-bold text-blue-700">{attempt.totalQuestions}</p>
              <p className="text-xs text-blue-600">Total</p>
            </div>
          </div>
        </div>

        {/* Review section */}
        {attempt.answers.length > 0 && (
          <div className="rounded-xl border border-gray-200 bg-white shadow-sm">
            <div className="border-b border-gray-100 px-6 py-4">
              <h2 className="text-base font-semibold text-gray-900">Review Answers</h2>
            </div>

            {reviewQuestion ? (
              /* Single question review */
              <div className="p-6">
                <div className="mb-4 flex items-center justify-between">
                  <span className="text-sm font-medium text-gray-500">
                    Question {reviewIndex! + 1} of {attempt.answers.length}
                  </span>
                  <button
                    onClick={() => setReviewIndex(null)}
                    className="text-xs text-teal-700 hover:underline"
                  >
                    Back to list
                  </button>
                </div>

                <div
                  className="prose prose-sm mb-6 max-w-none text-gray-900"
                  dangerouslySetInnerHTML={{ __html: reviewQuestion.stem }}
                />

                <div className="space-y-2">
                  {reviewQuestion.options.map((opt) => {
                    const isSelected = opt.optionId === reviewQuestion.selectedOptionId;
                    const isCorrectOpt = opt.isCorrect;
                    let optClass = "border-gray-200 bg-white";
                    if (isCorrectOpt) optClass = "border-green-300 bg-green-50";
                    else if (isSelected && !isCorrectOpt) optClass = "border-red-300 bg-red-50";

                    return (
                      <div
                        key={opt.optionId}
                        className={`flex items-start gap-3 rounded-lg border-2 p-3 ${optClass}`}
                      >
                        <span
                          className={`flex h-6 w-6 flex-shrink-0 items-center justify-center rounded-full text-xs font-bold ${
                            isCorrectOpt
                              ? "bg-green-600 text-white"
                              : isSelected
                              ? "bg-red-600 text-white"
                              : "bg-gray-100 text-gray-500"
                          }`}
                        >
                          {opt.label}
                        </span>
                        <span className="text-sm text-gray-800">{opt.text}</span>
                        {isCorrectOpt && (
                          <svg className="ml-auto h-5 w-5 flex-shrink-0 text-green-600" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
                            <path strokeLinecap="round" strokeLinejoin="round" d="M9 12.75L11.25 15 15 9.75M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                          </svg>
                        )}
                        {isSelected && !isCorrectOpt && (
                          <svg className="ml-auto h-5 w-5 flex-shrink-0 text-red-600" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
                            <path strokeLinecap="round" strokeLinejoin="round" d="M9.75 9.75l4.5 4.5m0-4.5l-4.5 4.5M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                          </svg>
                        )}
                      </div>
                    );
                  })}
                </div>

                {reviewQuestion.explanation && (
                  <div className="mt-4 rounded-lg border border-blue-200 bg-blue-50 p-4">
                    <p className="mb-1 text-xs font-semibold uppercase tracking-wider text-blue-700">
                      Explanation
                    </p>
                    <p className="text-sm text-blue-900">{reviewQuestion.explanation}</p>
                  </div>
                )}

                <div className="mt-4 flex justify-between">
                  <button
                    onClick={() => setReviewIndex((i) => Math.max(0, (i ?? 0) - 1))}
                    disabled={reviewIndex === 0}
                    className="rounded-lg border border-gray-300 px-4 py-2 text-sm text-gray-700 disabled:opacity-40"
                  >
                    Previous
                  </button>
                  <button
                    onClick={() =>
                      setReviewIndex((i) =>
                        Math.min(attempt.answers.length - 1, (i ?? 0) + 1)
                      )
                    }
                    disabled={reviewIndex === attempt.answers.length - 1}
                    className="rounded-lg bg-teal-700 px-4 py-2 text-sm text-white hover:bg-teal-800 disabled:opacity-40"
                  >
                    Next
                  </button>
                </div>
              </div>
            ) : (
              /* Question list summary */
              <div className="divide-y divide-gray-50">
                {attempt.answers.map((answer, i) => (
                  <button
                    key={answer.questionId}
                    onClick={() => setReviewIndex(i)}
                    className="flex w-full items-center gap-4 px-6 py-3 text-left hover:bg-gray-50"
                  >
                    <span className="flex h-7 w-7 flex-shrink-0 items-center justify-center rounded-full bg-gray-100 text-xs font-medium text-gray-600">
                      {i + 1}
                    </span>
                    <span className="flex-1 truncate text-sm text-gray-800">
                      {answer.stem.replace(/<[^>]*>/g, "").slice(0, 80)}...
                    </span>
                    {answer.isCorrect ? (
                      <span className="rounded-full bg-green-100 px-2.5 py-0.5 text-xs font-medium text-green-700">
                        Correct
                      </span>
                    ) : answer.selectedOptionId ? (
                      <span className="rounded-full bg-red-100 px-2.5 py-0.5 text-xs font-medium text-red-700">
                        Incorrect
                      </span>
                    ) : (
                      <span className="rounded-full bg-gray-100 px-2.5 py-0.5 text-xs font-medium text-gray-500">
                        Skipped
                      </span>
                    )}
                  </button>
                ))}
              </div>
            )}
          </div>
        )}
      </main>
    </div>
  );
}
