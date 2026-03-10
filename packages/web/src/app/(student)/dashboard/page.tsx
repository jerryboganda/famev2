"use client";

import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { useAuthStore } from "@/lib/auth-store";

export default function DashboardPage() {
  const router = useRouter();
  const { user, fetchMe, isLoading } = useAuthStore();

  useEffect(() => {
    const token = localStorage.getItem("accessToken");
    if (!token) {
      router.replace("/login");
      return;
    }
    if (!user) {
      fetchMe();
    }
  }, [user, fetchMe, router]);

  if (isLoading || !user) {
    return (
      <div className="flex min-h-screen items-center justify-center">
        <div className="flex flex-col items-center gap-3">
          <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
          <p className="text-sm text-gray-500">Loading your dashboard...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Top nav */}
      <header className="border-b bg-white shadow-sm">
        <div className="mx-auto flex max-w-7xl items-center justify-between px-6 py-4">
          <div className="flex items-center gap-3">
            <div className="flex h-9 w-9 items-center justify-center rounded-lg bg-teal-700 text-sm font-bold text-white">
              F
            </div>
            <span className="text-lg font-semibold text-gray-900">First Aid Made Easy</span>
          </div>
          <div className="flex items-center gap-4">
            <span className="text-sm text-gray-600">
              {user.firstName} {user.lastName}
            </span>
            <button
              onClick={() => {
                useAuthStore.getState().logout();
                router.replace("/login");
              }}
              className="rounded-lg border border-gray-300 px-3 py-1.5 text-sm font-medium text-gray-700 hover:bg-gray-50 transition-colors"
            >
              Sign out
            </button>
          </div>
        </div>
      </header>

      {/* Main content */}
      <main className="mx-auto max-w-7xl px-6 py-8">
        <h1 className="text-2xl font-bold text-gray-900">
          Welcome back, {user.firstName}!
        </h1>
        <p className="mt-1 text-sm text-gray-600">
          Here&apos;s an overview of your learning progress.
        </p>

        {/* Stats cards */}
        <div className="mt-8 grid gap-6 sm:grid-cols-2 lg:grid-cols-4">
          {[
            { label: "Enrolled Courses", value: "0", icon: "📚" },
            { label: "Completed Exams", value: "0", icon: "✅" },
            { label: "Practice MCQs", value: "0", icon: "📝" },
            { label: "Study Hours", value: "0h", icon: "⏱️" },
          ].map((stat) => (
            <div
              key={stat.label}
              className="rounded-xl border bg-white p-5 shadow-sm"
            >
              <div className="flex items-center justify-between">
                <p className="text-sm font-medium text-gray-500">{stat.label}</p>
                <span className="text-2xl">{stat.icon}</span>
              </div>
              <p className="mt-2 text-3xl font-bold text-gray-900">{stat.value}</p>
            </div>
          ))}
        </div>

        {/* Quick actions */}
        <div className="mt-8">
          <h2 className="text-lg font-semibold text-gray-900">Quick Actions</h2>
          <div className="mt-4 grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {[
              {
                title: "Browse Courses",
                description: "Explore our medical exam preparation courses",
                href: "/courses",
              },
              {
                title: "Practice MCQs",
                description: "Test your knowledge with practice questions",
                href: "/mcq",
              },
              {
                title: "Mock Exams",
                description: "Take full-length mock examinations",
                href: "/exams",
              },
            ].map((action) => (
              <button
                key={action.title}
                className="rounded-xl border bg-white p-5 text-left shadow-sm hover:border-teal-300 hover:shadow-md transition-all"
              >
                <h3 className="font-semibold text-gray-900">{action.title}</h3>
                <p className="mt-1 text-sm text-gray-500">{action.description}</p>
              </button>
            ))}
          </div>
        </div>
      </main>
    </div>
  );
}
