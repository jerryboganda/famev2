"use client";

import Link from "next/link";
import { useMyCertificates } from "@/hooks/use-certificates";

export default function CertificatesPage() {
  const { data: certificates, isLoading } = useMyCertificates();

  function formatDate(iso: string) {
    return new Date(iso).toLocaleDateString("en-US", {
      year: "numeric",
      month: "short",
      day: "numeric",
    });
  }

  function statusBadge(status: string, isValid: boolean) {
    if (!isValid)
      return (
        <span className="inline-flex items-center rounded-full bg-red-50 px-2.5 py-0.5 text-xs font-medium text-red-700">
          Revoked
        </span>
      );
    if (status === "Issued" || status === "Active")
      return (
        <span className="inline-flex items-center rounded-full bg-green-50 px-2.5 py-0.5 text-xs font-medium text-green-700">
          Valid
        </span>
      );
    return (
      <span className="inline-flex items-center rounded-full bg-gray-100 px-2.5 py-0.5 text-xs font-medium text-gray-600">
        {status}
      </span>
    );
  }

  return (
    <div>
      {/* Header */}
      <div className="mb-8">
        <h1 className="text-2xl font-bold text-gray-900">My Certificates</h1>
        <p className="mt-1 text-sm text-gray-500">
          View and share your earned certificates.
        </p>
      </div>

      {/* Content */}
      {isLoading ? (
        <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
          {Array.from({ length: 3 }).map((_, i) => (
            <div
              key={i}
              className="animate-pulse rounded-xl border border-gray-200 bg-white p-6"
            >
              <div className="h-32 rounded-lg bg-gray-100" />
              <div className="mt-4 h-4 w-3/4 rounded bg-gray-200" />
              <div className="mt-2 h-3 w-1/2 rounded bg-gray-200" />
            </div>
          ))}
        </div>
      ) : !certificates || certificates.length === 0 ? (
        <div className="rounded-xl border border-gray-200 bg-white py-16 text-center">
          <div className="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-gray-100">
            <CertificateIcon className="h-8 w-8 text-gray-400" />
          </div>
          <h3 className="mt-4 text-lg font-semibold text-gray-900">
            No certificates yet
          </h3>
          <p className="mt-1 text-sm text-gray-500">
            Complete courses and exams to earn certificates.
          </p>
          <Link
            href="/dashboard/my-courses"
            className="mt-6 inline-block rounded-lg bg-teal-700 px-4 py-2 text-sm font-medium text-white hover:bg-teal-800 transition-colors"
          >
            Browse My Courses
          </Link>
        </div>
      ) : (
        <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
          {certificates.map((cert) => (
            <div
              key={cert.id}
              className="overflow-hidden rounded-xl border border-gray-200 bg-white transition-shadow hover:shadow-md"
            >
              {/* Certificate visual */}
              <div className="relative overflow-hidden bg-gradient-to-br from-teal-600 to-teal-800 px-6 py-8 text-center text-white">
                <div className="absolute -right-4 -top-4 h-24 w-24 rounded-full bg-white/10" />
                <div className="absolute -bottom-6 -left-6 h-32 w-32 rounded-full bg-white/5" />
                <CertificateIcon className="mx-auto h-10 w-10 text-teal-200" />
                <h3 className="mt-3 text-lg font-bold leading-tight">
                  {cert.courseName}
                </h3>
                {cert.examTrackName && (
                  <p className="mt-1 text-sm text-teal-200">
                    {cert.examTrackName}
                  </p>
                )}
              </div>

              {/* Details */}
              <div className="p-5">
                <div className="flex items-center justify-between">
                  <span className="text-xs text-gray-500">
                    {cert.templateName ?? "Certificate"}
                  </span>
                  {statusBadge(cert.status, cert.isValid)}
                </div>

                {cert.scorePercentage !== null && (
                  <div className="mt-3 flex items-center gap-2">
                    <div className="flex-1 rounded-full bg-gray-100 h-2">
                      <div
                        className="h-2 rounded-full bg-teal-600"
                        style={{
                          width: `${Math.min(100, cert.scorePercentage)}%`,
                        }}
                      />
                    </div>
                    <span className="text-xs font-medium text-gray-700">
                      {cert.scorePercentage.toFixed(0)}%
                    </span>
                  </div>
                )}

                <div className="mt-4 space-y-1.5 text-xs text-gray-500">
                  <div className="flex items-center justify-between">
                    <span>Issued</span>
                    <span className="font-medium text-gray-700">
                      {formatDate(cert.issuedAt)}
                    </span>
                  </div>
                  {cert.expiresAt && (
                    <div className="flex items-center justify-between">
                      <span>Expires</span>
                      <span className="font-medium text-gray-700">
                        {formatDate(cert.expiresAt)}
                      </span>
                    </div>
                  )}
                  <div className="flex items-center justify-between">
                    <span>Verification</span>
                    <code className="rounded bg-gray-100 px-1.5 py-0.5 text-xs font-mono text-gray-600">
                      {cert.verificationCode}
                    </code>
                  </div>
                </div>

                {/* Actions */}
                <div className="mt-4 flex gap-2">
                  <Link
                    href={`/verify/${cert.verificationCode}`}
                    className="flex-1 rounded-lg border border-gray-200 px-3 py-2 text-center text-xs font-medium text-gray-700 hover:bg-gray-50 transition-colors"
                  >
                    Verify
                  </Link>
                  {cert.pdfUrl && (
                    <a
                      href={cert.pdfUrl}
                      target="_blank"
                      rel="noopener noreferrer"
                      className="flex-1 rounded-lg bg-teal-700 px-3 py-2 text-center text-xs font-medium text-white hover:bg-teal-800 transition-colors"
                    >
                      Download PDF
                    </a>
                  )}
                </div>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

/* ─── Icon ────────────────────────────────────────────────── */

function CertificateIcon({ className }: { className?: string }) {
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
        d="M4.26 10.147a60.438 60.438 0 00-.491 6.347A48.627 48.627 0 0112 20.904a48.627 48.627 0 018.232-4.41 60.46 60.46 0 00-.491-6.347m-15.482 0a50.57 50.57 0 00-2.658-.813A59.905 59.905 0 0112 3.493a59.902 59.902 0 0110.399 5.84c-.896.248-1.783.52-2.658.814m-15.482 0A50.697 50.697 0 0112 13.489a50.702 50.702 0 017.74-3.342M6.75 15a.75.75 0 100-1.5.75.75 0 000 1.5zm0 0v-3.675A55.378 55.378 0 0112 8.443m-7.007 11.55A5.981 5.981 0 006.75 15.75v-1.5"
      />
    </svg>
  );
}
