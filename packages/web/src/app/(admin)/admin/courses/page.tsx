"use client";

import { useEffect, useState } from "react";
import { catalogApi, type CourseListItem } from "@/lib/catalog-api";
import { PageHeader } from "@/components/ui/page-header";
import { DataTable } from "@/components/ui/data-table";
import { Badge } from "@/components/ui/badge";

export default function AdminCoursesPage() {
  const [courses, setCourses] = useState<CourseListItem[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    catalogApi
      .listCourses({ pageSize: 100 })
      .then((data) => setCourses(data.items))
      .catch(() => {})
      .finally(() => setIsLoading(false));
  }, []);

  return (
    <div className="space-y-6">
      <PageHeader
        title="Courses"
        description="Manage all courses on the platform"
      />

      <DataTable
        columns={[
          {
            key: "title",
            header: "Title",
            render: (c) => (
              <div>
                <p className="font-medium text-gray-900">{c.title}</p>
                <p className="text-xs text-gray-500">{c.examTrackName}</p>
              </div>
            ),
          },
          {
            key: "level",
            header: "Level",
            render: (c) => (
              <Badge
                variant={
                  c.level === "Beginner"
                    ? "success"
                    : c.level === "Intermediate"
                      ? "warning"
                      : "default"
                }
              >
                {c.level}
              </Badge>
            ),
          },
          {
            key: "lectureCount",
            header: "Lectures",
          },
          {
            key: "status",
            header: "Status",
            render: (c) => (
              <Badge
                variant={
                  c.status === "Published"
                    ? "success"
                    : c.status === "Draft"
                      ? "secondary"
                      : "default"
                }
              >
                {c.status}
              </Badge>
            ),
          },
          {
            key: "pricePkr",
            header: "Price (PKR)",
            render: (c) =>
              c.pricePkr != null
                ? `₨ ${c.pricePkr.toLocaleString()}`
                : "Free",
          },
        ]}
        data={courses}
        keyExtractor={(c) => c.id}
        isLoading={isLoading}
        emptyMessage="No courses found"
      />
    </div>
  );
}
