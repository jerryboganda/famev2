"use client";

import Link from "next/link";
import { useParams } from "next/navigation";
import { useVerifyCertificate } from "@/hooks/use-certificates";

export default function VerifyCertificatePage() {
  const { code } = useParams<{ code: string }>();
  const { data: result, isLoading, error } = useVerifyCertificate(code);

  function formatDate(iso: string | null) {
    if (!iso) return "—";
    return new Date(iso).toLocaleDateString("en-US", {
      year: "numeric",
      month: "long",
      day: "numeric",
    });
  }

  /* ── loading ───────────────────────────────────────────── */
  if (isLoading) {
    return (
      <div className="mx-auto max-w-lg px-4 py-24 text-center">
        <div className="mx-auto h-16 w-16 animate-pulse rounded-full bg-gray-200" />
        <div className="mx-auto mt-6 h-6 w-48 animate-pulse rounded bg-gray-200" />
        <div className="mx-auto mt-4 h-4 w-64 animate-pulse rounded bg-gray-200" />
      </div>
    );
  }

  /* ── error / invalid ───────────────────────────────────── */
  if (error || !result || !result.isValid) {
    return (
      <div className="mx-auto max-w-lg px-4 py-24">
        <div className="rounded-2xl border border-red-200 bg-white p-8 text-center shadow-sm">
          <div className="mx-auto flex h-20 w-20 items-center justify-center rounded-full bg-red-50">
            <XCircleIcon className="h-10 w-10 text-red-500" />
          </div>
          <h1 className="mt-6 text-2xl font-bold text-gray-900">
            Certificate Not Valid
          </h1>
          <p className="mt-2 text-sm text-gray-500">
            {result?.message ||
              "This certificate could not be verified. It may have been revoked or does not exist."}
          </p>
          <p className="mt-4 rounded-lg bg-gray-50 p-3 font-mono text-sm text-gray-600">
            Code: {code}
          </p>
          <Link
            href="/"
            className="mt-6 inline-block rounded-lg bg-teal-700 px-4 py-2 text-sm font-medium text-white hover:bg-teal-800 transition-colors"
          >
            Go to Homepage
          </Link>
        </div>
      </div>
    );
  }

  /* ── valid ─────────────────────────────────────────────── */
  return (
    <div className="mx-auto max-w-lg px-4 py-16">
      <div className="overflow-hidden rounded-2xl border border-green-200 bg-white shadow-sm">
        {/* Header */}
        <div className="bg-gradient-to-br from-teal-600 to-teal-800 px-8 py-10 text-center text-white">
          <div className="mx-auto flex h-20 w-20 items-center justify-center rounded-full bg-white/20">
            <CheckCircleIcon className="h-10 w-10 text-white" />
          </div>
          <h1 className="mt-4 text-2xl font-bold">Certificate Verified</h1>
          <p className="mt-1 text-sm text-teal-200">{result.message}</p>
        </div>

        {/* Details */}
        <div className="divide-y divide-gray-100 px-8 py-6">
          <DetailRow label="Student" value={result.studentName} />
          <DetailRow label="Course" value={result.courseName} />
          {result.examTrackName && (
            <DetailRow label="Exam Track" value={result.examTrackName} />
          )}
          {result.scorePercentage !== null && (
            <DetailRow
              label="Score"
              value={`${result.scorePercentage.toFixed(0)}%`}
            />
          )}
          <DetailRow label="Issued" value={formatDate(result.issuedAt)} />
          {result.expiresAt && (
            <DetailRow label="Expires" value={formatDate(result.expiresAt)} />
          )}
          <DetailRow label="Status" value={result.status ?? "Valid"} />
          <DetailRow
            label="Verification Code"
            value={result.verificationCode}
            mono
          />
        </div>

        {/* Footer */}
        <div className="border-t border-gray-100 bg-gray-50 px-8 py-4 text-center">
          <p className="text-xs text-gray-400">
            Verified by First Aid Made Easy &middot; FAME LMS
          </p>
        </div>
      </div>
    </div>
  );
}

/* ─── Detail Row ──────────────────────────────────────────── */

function DetailRow({
  label,
  value,
  mono,
}: {
  label: string;
  value: string | null;
  mono?: boolean;
}) {
  if (!value) return null;
  return (
    <div className="flex items-center justify-between py-3">
      <span className="text-sm text-gray-500">{label}</span>
      <span
        className={`text-sm font-medium text-gray-900 ${mono ? "font-mono" : ""}`}
      >
        {value}
      </span>
    </div>
  );
}

/* ─── Icons ───────────────────────────────────────────────── */

function CheckCircleIcon({ className }: { className?: string }) {
  return (
    <svg
      className={className}
      fill="none"
      viewBox="0 0 24 24"
      stroke="currentColor"
      strokeWidth={1.5}
    >
      <path
        strokeLinecap="round"
        strokeLinejoin="round"
        d="M9 12.75L11.25 15 15 9.75M21 12a9 9 0 11-18 0 9 9 0 0118 0z"
      />
    </svg>
  );
}

function XCircleIcon({ className }: { className?: string }) {
  return (
    <svg
      className={className}
      fill="none"
      viewBox="0 0 24 24"
      stroke="currentColor"
      strokeWidth={1.5}
    >
      <path
        strokeLinecap="round"
        strokeLinejoin="round"
        d="M9.75 9.75l4.5 4.5m0-4.5l-4.5 4.5M21 12a9 9 0 11-18 0 9 9 0 0118 0z"
      />
    </svg>
  );
}
