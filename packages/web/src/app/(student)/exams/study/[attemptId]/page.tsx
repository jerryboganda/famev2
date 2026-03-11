"use client";

import Image from "next/image";
import { useParams, useRouter } from "next/navigation";
import { useCallback, useEffect, useState } from "react";
import {
  assessmentApi,
  type ExamSession,
  type ExamSessionQuestion,
  type PreviousAnswer,
} from "@/lib/assessment-api";

interface StudyAnswerState {
  selectedOptionId: string | null;
  isCorrect: boolean | null;
  correctOptionId: string | null;
  isFlagged: boolean;
}

export default function StudyModePage() {
  const params = useParams<{ attemptId: string }>();
  const router = useRouter();

  const [session, setSession] = useState<ExamSession | null>(null);
  const [currentIndex, setCurrentIndex] = useState(0);
  const [answers, setAnswers] = useState<Record<string, StudyAnswerState>>({});
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [showExplanation, setShowExplanation] = useState(false);

  useEffect(() => {
    if (!params.attemptId) return;

    const cached = sessionStorage.getItem(`exam_session_${params.attemptId}`);
    if (cached) {
      initSession(JSON.parse(cached) as ExamSession);
    } else {
      assessmentApi
        .resumeAttempt(params.attemptId)
        .then((resume) => {
          sessionStorage.setItem(
            `exam_session_${params.attemptId}`,
            JSON.stringify(resume.session),
          );
          initSession(resume.session, resume.previousAnswers);
        })
        .catch(() => {
          setError("Exam session not found. Please start the exam again.");
          setIsLoading(false);
        });
    }
  }, [params.attemptId]);

  const initSession = (data: ExamSession, previousAnswers?: PreviousAnswer[]) => {
    setSession(data);
    const initial: Record<string, StudyAnswerState> = {};
    for (const q of data.questions) {
      const prev = previousAnswers?.find((a) => a.questionId === q.questionId);
      initial[q.questionId] = {
        selectedOptionId: prev?.selectedOptionId ?? null,
        isCorrect: null,
        correctOptionId: null,
        isFlagged: prev?.isFlagged ?? false,
      };
    }
    setAnswers(initial);
    setIsLoading(false);
  };

  // Reset explanation panel when navigating questions
  useEffect(() => {
    setShowExplanation(false);
  }, [currentIndex]);

  // Auto-show explanation if already answered
  useEffect(() => {
    const q = session?.questions[currentIndex];
    if (q && answers[q.questionId]?.correctOptionId) {
      setShowExplanation(true);
    }
  }, [currentIndex, session, answers]);

  const selectOption = useCallback(
    async (questionId: string, optionId: string) => {
      if (!params.attemptId) return;
      // Don't allow re-answering in study mode
      if (answers[questionId]?.correctOptionId) return;

      try {
        const result = await assessmentApi.submitAnswer(
          params.attemptId,
          questionId,
          optionId,
        );

        setAnswers((prev) => ({
          ...prev,
          [questionId]: {
            ...prev[questionId],
            selectedOptionId: optionId,
            isCorrect: result.isCorrect,
            correctOptionId: result.correctOptionId,
          },
        }));
        setShowExplanation(true);
      } catch {
        // Record locally at minimum
        setAnswers((prev) => ({
          ...prev,
          [questionId]: {
            ...prev[questionId],
            selectedOptionId: optionId,
          },
        }));
      }
    },
    [params.attemptId, answers],
  );

  const toggleFlag = (questionId: string) => {
    setAnswers((prev) => ({
      ...prev,
      [questionId]: {
        ...prev[questionId],
        isFlagged: !prev[questionId].isFlagged,
      },
    }));
  };

  const handleFinish = async () => {
    if (!params.attemptId) return;
    try {
      const result = await assessmentApi.submitAttempt(params.attemptId);
      sessionStorage.removeItem(`exam_session_${params.attemptId}`);
      router.push(`/exams/results/${result.id}`);
    } catch (err: unknown) {
      const apiErr = err as { message?: string };
      setError(apiErr.message || "Failed to submit exam.");
    }
  };

  const currentQuestion: ExamSessionQuestion | null =
    session?.questions[currentIndex] ?? null;

  const answeredCount = Object.values(answers).filter(
    (a) => a.selectedOptionId,
  ).length;

  if (isLoading) {
    return (
      <div className="flex min-h-screen items-center justify-center bg-gray-50">
        <div className="flex flex-col items-center gap-3">
          <div className="h-8 w-8 animate-spin rounded-full border-4 border-sky-200 border-t-sky-600" />
          <p className="text-sm text-gray-500">Loading study session...</p>
        </div>
      </div>
    );
  }

  if (error || !session || !currentQuestion) {
    return (
      <div className="flex min-h-screen flex-col items-center justify-center gap-4 bg-gray-50">
        <p className="text-red-500">{error || "Session error."}</p>
        <button
          onClick={() => router.push("/exams")}
          className="text-sm text-teal-700 hover:underline"
        >
          Back to Exams
        </button>
      </div>
    );
  }

  const currentAnswer = answers[currentQuestion.questionId];
  const isAnswered = !!currentAnswer?.correctOptionId;

  return (
    <div className="flex min-h-screen flex-col bg-gray-50">
      {/* Top bar */}
      <header className="sticky top-0 z-10 border-b bg-white shadow-sm">
        <div className="mx-auto flex max-w-6xl items-center justify-between px-4 py-3">
          <div>
            <div className="flex items-center gap-2">
              <span className="rounded-full bg-sky-100 px-2.5 py-0.5 text-xs font-semibold text-sky-700">
                STUDY MODE
              </span>
              <h1 className="text-sm font-semibold text-gray-900">
                {session.examTitle}
              </h1>
            </div>
            <p className="text-xs text-gray-500">
              Q {currentIndex + 1} of {session.totalQuestions} &middot;{" "}
              {answeredCount} answered
            </p>
          </div>
          <button
            onClick={handleFinish}
            className="rounded-lg bg-sky-600 px-4 py-2 text-xs font-semibold text-white hover:bg-sky-700"
          >
            Finish &amp; Review
          </button>
        </div>
      </header>

      <div className="mx-auto flex w-full max-w-6xl flex-1 gap-6 px-4 py-6">
        {/* Question area */}
        <div className="flex-1">
          <div className="rounded-xl border border-gray-200 bg-white p-6 shadow-sm">
            {/* Question stem */}
            <div className="mb-6 flex items-start justify-between">
              <div className="flex-1">
                <span className="mb-2 inline-block rounded bg-gray-100 px-2 py-0.5 text-xs font-medium text-gray-600">
                  Question {currentIndex + 1}
                </span>
                <div
                  className="prose prose-sm max-w-none text-gray-900"
                  dangerouslySetInnerHTML={{ __html: currentQuestion.stem }}
                />
              </div>
              <button
                onClick={() => toggleFlag(currentQuestion.questionId)}
                className={`ml-3 flex-shrink-0 rounded-lg p-2 transition-colors ${
                  currentAnswer?.isFlagged
                    ? "bg-amber-100 text-amber-600"
                    : "text-gray-400 hover:bg-gray-100 hover:text-gray-600"
                }`}
                title={currentAnswer?.isFlagged ? "Unflag" : "Flag for review"}
              >
                <svg
                  className="h-5 w-5"
                  fill={currentAnswer?.isFlagged ? "currentColor" : "none"}
                  viewBox="0 0 24 24"
                  strokeWidth={2}
                  stroke="currentColor"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    d="M3 3v1.5M3 21v-6m0 0l2.77-.693a9 9 0 016.208.682l.108.054a9 9 0 006.086.71l3.114-.732a48.524 48.524 0 01-.005-10.499l-3.11.732a9 9 0 01-6.085-.711l-.108-.054a9 9 0 00-6.208-.682L3 4.5M3 15V4.5"
                  />
                </svg>
              </button>
            </div>

            {/* Image */}
            {currentQuestion.imageUrl && (
              <div className="mb-6">
                <Image
                  src={currentQuestion.imageUrl}
                  alt="Question image"
                  width={600}
                  height={256}
                  className="max-h-64 rounded-lg border border-gray-200"
                  unoptimized
                />
              </div>
            )}

            {/* Options */}
            <div className="space-y-3">
              {currentQuestion.options.map((opt) => {
                const isSelected =
                  currentAnswer?.selectedOptionId === opt.optionId;
                const isCorrectOption =
                  isAnswered && opt.optionId === currentAnswer.correctOptionId;
                const isWrongSelection =
                  isAnswered && isSelected && !currentAnswer.isCorrect;

                let borderClass = "border-gray-200 bg-white hover:border-gray-300 hover:bg-gray-50";
                let badgeClass = "bg-gray-100 text-gray-600";

                if (isCorrectOption) {
                  borderClass = "border-green-400 bg-green-50";
                  badgeClass = "bg-green-600 text-white";
                } else if (isWrongSelection) {
                  borderClass = "border-red-400 bg-red-50";
                  badgeClass = "bg-red-600 text-white";
                } else if (isSelected && !isAnswered) {
                  borderClass = "border-teal-600 bg-teal-50";
                  badgeClass = "bg-teal-700 text-white";
                }

                return (
                  <button
                    key={opt.optionId}
                    onClick={() =>
                      selectOption(currentQuestion.questionId, opt.optionId)
                    }
                    disabled={isAnswered}
                    className={`flex w-full items-start gap-3 rounded-lg border-2 p-4 text-left transition-all ${borderClass} disabled:cursor-default`}
                  >
                    <span
                      className={`flex h-7 w-7 flex-shrink-0 items-center justify-center rounded-full text-xs font-bold ${badgeClass}`}
                    >
                      {opt.label}
                    </span>
                    <span className="flex-1 text-sm text-gray-800">
                      {opt.text}
                    </span>
                    {isCorrectOption && (
                      <svg
                        className="h-5 w-5 flex-shrink-0 text-green-600"
                        fill="none"
                        viewBox="0 0 24 24"
                        strokeWidth={2}
                        stroke="currentColor"
                      >
                        <path
                          strokeLinecap="round"
                          strokeLinejoin="round"
                          d="M9 12.75L11.25 15 15 9.75M21 12a9 9 0 11-18 0 9 9 0 0118 0z"
                        />
                      </svg>
                    )}
                    {isWrongSelection && (
                      <svg
                        className="h-5 w-5 flex-shrink-0 text-red-600"
                        fill="none"
                        viewBox="0 0 24 24"
                        strokeWidth={2}
                        stroke="currentColor"
                      >
                        <path
                          strokeLinecap="round"
                          strokeLinejoin="round"
                          d="M9.75 9.75l4.5 4.5m0-4.5l-4.5 4.5M21 12a9 9 0 11-18 0 9 9 0 0118 0z"
                        />
                      </svg>
                    )}
                  </button>
                );
              })}
            </div>

            {/* Result feedback */}
            {isAnswered && (
              <div
                className={`mt-4 rounded-lg p-3 text-sm font-medium ${
                  currentAnswer.isCorrect
                    ? "bg-green-50 text-green-700"
                    : "bg-red-50 text-red-700"
                }`}
              >
                {currentAnswer.isCorrect
                  ? "Correct! Well done."
                  : "Incorrect. Review the explanation below."}
              </div>
            )}
          </div>

          {/* Navigation */}
          <div className="mt-4 flex items-center justify-between">
            <button
              onClick={() => setCurrentIndex((i) => Math.max(0, i - 1))}
              disabled={currentIndex === 0}
              className="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50 disabled:opacity-40"
            >
              Previous
            </button>
            <button
              onClick={() =>
                setCurrentIndex((i) =>
                  Math.min(session.totalQuestions - 1, i + 1),
                )
              }
              disabled={currentIndex === session.totalQuestions - 1}
              className="rounded-lg bg-sky-600 px-4 py-2 text-sm font-medium text-white hover:bg-sky-700 disabled:opacity-40"
            >
              Next
            </button>
          </div>
        </div>

        {/* Sidebar - Explanation + Navigator */}
        <aside className="hidden w-72 flex-shrink-0 space-y-4 lg:block">
          {/* Explanation panel */}
          {showExplanation && isAnswered ? (
            <div className="sticky top-20 rounded-xl border border-gray-200 bg-white p-5 shadow-sm">
              <div className="mb-3 flex items-center gap-2 text-sky-700">
                <svg
                  className="h-5 w-5"
                  fill="none"
                  viewBox="0 0 24 24"
                  strokeWidth={2}
                  stroke="currentColor"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    d="M12 18v-5.25m0 0a6.01 6.01 0 001.5-.189m-1.5.189a6.01 6.01 0 01-1.5-.189m3.75 7.478a12.06 12.06 0 01-4.5 0m3.75 2.383a14.406 14.406 0 01-3 0M14.25 18v-.192c0-.983.658-1.823 1.508-2.316a7.5 7.5 0 10-7.517 0c.85.493 1.509 1.333 1.509 2.316V18"
                  />
                </svg>
                <span className="text-sm font-bold">Explanation</span>
              </div>
              <p className="text-sm leading-relaxed text-gray-600">
                The correct answer provides insight into the clinical reasoning
                for this question. Review the option explanations for detailed
                pathology notes.
              </p>
            </div>
          ) : (
            <div className="sticky top-20 rounded-xl border border-dashed border-gray-300 bg-gray-50 p-6 text-center">
              <svg
                className="mx-auto h-10 w-10 text-gray-300"
                fill="none"
                viewBox="0 0 24 24"
                strokeWidth={1.5}
                stroke="currentColor"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  d="M12 18v-5.25m0 0a6.01 6.01 0 001.5-.189m-1.5.189a6.01 6.01 0 01-1.5-.189m3.75 7.478a12.06 12.06 0 01-4.5 0m3.75 2.383a14.406 14.406 0 01-3 0M14.25 18v-.192c0-.983.658-1.823 1.508-2.316a7.5 7.5 0 10-7.517 0c.85.493 1.509 1.333 1.509 2.316V18"
                />
              </svg>
              <p className="mt-2 text-xs text-gray-500">
                Select an answer to unlock detailed explanation
              </p>
            </div>
          )}

          {/* Question navigator */}
          <div className="rounded-xl border border-gray-200 bg-white p-4 shadow-sm">
            <h3 className="mb-3 text-xs font-semibold uppercase tracking-wider text-gray-500">
              Questions
            </h3>
            <div className="grid grid-cols-5 gap-2">
              {session.questions.map((q, i) => {
                const a = answers[q.questionId];
                const isCurrent = i === currentIndex;
                let classes = "h-8 w-8 rounded text-xs font-medium transition-all ";

                if (isCurrent) {
                  classes += "ring-2 ring-sky-500 ring-offset-1 ";
                }

                if (a?.isCorrect === true) {
                  classes += "bg-green-100 text-green-700 border border-green-300 ";
                } else if (a?.isCorrect === false) {
                  classes += "bg-red-100 text-red-700 border border-red-300 ";
                } else if (a?.isFlagged) {
                  classes += "bg-amber-100 text-amber-700 border border-amber-300 ";
                } else {
                  classes += "bg-gray-50 text-gray-600 border border-gray-200 hover:bg-gray-100 ";
                }

                return (
                  <button
                    key={q.questionId}
                    onClick={() => setCurrentIndex(i)}
                    className={classes}
                  >
                    {i + 1}
                  </button>
                );
              })}
            </div>

            {/* Legend */}
            <div className="mt-4 space-y-1.5 border-t border-gray-100 pt-3">
              <div className="flex items-center gap-2 text-xs text-gray-500">
                <span className="h-3 w-3 rounded border border-green-300 bg-green-100" />
                Correct
              </div>
              <div className="flex items-center gap-2 text-xs text-gray-500">
                <span className="h-3 w-3 rounded border border-red-300 bg-red-100" />
                Incorrect
              </div>
              <div className="flex items-center gap-2 text-xs text-gray-500">
                <span className="h-3 w-3 rounded border border-gray-200 bg-gray-50" />
                Not answered
              </div>
            </div>
          </div>
        </aside>
      </div>
    </div>
  );
}
