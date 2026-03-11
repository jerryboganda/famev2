"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { catalogApi, type ExamTrack } from "@/lib/catalog-api";
import { profileApi } from "@/lib/profile-api";
import { useAuthStore } from "@/lib/auth-store";

const steps = ["Welcome", "Choose Your Track", "Ready!"] as const;

export default function OnboardingPage() {
  const router = useRouter();
  const queryClient = useQueryClient();
  const user = useAuthStore((s) => s.user);
  const [currentStep, setCurrentStep] = useState(0);
  const [selectedTrack, setSelectedTrack] = useState<string | null>(null);

  const { data: examTracks = [] } = useQuery<ExamTrack[]>({
    queryKey: ["exam-tracks"],
    queryFn: () => catalogApi.listExamTracks(),
  });

  const updateProfile = useMutation({
    mutationFn: () =>
      profileApi.update({
        firstName: user?.firstName ?? "",
        lastName: user?.lastName ?? "",
        examTrackPreference: selectedTrack ?? undefined,
      }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["auth", "me"] });
    },
  });

  const handleNext = () => {
    if (currentStep < steps.length - 1) {
      setCurrentStep(currentStep + 1);
    }
  };

  const handleFinish = async () => {
    await updateProfile.mutateAsync();
    router.replace("/dashboard");
  };

  return (
    <div className="flex min-h-screen items-center justify-center bg-gradient-to-br from-teal-50 to-white px-4">
      <div className="w-full max-w-xl">
        {/* Progress bar */}
        <div className="mb-8 flex items-center gap-2">
          {steps.map((step, idx) => (
            <div key={step} className="flex flex-1 items-center">
              <div
                className={`flex h-8 w-8 items-center justify-center rounded-full text-sm font-semibold ${
                  idx <= currentStep
                    ? "bg-teal-700 text-white"
                    : "bg-gray-200 text-gray-400"
                }`}
              >
                {idx + 1}
              </div>
              {idx < steps.length - 1 && (
                <div
                  className={`mx-2 h-0.5 flex-1 ${
                    idx < currentStep ? "bg-teal-700" : "bg-gray-200"
                  }`}
                />
              )}
            </div>
          ))}
        </div>

        <div className="rounded-2xl border border-gray-200 bg-white p-8 shadow-lg">
          {/* Step 0: Welcome */}
          {currentStep === 0 && (
            <div className="text-center">
              <div className="mx-auto flex h-20 w-20 items-center justify-center rounded-2xl bg-teal-100">
                <span className="text-4xl">🎉</span>
              </div>
              <h1 className="mt-6 text-2xl font-bold text-gray-900">
                Welcome to FAME, {user?.firstName ?? "Student"}!
              </h1>
              <p className="mt-3 text-gray-500">
                Let&apos;s get you set up for success. This will only take a moment.
              </p>
              <button
                type="button"
                onClick={handleNext}
                className="mt-8 rounded-lg bg-teal-700 px-8 py-3 text-sm font-semibold text-white hover:bg-teal-800"
              >
                Let&apos;s Get Started →
              </button>
            </div>
          )}

          {/* Step 1: Track selection */}
          {currentStep === 1 && (
            <div>
              <h2 className="text-xl font-bold text-gray-900">
                Choose Your Exam Track
              </h2>
              <p className="mt-2 text-sm text-gray-500">
                Select the exam you&apos;re preparing for. This helps us personalize your experience.
              </p>
              <div className="mt-6 grid gap-3">
                {examTracks
                  .filter((t) => t.isActive)
                  .map((track) => (
                    <button
                      key={track.id}
                      type="button"
                      onClick={() => setSelectedTrack(track.slug)}
                      className={`flex items-center gap-4 rounded-xl border p-4 text-left transition ${
                        selectedTrack === track.slug
                          ? "border-teal-300 bg-teal-50 ring-2 ring-teal-200"
                          : "border-gray-200 hover:border-gray-300 hover:bg-gray-50"
                      }`}
                    >
                      {track.iconUrl ? (
                        <span className="text-2xl">{track.iconUrl}</span>
                      ) : (
                        <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-teal-100 text-lg font-bold text-teal-700">
                          {track.name[0]}
                        </div>
                      )}
                      <div>
                        <div className="font-medium text-gray-900">{track.name}</div>
                        {track.description && (
                          <div className="text-sm text-gray-500">{track.description}</div>
                        )}
                        <div className="mt-0.5 text-xs text-gray-400">
                          {track.courseCount} course{track.courseCount !== 1 ? "s" : ""} available
                        </div>
                      </div>
                    </button>
                  ))}
              </div>
              <div className="mt-6 flex justify-between">
                <button
                  type="button"
                  onClick={() => setCurrentStep(0)}
                  className="text-sm text-gray-500 hover:text-gray-700"
                >
                  ← Back
                </button>
                <button
                  type="button"
                  onClick={handleNext}
                  disabled={!selectedTrack}
                  className="rounded-lg bg-teal-700 px-6 py-2.5 text-sm font-semibold text-white hover:bg-teal-800 disabled:opacity-50"
                >
                  Continue →
                </button>
              </div>
            </div>
          )}

          {/* Step 2: Complete */}
          {currentStep === 2 && (
            <div className="text-center">
              <div className="mx-auto flex h-20 w-20 items-center justify-center rounded-2xl bg-green-100">
                <span className="text-4xl">✅</span>
              </div>
              <h2 className="mt-6 text-xl font-bold text-gray-900">
                You&apos;re All Set!
              </h2>
              <p className="mt-2 text-gray-500">
                Your profile is ready. Head to your dashboard to start learning.
              </p>
              <ul className="mt-6 space-y-2 text-left text-sm text-gray-600">
                <li className="flex items-center gap-2">
                  <span className="text-teal-600">✓</span>
                  Access to course catalog &amp; practice exams
                </li>
                <li className="flex items-center gap-2">
                  <span className="text-teal-600">✓</span>
                  Progress tracking &amp; analytics
                </li>
                <li className="flex items-center gap-2">
                  <span className="text-teal-600">✓</span>
                  Real-time notifications &amp; support
                </li>
              </ul>
              <button
                type="button"
                onClick={handleFinish}
                disabled={updateProfile.isPending}
                className="mt-8 rounded-lg bg-teal-700 px-8 py-3 text-sm font-semibold text-white hover:bg-teal-800 disabled:opacity-50"
              >
                {updateProfile.isPending ? "Setting up..." : "Go to Dashboard →"}
              </button>
              {updateProfile.error && (
                <p className="mt-2 text-xs text-red-500">{updateProfile.error.message}</p>
              )}
            </div>
          )}
        </div>

        {/* Skip link */}
        <div className="mt-4 text-center">
          <button
            type="button"
            onClick={() => router.replace("/dashboard")}
            className="text-sm text-gray-400 hover:text-gray-600"
          >
            Skip for now
          </button>
        </div>
      </div>
    </div>
  );
}
