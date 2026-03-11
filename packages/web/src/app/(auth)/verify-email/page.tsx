"use client";

import { useEffect, useState, Suspense } from "react";
import { useSearchParams } from "next/navigation";
import Link from "next/link";
import { apiClient, type ApiError } from "@/lib/api-client";
import { Button } from "@/components/ui/button";

type Status = "loading" | "success" | "error";

export default function VerifyEmailPage() {
  return (
    <Suspense
      fallback={
        <div className="flex flex-col items-center gap-4 text-center">
          <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
          <h2 className="text-lg font-semibold text-gray-900">
            Verifying your email...
          </h2>
        </div>
      }
    >
      <VerifyEmailContent />
    </Suspense>
  );
}

function VerifyEmailContent() {
  const searchParams = useSearchParams();
  const userId = searchParams.get("userId") ?? "";
  const token = searchParams.get("token") ?? "";

  const [status, setStatus] = useState<Status>("loading");
  const [errorMessage, setErrorMessage] = useState("");

  useEffect(() => {
    if (!userId || !token) {
      setStatus("error");
      setErrorMessage("Invalid verification link. Missing required parameters.");
      return;
    }

    apiClient
      .post("/api/auth/verify-email", { userId, token })
      .then(() => setStatus("success"))
      .catch((err) => {
        const apiErr = err as ApiError;
        setErrorMessage(
          apiErr.message || "Email verification failed. The link may have expired."
        );
        setStatus("error");
      });
  }, [userId, token]);

  if (status === "loading") {
    return (
      <div className="flex flex-col items-center gap-4 text-center">
        <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
        <h2 className="text-lg font-semibold text-gray-900">
          Verifying your email...
        </h2>
        <p className="text-sm text-gray-500">
          Please wait while we confirm your email address.
        </p>
      </div>
    );
  }

  if (status === "success") {
    return (
      <div className="space-y-4 text-center">
        <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-green-100">
          <svg className="h-6 w-6 text-green-600" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={2}>
            <path strokeLinecap="round" strokeLinejoin="round" d="M4.5 12.75l6 6 9-13.5" />
          </svg>
        </div>
        <h2 className="text-xl font-bold text-gray-900">Email Verified!</h2>
        <p className="text-sm text-gray-500">
          Your email has been successfully verified. You can now access all platform features.
        </p>
        <Link href="/login">
          <Button className="w-full">Continue to Sign In</Button>
        </Link>
      </div>
    );
  }

  return (
    <div className="space-y-4 text-center">
      <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-red-100">
        <svg className="h-6 w-6 text-red-600" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={2}>
          <path strokeLinecap="round" strokeLinejoin="round" d="M6 18L18 6M6 6l12 12" />
        </svg>
      </div>
      <h2 className="text-xl font-bold text-gray-900">Verification Failed</h2>
      <p className="text-sm text-gray-500">{errorMessage}</p>
      <Link href="/login">
        <Button variant="outline" className="w-full">
          Go to Sign In
        </Button>
      </Link>
    </div>
  );
}
