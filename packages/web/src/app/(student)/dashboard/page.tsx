"use client";

import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { useAuthStore } from "@/lib/auth-store";
import { PageHeader } from "@/components/ui/page-header";
import { StatCard } from "@/components/ui/stat-card";

export default function DashboardPage() {
  const router = useRouter();
  const { user, fetchMe, isLoading } = useAuthStore();

  useEffect(() => {
    const token = localStorage.getItem("fame_access_token");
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
      <div className="flex min-h-[60vh] items-center justify-center">
        <div className="flex flex-col items-center gap-3">
          <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
          <p className="text-sm text-gray-500">Loading your dashboard...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title={`Welcome back, ${user.firstName}!`}
        description="Here's an overview of your learning progress."
      />

      {/* Stats cards */}
      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <StatCard label="Enrolled Courses" value="0" icon={<span className="text-2xl">📚</span>} />
        <StatCard label="Completed Exams" value="0" icon={<span className="text-2xl">✅</span>} />
        <StatCard label="Practice MCQs" value="0" icon={<span className="text-2xl">📝</span>} />
        <StatCard label="Study Hours" value="0h" icon={<span className="text-2xl">⏱️</span>} />
      </div>

      {/* Quick actions */}
      <div>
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
              href: "/dashboard/my-exams",
            },
            {
              title: "Mock Exams",
              description: "Take full-length mock examinations",
              href: "/exams",
            },
          ].map((action) => (
            <button
              key={action.title}
              onClick={() => router.push(action.href)}
              className="rounded-xl border border-gray-200 bg-white p-5 text-left shadow-sm hover:border-teal-300 hover:shadow-md transition-all"
            >
              <h3 className="font-semibold text-gray-900">{action.title}</h3>
              <p className="mt-1 text-sm text-gray-500">
                {action.description}
              </p>
            </button>
          ))}
        </div>
      </div>
    </div>
  );
}
