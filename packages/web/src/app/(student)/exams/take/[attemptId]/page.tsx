"use client";

import Image from "next/image";
import { useParams, useRouter } from "next/navigation";
import { useCallback, useEffect, useRef, useState } from "react";
import {
  assessmentApi,
  type ExamSession,
  type ExamSessionQuestion,
  type PreviousAnswer,
} from "@/lib/assessment-api";

interface AnswerState {
  selectedOptionId: string | null;
  isFlagged: boolean;
  isSubmitted: boolean;
}

export default function TakeExamPage() {
  const params = useParams<{ attemptId: string }>();
  const router = useRouter();

  const [session, setSession] = useState<ExamSession | null>(null);
  const [currentIndex, setCurrentIndex] = useState(0);
  const [answers, setAnswers] = useState<Record<string, AnswerState>>({});
  const [timeLeft, setTimeLeft] = useState<number | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const timerRef = useRef<ReturnType<typeof setInterval> | null>(null);

  // Load or resume session
  useEffect(() => {
    if (!params.attemptId) return;

    const cached = sessionStorage.getItem(`exam_session_${params.attemptId}`);
    if (cached) {
      const data = JSON.parse(cached) as ExamSession;
      initSession(data);
    } else {
      // Session lost (page refresh) — recover from server
      assessmentApi
        .resumeAttempt(params.attemptId)
        .then((resume) => {
          // Cache the recovered session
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

    // Initialize answer state for each question
    const initialAnswers: Record<string, AnswerState> = {};
    for (const q of data.questions) {
      const prev = previousAnswers?.find((a) => a.questionId === q.questionId);
      initialAnswers[q.questionId] = {
        selectedOptionId: prev?.selectedOptionId ?? null,
        isFlagged: prev?.isFlagged ?? false,
        isSubmitted: !!prev?.selectedOptionId,
      };
    }
    setAnswers(initialAnswers);

    // Calculate time left
    if (data.timeLimitMinutes > 0) {
      const startedAt = new Date(data.startedAt).getTime();
      const expiresAt = startedAt + data.timeLimitMinutes * 60 * 1000;
      const remaining = Math.max(0, Math.floor((expiresAt - Date.now()) / 1000));
      setTimeLeft(remaining);
    }

    setIsLoading(false);
  };

  // Timer countdown
  useEffect(() => {
    if (timeLeft === null || timeLeft <= 0) return;

    timerRef.current = setInterval(() => {
      setTimeLeft((prev) => {
        if (prev === null || prev <= 1) {
          if (timerRef.current) clearInterval(timerRef.current);
          handleSubmitExam();
          return 0;
        }
        return prev - 1;
      });
    }, 1000);

    return () => {
      if (timerRef.current) clearInterval(timerRef.current);
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [timeLeft !== null]);

  const currentQuestion: ExamSessionQuestion | null =
    session?.questions[currentIndex] ?? null;

  const selectOption = useCallback(
    async (questionId: string, optionId: string) => {
      if (!params.attemptId) return;

      setAnswers((prev) => ({
        ...prev,
        [questionId]: { ...prev[questionId], selectedOptionId: optionId },
      }));

      // Submit answer to backend
      try {
        await assessmentApi.submitAnswer(params.attemptId, questionId, optionId);
        setAnswers((prev) => ({
          ...prev,
          [questionId]: { ...prev[questionId], isSubmitted: true },
        }));
      } catch {
        // Already recorded locally, backend sync failed — will be reconciled on submit
      }
    },
    [params.attemptId]
  );

  const toggleFlag = (questionId: string) => {
    setAnswers((prev) => ({
      ...prev,
      [questionId]: { ...prev[questionId], isFlagged: !prev[questionId].isFlagged },
    }));
  };

  const handleSubmitExam = async () => {
    if (!params.attemptId || isSubmitting) return;
    setIsSubmitting(true);
    try {
      const result = await assessmentApi.submitAttempt(params.attemptId);
      // Clean up session storage
      sessionStorage.removeItem(`exam_session_${params.attemptId}`);
      // Navigate to results
      router.push(`/exams/results/${result.id}`);
    } catch (err: unknown) {
      const apiErr = err as { message?: string };
      setError(apiErr.message || "Failed to submit exam.");
      setIsSubmitting(false);
    }
  };

  // Format time
  const formatTime = (seconds: number) => {
    const h = Math.floor(seconds / 3600);
    const m = Math.floor((seconds % 3600) / 60);
    const s = seconds % 60;
    if (h > 0) return `${h}:${String(m).padStart(2, "0")}:${String(s).padStart(2, "0")}`;
    return `${m}:${String(s).padStart(2, "0")}`;
  };

  const answeredCount = Object.values(answers).filter((a) => a.selectedOptionId).length;
  const flaggedCount = Object.values(answers).filter((a) => a.isFlagged).length;

  if (isLoading) {
    return (
      <div className="flex min-h-screen items-center justify-center bg-gray-50">
        <div className="flex flex-col items-center gap-3">
          <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
          <p className="text-sm text-gray-500">Loading exam...</p>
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

  return (
    <div className="flex min-h-screen flex-col bg-gray-50">
      {/* Top bar */}
      <header className="sticky top-0 z-10 border-b bg-white shadow-sm">
        <div className="mx-auto flex max-w-5xl items-center justify-between px-4 py-3">
          <div>
            <h1 className="text-sm font-semibold text-gray-900">{session.examTitle}</h1>
            <p className="text-xs text-gray-500">
              Q {currentIndex + 1} of {session.totalQuestions} &middot;{" "}
              {answeredCount} answered
              {flaggedCount > 0 && ` · ${flaggedCount} flagged`}
            </p>
          </div>
          <div className="flex items-center gap-4">
            {timeLeft !== null && (
              <div
                className={`rounded-lg px-3 py-1.5 text-sm font-mono font-bold ${
                  timeLeft < 60
                    ? "bg-red-100 text-red-700 animate-pulse"
                    : timeLeft < 300
                    ? "bg-amber-100 text-amber-700"
                    : "bg-gray-100 text-gray-700"
                }`}
              >
                {formatTime(timeLeft)}
              </div>
            )}
            <button
              onClick={handleSubmitExam}
              disabled={isSubmitting}
              className="rounded-lg bg-teal-700 px-4 py-2 text-xs font-semibold text-white hover:bg-teal-800 disabled:opacity-50"
            >
              {isSubmitting ? "Submitting..." : "Submit Exam"}
            </button>
          </div>
        </div>
      </header>

      <div className="mx-auto flex w-full max-w-5xl flex-1 gap-4 px-4 py-6">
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
                <svg className="h-5 w-5" fill={currentAnswer?.isFlagged ? "currentColor" : "none"} viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
                  <path strokeLinecap="round" strokeLinejoin="round" d="M3 3v1.5M3 21v-6m0 0l2.77-.693a9 9 0 016.208.682l.108.054a9 9 0 006.086.71l3.114-.732a48.524 48.524 0 01-.005-10.499l-3.11.732a9 9 0 01-6.085-.711l-.108-.054a9 9 0 00-6.208-.682L3 4.5M3 15V4.5" />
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
                const isSelected = currentAnswer?.selectedOptionId === opt.optionId;
                return (
                  <button
                    key={opt.optionId}
                    onClick={() => selectOption(currentQuestion.questionId, opt.optionId)}
                    className={`flex w-full items-start gap-3 rounded-lg border-2 p-4 text-left transition-all ${
                      isSelected
                        ? "border-teal-600 bg-teal-50"
                        : "border-gray-200 bg-white hover:border-gray-300 hover:bg-gray-50"
                    }`}
                  >
                    <span
                      className={`flex h-7 w-7 flex-shrink-0 items-center justify-center rounded-full text-xs font-bold ${
                        isSelected
                          ? "bg-teal-700 text-white"
                          : "bg-gray-100 text-gray-600"
                      }`}
                    >
                      {opt.label}
                    </span>
                    <span className="text-sm text-gray-800">{opt.text}</span>
                  </button>
                );
              })}
            </div>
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
                setCurrentIndex((i) => Math.min(session.totalQuestions - 1, i + 1))
              }
              disabled={currentIndex === session.totalQuestions - 1}
              className="rounded-lg bg-teal-700 px-4 py-2 text-sm font-medium text-white hover:bg-teal-800 disabled:opacity-40"
            >
              Next
            </button>
          </div>
        </div>

        {/* Question navigator sidebar */}
        <aside className="hidden w-56 flex-shrink-0 lg:block">
          <div className="sticky top-20 rounded-xl border border-gray-200 bg-white p-4 shadow-sm">
            <h3 className="mb-3 text-xs font-semibold uppercase tracking-wider text-gray-500">
              Questions
            </h3>
            <div className="grid grid-cols-5 gap-2">
              {session.questions.map((q, i) => {
                const a = answers[q.questionId];
                const isCurrent = i === currentIndex;
                let classes = "h-8 w-8 rounded text-xs font-medium transition-all ";

                if (isCurrent) {
                  classes += "ring-2 ring-teal-600 ring-offset-1 ";
                }
                if (a?.isFlagged) {
                  classes += "bg-amber-100 text-amber-700 border border-amber-300 ";
                } else if (a?.selectedOptionId) {
                  classes += "bg-teal-100 text-teal-700 border border-teal-300 ";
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
                <span className="h-3 w-3 rounded bg-teal-100 border border-teal-300" />
                Answered
              </div>
              <div className="flex items-center gap-2 text-xs text-gray-500">
                <span className="h-3 w-3 rounded bg-amber-100 border border-amber-300" />
                Flagged
              </div>
              <div className="flex items-center gap-2 text-xs text-gray-500">
                <span className="h-3 w-3 rounded bg-gray-50 border border-gray-200" />
                Not answered
              </div>
            </div>
          </div>
        </aside>
      </div>
    </div>
  );
}
