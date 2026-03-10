"use client";

import Link from "next/link";
import { useEffect, useState } from "react";
import { useParams } from "next/navigation";
import { catalogApi, type CourseDetail } from "@/lib/catalog-api";

export default function CourseDetailPage() {
  const params = useParams<{ slug: string }>();
  const [course, setCourse] = useState<CourseDetail | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [expandedSections, setExpandedSections] = useState<Set<string>>(new Set());

  useEffect(() => {
    if (!params.slug) return;
    setIsLoading(true);
    catalogApi
      .getCourseBySlug(params.slug)
      .then((data) => {
        setCourse(data);
        // Expand first section by default
        if (data.sections.length > 0) {
          setExpandedSections(new Set([data.sections[0].id]));
        }
      })
      .catch(() => setError("Course not found."))
      .finally(() => setIsLoading(false));
  }, [params.slug]);

  const toggleSection = (id: string) => {
    setExpandedSections((prev) => {
      const next = new Set(prev);
      if (next.has(id)) {
        next.delete(id);
      } else {
        next.add(id);
      }
      return next;
    });
  };

  if (isLoading) {
    return (
      <div className="flex min-h-screen items-center justify-center">
        <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
      </div>
    );
  }

  if (error || !course) {
    return (
      <div className="flex min-h-screen flex-col items-center justify-center gap-4">
        <p className="text-lg text-gray-500">{error || "Course not found."}</p>
        <Link href="/courses" className="text-sm font-semibold text-teal-700 hover:text-teal-800">
          &larr; Back to courses
        </Link>
      </div>
    );
  }

  const hours = Math.floor(course.durationMinutes / 60);
  const mins = course.durationMinutes % 60;
  const duration = hours > 0 ? `${hours}h ${mins}m` : `${mins}m`;
  const totalLectures = course.sections.reduce((sum, s) => sum + s.lectures.length, 0);

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Hero */}
      <div className="bg-gradient-to-r from-teal-800 to-teal-900">
        <div className="mx-auto max-w-7xl px-6 py-12">
          <Link
            href="/courses"
            className="mb-4 inline-flex items-center gap-1 text-sm text-teal-200 hover:text-white transition-colors"
          >
            <svg className="h-4 w-4" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" d="M15.75 19.5L8.25 12l7.5-7.5" />
            </svg>
            All Courses
          </Link>

          <div className="grid gap-8 lg:grid-cols-3">
            <div className="lg:col-span-2">
              <div className="flex flex-wrap gap-2 mb-3">
                <span className="rounded-full bg-teal-700/50 px-3 py-0.5 text-xs font-medium text-teal-100">
                  {course.examTrackName}
                </span>
                <span className="rounded-full bg-teal-700/50 px-3 py-0.5 text-xs font-medium capitalize text-teal-100">
                  {course.level.toLowerCase()}
                </span>
                {course.tags.map((tag) => (
                  <span
                    key={tag}
                    className="rounded-full bg-teal-700/30 px-3 py-0.5 text-xs text-teal-200"
                  >
                    {tag}
                  </span>
                ))}
              </div>

              <h1 className="text-3xl font-bold text-white">{course.title}</h1>
              {course.subtitle && (
                <p className="mt-2 text-lg text-teal-100">{course.subtitle}</p>
              )}

              <div className="mt-4 flex flex-wrap items-center gap-4 text-sm text-teal-200">
                <span>{totalLectures} lectures</span>
                <span>&bull;</span>
                <span>{duration} total</span>
                <span>&bull;</span>
                <span>{course.sections.length} sections</span>
                {course.instructorName && (
                  <>
                    <span>&bull;</span>
                    <span>by {course.instructorName}</span>
                  </>
                )}
              </div>
            </div>

            {/* Price / Enroll Card */}
            <div className="rounded-xl bg-white p-6 shadow-lg">
              {course.thumbnailUrl && (
                // eslint-disable-next-line @next/next/no-img-element
                <img
                  src={course.thumbnailUrl}
                  alt={course.title}
                  className="mb-4 aspect-video w-full rounded-lg object-cover"
                />
              )}
              <p className="text-3xl font-bold text-gray-900">
                {course.pricePkr === null || course.pricePkr === 0
                  ? "Free"
                  : `PKR ${course.pricePkr.toLocaleString()}`}
              </p>
              {course.priceUsd !== null && course.priceUsd > 0 && (
                <p className="text-sm text-gray-500">USD ${course.priceUsd}</p>
              )}
              <button className="mt-4 w-full rounded-lg bg-teal-700 px-4 py-3 text-sm font-semibold text-white hover:bg-teal-800 transition-colors">
                Enroll Now
              </button>
              {course.previewVideoUrl && (
                <button className="mt-2 w-full rounded-lg border border-gray-300 px-4 py-3 text-sm font-semibold text-gray-700 hover:bg-gray-50 transition-colors">
                  Watch Preview
                </button>
              )}
            </div>
          </div>
        </div>
      </div>

      {/* Content */}
      <main className="mx-auto max-w-7xl px-6 py-8">
        <div className="grid gap-8 lg:grid-cols-3">
          <div className="lg:col-span-2 space-y-8">
            {/* Description */}
            {course.description && (
              <section>
                <h2 className="text-xl font-semibold text-gray-900">About this course</h2>
                <div
                  className="mt-3 prose prose-gray max-w-none text-gray-600"
                  dangerouslySetInnerHTML={{ __html: course.description }}
                />
              </section>
            )}

            {/* Curriculum */}
            <section>
              <h2 className="text-xl font-semibold text-gray-900">Course Content</h2>
              <p className="mt-1 text-sm text-gray-500">
                {course.sections.length} sections &bull; {totalLectures} lectures &bull; {duration} total
              </p>

              <div className="mt-4 divide-y rounded-xl border bg-white">
                {course.sections.map((section) => (
                  <div key={section.id}>
                    <button
                      onClick={() => toggleSection(section.id)}
                      className="flex w-full items-center justify-between px-5 py-4 text-left hover:bg-gray-50 transition-colors"
                    >
                      <div className="flex items-center gap-3">
                        <svg
                          className={`h-4 w-4 text-gray-400 transition-transform ${
                            expandedSections.has(section.id) ? "rotate-90" : ""
                          }`}
                          fill="none"
                          viewBox="0 0 24 24"
                          strokeWidth={2}
                          stroke="currentColor"
                        >
                          <path strokeLinecap="round" strokeLinejoin="round" d="M8.25 4.5l7.5 7.5-7.5 7.5" />
                        </svg>
                        <span className="font-medium text-gray-900">{section.title}</span>
                      </div>
                      <span className="text-xs text-gray-500">
                        {section.lectures.length} lecture{section.lectures.length !== 1 ? "s" : ""}
                      </span>
                    </button>

                    {expandedSections.has(section.id) && (
                      <div className="border-t bg-gray-50 px-5 py-2">
                        {section.lectures.map((lecture) => (
                          <div
                            key={lecture.id}
                            className="flex items-center justify-between py-2.5 text-sm"
                          >
                            <div className="flex items-center gap-3">
                              <LectureIcon type={lecture.type} />
                              <span className="text-gray-700">{lecture.title}</span>
                              {lecture.isFreePreview && (
                                <span className="rounded bg-green-100 px-1.5 py-0.5 text-xs font-medium text-green-700">
                                  Preview
                                </span>
                              )}
                            </div>
                            {lecture.durationMinutes > 0 && (
                              <span className="text-xs text-gray-400">
                                {lecture.durationMinutes}m
                              </span>
                            )}
                          </div>
                        ))}
                      </div>
                    )}
                  </div>
                ))}
              </div>
            </section>
          </div>
        </div>
      </main>
    </div>
  );
}

function LectureIcon({ type }: { type: string }) {
  switch (type) {
    case "Video":
      return (
        <svg className="h-4 w-4 text-teal-600" fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor">
          <path strokeLinecap="round" strokeLinejoin="round" d="M5.25 5.653c0-.856.917-1.398 1.667-.986l11.54 6.347a1.125 1.125 0 010 1.972l-11.54 6.347a1.125 1.125 0 01-1.667-.986V5.653z" />
        </svg>
      );
    case "Text":
      return (
        <svg className="h-4 w-4 text-blue-600" fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor">
          <path strokeLinecap="round" strokeLinejoin="round" d="M19.5 14.25v-2.625a3.375 3.375 0 00-3.375-3.375h-1.5A1.125 1.125 0 0113.5 7.125v-1.5a3.375 3.375 0 00-3.375-3.375H8.25m0 12.75h7.5m-7.5 3H12M10.5 2.25H5.625c-.621 0-1.125.504-1.125 1.125v17.25c0 .621.504 1.125 1.125 1.125h12.75c.621 0 1.125-.504 1.125-1.125V11.25a9 9 0 00-9-9z" />
        </svg>
      );
    case "Pdf":
      return (
        <svg className="h-4 w-4 text-red-600" fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor">
          <path strokeLinecap="round" strokeLinejoin="round" d="M19.5 14.25v-2.625a3.375 3.375 0 00-3.375-3.375h-1.5A1.125 1.125 0 0113.5 7.125v-1.5a3.375 3.375 0 00-3.375-3.375H8.25m2.25 0H5.625c-.621 0-1.125.504-1.125 1.125v17.25c0 .621.504 1.125 1.125 1.125h12.75c.621 0 1.125-.504 1.125-1.125V11.25a9 9 0 00-9-9z" />
        </svg>
      );
    default:
      return (
        <svg className="h-4 w-4 text-gray-400" fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor">
          <path strokeLinecap="round" strokeLinejoin="round" d="M9.879 7.519c1.171-1.025 3.071-1.025 4.242 0 1.172 1.025 1.172 2.687 0 3.712-.203.179-.43.326-.67.442-.745.361-1.45.999-1.45 1.827v.75M21 12a9 9 0 11-18 0 9 9 0 0118 0zm-9 5.25h.008v.008H12v-.008z" />
        </svg>
      );
  }
}
