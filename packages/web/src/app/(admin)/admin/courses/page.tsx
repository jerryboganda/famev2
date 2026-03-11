"use client";

import { useState, useCallback } from "react";
import {
  useCourses,
  useExamTracks,
  useCreateCourse,
  usePublishCourse,
  useDeleteCourse,
} from "@/hooks/use-catalog";
import type { CourseStatus, CreateCourseRequest, DifficultyLevel } from "@/lib/catalog-api";

type Modal = "none" | "create";

export default function AdminCoursesPage() {
  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState<CourseStatus | "">("");
  const [trackFilter, setTrackFilter] = useState("");
  const [modal, setModal] = useState<Modal>("none");

  const { data: coursesData, isLoading } = useCourses({
    search: search || undefined,
    status: (statusFilter as CourseStatus) || undefined,
    examTrackId: trackFilter || undefined,
    pageSize: 50,
  });
  const { data: tracks = [] } = useExamTracks(true);

  const createCourse = useCreateCourse();
  const publishCourse = usePublishCourse();
  const deleteCourse = useDeleteCourse();

  const courses = coursesData?.items ?? [];

  const handleCreate = useCallback(
    async (data: CreateCourseRequest) => {
      await createCourse.mutateAsync(data);
      setModal("none");
    },
    [createCourse]
  );

  const handlePublish = useCallback(
    (id: string) => {
      if (window.confirm("Publish this course? It will be visible to students.")) {
        publishCourse.mutate(id);
      }
    },
    [publishCourse]
  );

  const handleDelete = useCallback(
    (id: string) => {
      if (window.confirm("Delete this course? This action cannot be undone.")) {
        deleteCourse.mutate(id);
      }
    },
    [deleteCourse]
  );

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Courses</h1>
          <p className="mt-1 text-sm text-gray-500">
            Manage all courses — create, publish, and remove.
          </p>
        </div>
        <button
          type="button"
          onClick={() => setModal("create")}
          className="rounded-lg bg-teal-700 px-4 py-2 text-sm font-semibold text-white hover:bg-teal-800"
        >
          + New Course
        </button>
      </div>

      {/* Filters */}
      <div className="flex flex-wrap gap-3">
        <input
          type="text"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          placeholder="Search courses..."
          className="rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
        />
        <select
          value={statusFilter}
          onChange={(e) => setStatusFilter(e.target.value as CourseStatus | "")}
          className="rounded-lg border border-gray-300 px-3 py-2 text-sm"
        >
          <option value="">All Statuses</option>
          <option value="Draft">Draft</option>
          <option value="Published">Published</option>
          <option value="Archived">Archived</option>
        </select>
        <select
          value={trackFilter}
          onChange={(e) => setTrackFilter(e.target.value)}
          className="rounded-lg border border-gray-300 px-3 py-2 text-sm"
        >
          <option value="">All Tracks</option>
          {tracks.map((t) => (
            <option key={t.id} value={t.id}>
              {t.name}
            </option>
          ))}
        </select>
      </div>

      {/* Table */}
      {isLoading ? (
        <div className="py-12 text-center text-gray-500">Loading courses...</div>
      ) : courses.length === 0 ? (
        <div className="py-12 text-center text-gray-400">
          No courses found. Create one to get started.
        </div>
      ) : (
        <div className="overflow-x-auto rounded-xl border border-gray-200 bg-white">
          <table className="min-w-full divide-y divide-gray-200">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase tracking-wider text-gray-500">Course</th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase tracking-wider text-gray-500">Track</th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase tracking-wider text-gray-500">Level</th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase tracking-wider text-gray-500">Lectures</th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase tracking-wider text-gray-500">Status</th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase tracking-wider text-gray-500">Price (PKR)</th>
                <th className="px-4 py-3 text-right text-xs font-medium uppercase tracking-wider text-gray-500">Actions</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-200">
              {courses.map((course) => (
                <tr key={course.id} className="hover:bg-gray-50">
                  <td className="px-4 py-3">
                    <div className="text-sm font-medium text-gray-900">{course.title}</div>
                    <div className="text-xs text-gray-400">{course.slug}</div>
                  </td>
                  <td className="px-4 py-3 text-sm text-gray-600">{course.examTrackName}</td>
                  <td className="px-4 py-3">
                    <span className={`inline-flex rounded-full px-2 py-0.5 text-xs font-medium ${
                      course.level === "Advanced" ? "bg-red-50 text-red-700"
                        : course.level === "Intermediate" ? "bg-yellow-50 text-yellow-700"
                        : "bg-green-50 text-green-700"
                    }`}>{course.level}</span>
                  </td>
                  <td className="px-4 py-3 text-sm text-gray-600">{course.lectureCount}</td>
                  <td className="px-4 py-3">
                    <span className={`inline-flex rounded-full px-2 py-0.5 text-xs font-medium ${
                      course.status === "Published" ? "bg-green-50 text-green-700"
                        : course.status === "Archived" ? "bg-gray-100 text-gray-500"
                        : "bg-amber-50 text-amber-700"
                    }`}>{course.status}</span>
                  </td>
                  <td className="px-4 py-3 text-sm text-gray-600">
                    {course.pricePkr != null ? `Rs ${course.pricePkr.toLocaleString()}` : "—"}
                  </td>
                  <td className="px-4 py-3 text-right">
                    <div className="flex justify-end gap-2">
                      {course.status === "Draft" && (
                        <button type="button" onClick={() => handlePublish(course.id)}
                          className="rounded border border-green-200 px-2 py-1 text-xs font-medium text-green-700 hover:bg-green-50">
                          Publish
                        </button>
                      )}
                      <button type="button" onClick={() => handleDelete(course.id)}
                        className="rounded border border-red-200 px-2 py-1 text-xs font-medium text-red-600 hover:bg-red-50">
                        Delete
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {/* Create Modal */}
      {modal === "create" && (
        <CreateCourseModal
          tracks={tracks}
          onClose={() => setModal("none")}
          onSubmit={handleCreate}
          isPending={createCourse.isPending}
        />
      )}
    </div>
  );
}

// ─── Create Course Modal ─────────────────────────────────

function CreateCourseModal({
  tracks,
  onClose,
  onSubmit,
  isPending,
}: {
  tracks: { id: string; name: string }[];
  onClose: () => void;
  onSubmit: (data: CreateCourseRequest) => void;
  isPending: boolean;
}) {
  const [title, setTitle] = useState("");
  const [slug, setSlug] = useState("");
  const [examTrackId, setExamTrackId] = useState("");
  const [level, setLevel] = useState<DifficultyLevel>("Beginner");
  const [description, setDescription] = useState("");
  const [pricePkr, setPricePkr] = useState("");
  const [priceUsd, setPriceUsd] = useState("");

  const autoSlug = (t: string) =>
    t.toLowerCase().replace(/[^a-z0-9]+/g, "-").replace(/^-|-$/g, "");

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40">
      <div className="w-full max-w-lg rounded-2xl bg-white p-6 shadow-xl">
        <h2 className="text-lg font-bold text-gray-900">Create New Course</h2>
        <div className="mt-4 space-y-4">
          <div>
            <label className="block text-sm font-medium text-gray-700">Title *</label>
            <input type="text" value={title}
              onChange={(e) => { setTitle(e.target.value); setSlug(autoSlug(e.target.value)); }}
              className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500" />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700">Slug</label>
            <input type="text" value={slug} onChange={(e) => setSlug(e.target.value)}
              className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm" />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700">Exam Track *</label>
            <select value={examTrackId} onChange={(e) => setExamTrackId(e.target.value)}
              className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm">
              <option value="">Select track...</option>
              {tracks.map((t) => <option key={t.id} value={t.id}>{t.name}</option>)}
            </select>
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700">Level</label>
            <select value={level} onChange={(e) => setLevel(e.target.value as DifficultyLevel)}
              className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm">
              <option value="Beginner">Beginner</option>
              <option value="Intermediate">Intermediate</option>
              <option value="Advanced">Advanced</option>
            </select>
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700">Description</label>
            <textarea value={description} onChange={(e) => setDescription(e.target.value)}
              rows={3} className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm" />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium text-gray-700">Price (PKR)</label>
              <input type="number" value={pricePkr} onChange={(e) => setPricePkr(e.target.value)}
                className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm" />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700">Price (USD)</label>
              <input type="number" value={priceUsd} onChange={(e) => setPriceUsd(e.target.value)}
                className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm" />
            </div>
          </div>
        </div>
        <div className="mt-6 flex justify-end gap-3">
          <button type="button" onClick={onClose}
            className="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50">
            Cancel
          </button>
          <button type="button" disabled={!title || !examTrackId || isPending}
            onClick={() => onSubmit({
              title, slug, examTrackId, level,
              description: description || null,
              pricePkr: pricePkr ? Number(pricePkr) : null,
              priceUsd: priceUsd ? Number(priceUsd) : null,
            })}
            className="rounded-lg bg-teal-700 px-4 py-2 text-sm font-semibold text-white hover:bg-teal-800 disabled:opacity-50">
            {isPending ? "Creating..." : "Create Course"}
          </button>
        </div>
      </div>
    </div>
  );
}
