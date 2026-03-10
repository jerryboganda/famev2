"use client";

import Link from "next/link";
import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { assessmentApi, type AttemptListItem } from "@/lib/assessment-api";
import { useAuthStore } from "@/lib/auth-store";

export default function MyExamsPage() {
  const router = useRouter();
  const { user } = useAuthStore();
  const [attempts, setAttempts] = useState<AttemptListItem[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    if (!user) {
      router.replace("/login");
      return;
    }
    assessmentApi
      .listMyAttempts()
      .then(setAttempts)
      .catch(() => {})
      .finally(() => setIsLoading(false));
  }, [user, router]);

  const formatDate = (dateStr: string) => {
    return new Date(dateStr).toLocaleDateString("en-US", {
      month: "short",
      day: "numeric",
      year: "numeric",
      hour: "2-digit",
      minute: "2-digit",
    });
  };

  const formatDuration = (seconds: number) => {
    const m = Math.floor(seconds / 60);
    const s = seconds % 60;
    return m > 0 ? `${m}m ${s}s` : `${s}s`;
  };

  return (
    <div className="min-h-screen bg-gray-50">
      <header className="border-b bg-white shadow-sm">
        <div className="mx-auto flex max-w-5xl items-center justify-between px-6 py-4">
          <div className="flex items-center gap-3">
            <Link href="/dashboard" className="flex items-center gap-3">
              <div className="flex h-9 w-9 items-center justify-center rounded-lg bg-teal-700 text-sm font-bold text-white">
                F
              </div>
              <span className="text-lg font-semibold text-gray-900">My Exams</span>
            </Link>
          </div>
          <Link
            href="/exams"
            className="rounded-lg bg-teal-700 px-4 py-2 text-sm font-medium text-white hover:bg-teal-800"
          >
            Browse Exams
          </Link>
        </div>
      </header>

      <main className="mx-auto max-w-5xl px-6 py-8">
        {isLoading ? (
          <div className="flex items-center justify-center py-20">
            <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
          </div>
        ) : attempts.length === 0 ? (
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
            <p className="mt-3 text-sm text-gray-500">
              You haven&apos;t taken any exams yet.
            </p>
            <Link
              href="/exams"
              className="mt-4 inline-block rounded-lg bg-teal-700 px-6 py-2 text-sm font-medium text-white hover:bg-teal-800"
            >
              Browse Exams
            </Link>
          </div>
        ) : (
          <div className="overflow-hidden rounded-xl border border-gray-200 bg-white shadow-sm">
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-gray-100 bg-gray-50">
                  <th className="px-6 py-3 text-left text-xs font-semibold uppercase tracking-wider text-gray-500">
                    Exam
                  </th>
                  <th className="px-4 py-3 text-center text-xs font-semibold uppercase tracking-wider text-gray-500">
                    Score
                  </th>
                  <th className="px-4 py-3 text-center text-xs font-semibold uppercase tracking-wider text-gray-500">
                    Result
                  </th>
                  <th className="px-4 py-3 text-center text-xs font-semibold uppercase tracking-wider text-gray-500">
                    Questions
                  </th>
                  <th className="px-4 py-3 text-center text-xs font-semibold uppercase tracking-wider text-gray-500">
                    Time
                  </th>
                  <th className="px-4 py-3 text-center text-xs font-semibold uppercase tracking-wider text-gray-500">
                    Date
                  </th>
                  <th className="px-4 py-3" />
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-50">
                {attempts.map((a) => (
                  <tr key={a.id} className="hover:bg-gray-50">
                    <td className="px-6 py-4">
                      <p className="font-medium text-gray-900">{a.examTitle}</p>
                      <p className="text-xs text-gray-500">
                        Attempt #{a.attemptNumber} &middot; {a.status}
                      </p>
                    </td>
                    <td className="px-4 py-4 text-center">
                      <span
                        className={`text-lg font-bold ${
                          a.passed
                            ? "text-green-600"
                            : a.scorePercentage >= 50
                            ? "text-amber-600"
                            : "text-red-600"
                        }`}
                      >
                        {Math.round(a.scorePercentage)}%
                      </span>
                    </td>
                    <td className="px-4 py-4 text-center">
                      <span
                        className={`inline-flex rounded-full px-2.5 py-0.5 text-xs font-semibold ${
                          a.passed
                            ? "bg-green-100 text-green-700"
                            : a.status === "InProgress"
                            ? "bg-blue-100 text-blue-700"
                            : "bg-red-100 text-red-700"
                        }`}
                      >
                        {a.status === "InProgress"
                          ? "In Progress"
                          : a.passed
                          ? "Passed"
                          : "Failed"}
                      </span>
                    </td>
                    <td className="px-4 py-4 text-center text-gray-600">
                      <span className="text-green-600">{a.correctCount}</span>
                      <span className="text-gray-400">/</span>
                      <span>{a.totalQuestions}</span>
                    </td>
                    <td className="px-4 py-4 text-center text-gray-500">
                      {formatDuration(a.timeSpentSeconds)}
                    </td>
                    <td className="px-4 py-4 text-center text-xs text-gray-500">
                      {formatDate(a.startedAt)}
                    </td>
                    <td className="px-4 py-4 text-right">
                      {a.status === "Submitted" || a.status === "TimedOut" ? (
                        <Link
                          href={`/exams/results/${a.id}`}
                          className="text-sm font-medium text-teal-700 hover:underline"
                        >
                          Review
                        </Link>
                      ) : a.status === "InProgress" ? (
                        <Link
                          href={`/exams/take/${a.id}`}
                          className="text-sm font-medium text-blue-700 hover:underline"
                        >
                          Resume
                        </Link>
                      ) : null}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </main>
    </div>
  );
}
