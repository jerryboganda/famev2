"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { enrollmentApi, type Enrollment } from "@/lib/enrollment-api";
import { PageHeader } from "@/components/ui/page-header";
import { EmptyState } from "@/components/ui/empty-state";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";

export default function StudentCoursesPage() {
  const [enrollments, setEnrollments] = useState<Enrollment[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    enrollmentApi
      .listMyEnrollments()
      .then(setEnrollments)
      .catch(() => {})
      .finally(() => setIsLoading(false));
  }, []);

  if (isLoading) {
    return (
      <div className="flex items-center justify-center py-20">
        <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="My Courses"
        description="Courses you are enrolled in"
      >
        <Link href="/courses">
          <Button variant="outline">Browse Courses</Button>
        </Link>
      </PageHeader>

      {enrollments.length === 0 ? (
        <EmptyState
          icon={
            <svg className="h-6 w-6" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={1.5}>
              <path strokeLinecap="round" strokeLinejoin="round" d="M12 6.042A8.967 8.967 0 006 3.75c-1.052 0-2.062.18-3 .512v14.25A8.987 8.987 0 016 18c2.305 0 4.408.867 6 2.292m0-14.25a8.966 8.966 0 016-2.292c1.052 0 2.062.18 3 .512v14.25A8.987 8.987 0 0018 18a8.967 8.967 0 00-6 2.292m0-14.25v14.25" />
            </svg>
          }
          title="No enrolled courses"
          description="You haven't enrolled in any courses yet. Browse our catalog to get started."
          action={
            <Link href="/courses">
              <Button>Browse Courses</Button>
            </Link>
          }
        />
      ) : (
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {enrollments.map((enrollment) => (
            <div
              key={enrollment.id}
              className="rounded-xl border border-gray-200 bg-white p-5 shadow-sm"
            >
              <div className="flex items-center justify-between">
                <h3 className="font-semibold text-gray-900">
                  {enrollment.planName}
                </h3>
                <Badge
                  variant={
                    enrollment.status === "Active"
                      ? "success"
                      : enrollment.status === "Expired"
                        ? "warning"
                        : "secondary"
                  }
                >
                  {enrollment.status}
                </Badge>
              </div>
              <div className="mt-3 space-y-1 text-sm text-gray-500">
                <p>
                  Started:{" "}
                  {new Date(enrollment.startDate).toLocaleDateString()}
                </p>
                {enrollment.expiresAt && (
                  <p>
                    Expires:{" "}
                    {new Date(enrollment.expiresAt).toLocaleDateString()}
                  </p>
                )}
                <p>
                  Paid: {enrollment.currency}{" "}
                  {enrollment.amountPaid.toLocaleString()}
                </p>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
