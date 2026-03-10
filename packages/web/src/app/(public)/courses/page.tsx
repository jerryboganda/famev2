"use client";

import Link from "next/link";
import { useEffect, useState } from "react";
import { catalogApi, type ExamTrack, type CourseListItem, type PagedList } from "@/lib/catalog-api";

export default function CoursesPage() {
  const [tracks, setTracks] = useState<ExamTrack[]>([]);
  const [courses, setCourses] = useState<PagedList<CourseListItem> | null>(null);
  const [selectedTrack, setSelectedTrack] = useState<string | null>(null);
  const [search, setSearch] = useState("");
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    catalogApi.listExamTracks().then(setTracks).catch(() => {});
  }, []);

  useEffect(() => {
    setIsLoading(true);
    catalogApi
      .listCourses({
        examTrackId: selectedTrack ?? undefined,
        status: "Published",
        search: search || undefined,
        pageSize: 20,
      })
      .then(setCourses)
      .catch(() => {})
      .finally(() => setIsLoading(false));
  }, [selectedTrack, search]);

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header */}
      <header className="border-b bg-white shadow-sm">
        <div className="mx-auto flex max-w-7xl items-center justify-between px-6 py-4">
          <div className="flex items-center gap-3">
            <Link href="/dashboard" className="flex items-center gap-3">
              <div className="flex h-9 w-9 items-center justify-center rounded-lg bg-teal-700 text-sm font-bold text-white">
                F
              </div>
              <span className="text-lg font-semibold text-gray-900">Courses</span>
            </Link>
          </div>
          <div className="relative w-80">
            <input
              type="text"
              placeholder="Search courses..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              className="w-full rounded-lg border border-gray-300 py-2 pl-10 pr-4 text-sm text-gray-900 placeholder:text-gray-400 focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
            />
            <svg
              className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-gray-400"
              fill="none"
              viewBox="0 0 24 24"
              strokeWidth={2}
              stroke="currentColor"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                d="M21 21l-5.197-5.197m0 0A7.5 7.5 0 105.196 5.196a7.5 7.5 0 0010.607 10.607z"
              />
            </svg>
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-7xl px-6 py-8">
        {/* Exam Track Filter */}
        <div className="flex flex-wrap items-center gap-2">
          <button
            onClick={() => setSelectedTrack(null)}
            className={`rounded-full px-4 py-1.5 text-sm font-medium transition-colors ${
              !selectedTrack
                ? "bg-teal-700 text-white"
                : "bg-white text-gray-600 border border-gray-300 hover:border-teal-500"
            }`}
          >
            All Tracks
          </button>
          {tracks.map((track) => (
            <button
              key={track.id}
              onClick={() => setSelectedTrack(track.id)}
              className={`rounded-full px-4 py-1.5 text-sm font-medium transition-colors ${
                selectedTrack === track.id
                  ? "bg-teal-700 text-white"
                  : "bg-white text-gray-600 border border-gray-300 hover:border-teal-500"
              }`}
            >
              {track.name}
              <span className="ml-1.5 text-xs opacity-70">({track.courseCount})</span>
            </button>
          ))}
        </div>

        {/* Course Grid */}
        {isLoading ? (
          <div className="mt-12 flex justify-center">
            <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
          </div>
        ) : !courses || courses.items.length === 0 ? (
          <div className="mt-12 text-center text-gray-500">
            <p className="text-lg font-medium">No courses found</p>
            <p className="mt-1 text-sm">Try adjusting your search or filter criteria.</p>
          </div>
        ) : (
          <>
            <p className="mt-6 text-sm text-gray-500">
              {courses.totalCount} course{courses.totalCount !== 1 ? "s" : ""} found
            </p>
            <div className="mt-4 grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
              {courses.items.map((course) => (
                <CourseCard key={course.id} course={course} />
              ))}
            </div>
          </>
        )}
      </main>
    </div>
  );
}

function CourseCard({ course }: { course: CourseListItem }) {
  const hours = Math.floor(course.durationMinutes / 60);
  const mins = course.durationMinutes % 60;
  const duration = hours > 0 ? `${hours}h ${mins}m` : `${mins}m`;

  return (
    <Link
      href={`/courses/${course.slug}`}
      className="group overflow-hidden rounded-xl border border-gray-200 bg-white shadow-sm transition-all hover:shadow-md hover:border-teal-300"
    >
      {/* Thumbnail */}
      <div className="aspect-video w-full bg-gray-100 relative overflow-hidden">
        {course.thumbnailUrl ? (
          // eslint-disable-next-line @next/next/no-img-element
          <img
            src={course.thumbnailUrl}
            alt={course.title}
            className="h-full w-full object-cover transition-transform group-hover:scale-105"
          />
        ) : (
          <div className="flex h-full items-center justify-center bg-gradient-to-br from-teal-50 to-teal-100">
            <span className="text-4xl">📚</span>
          </div>
        )}
        {course.isFeatured && (
          <span className="absolute top-2 right-2 rounded-full bg-amber-500 px-2.5 py-0.5 text-xs font-semibold text-white">
            Featured
          </span>
        )}
      </div>

      {/* Content */}
      <div className="p-4">
        <div className="flex items-center gap-2 text-xs text-gray-500">
          <span className="rounded bg-teal-50 px-2 py-0.5 font-medium text-teal-700">
            {course.examTrackName}
          </span>
          <span className="capitalize">{course.level.toLowerCase()}</span>
        </div>

        <h3 className="mt-2 font-semibold text-gray-900 line-clamp-2 group-hover:text-teal-700 transition-colors">
          {course.title}
        </h3>

        {course.subtitle && (
          <p className="mt-1 text-sm text-gray-500 line-clamp-1">{course.subtitle}</p>
        )}

        <div className="mt-3 flex items-center justify-between text-xs text-gray-500">
          <div className="flex items-center gap-3">
            <span>{course.lectureCount} lectures</span>
            <span>{duration}</span>
          </div>
          <span className="font-semibold text-gray-900">
            {course.pricePkr === null || course.pricePkr === 0
              ? "Free"
              : `PKR ${course.pricePkr.toLocaleString()}`}
          </span>
        </div>

        {course.instructorName && (
          <p className="mt-2 text-xs text-gray-400">by {course.instructorName}</p>
        )}
      </div>
    </Link>
  );
}
