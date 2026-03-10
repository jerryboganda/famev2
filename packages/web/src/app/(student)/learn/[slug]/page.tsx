"use client";

import { useState, useEffect, useCallback, useRef } from "react";
import { useParams, useRouter } from "next/navigation";
import { useQuery } from "@tanstack/react-query";
import { catalogApi, type CourseDetail, type SectionDto, type LectureDto } from "@/lib/catalog-api";
import { useCourseProgress, useUpdateProgress, useCompleteLecture } from "@/hooks/use-enrollment";

// ——— Course Player Page ————————————————————————————————

export default function CoursePlayerPage() {
  const params = useParams();
  const router = useRouter();
  const slug = params.slug as string;

  const { data: course, isLoading: courseLoading } = useQuery<CourseDetail>({
    queryKey: ["course", slug],
    queryFn: () => catalogApi.getCourseBySlug(slug),
    enabled: !!slug,
  });

  const { data: progress } = useCourseProgress(course?.id ?? "");
  const updateProgress = useUpdateProgress();
  const completeLecture = useCompleteLecture();

  const [activeLecture, setActiveLecture] = useState<LectureDto | null>(null);
  const [activeSection, setActiveSection] = useState<SectionDto | null>(null);
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const [completedLectures, setCompletedLectures] = useState<Set<string>>(new Set());
  const progressTimer = useRef<ReturnType<typeof setInterval> | null>(null);
  const timeSpentRef = useRef(0);

  // Initialize active lecture from progress or first lecture
  useEffect(() => {
    if (!course) return;
    const allSections = course.sections.filter((s) => s.isPublished);

    if (activeLecture) return; // Already picked

    // Try to resume from last position
    if (progress?.lastLectureId) {
      for (const section of allSections) {
        const lecture = section.lectures.find((l) => l.id === progress.lastLectureId);
        if (lecture) {
          setActiveLecture(lecture);
          setActiveSection(section);
          return;
        }
      }
    }

    // Default to first lecture
    const firstSection = allSections[0];
    const firstLecture = firstSection?.lectures.filter((l) => l.isPublished)[0];
    if (firstSection && firstLecture) {
      setActiveLecture(firstLecture);
      setActiveSection(firstSection);
    }
  }, [course, progress, activeLecture]);

  // Track time spent
  useEffect(() => {
    if (!activeLecture || !course) return;
    timeSpentRef.current = 0;

    progressTimer.current = setInterval(() => {
      timeSpentRef.current += 10;
    }, 10_000);

    return () => {
      if (progressTimer.current) clearInterval(progressTimer.current);
      // Save progress on unmount
      if (course && activeLecture && timeSpentRef.current > 0) {
        updateProgress.mutate({
          courseId: course.id,
          lectureId: activeLecture.id,
          timeSpent: timeSpentRef.current,
        });
      }
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [activeLecture?.id, course?.id]);

  const handleSelectLecture = useCallback(
    (section: SectionDto, lecture: LectureDto) => {
      // Save progress for current lecture before switching
      if (course && activeLecture && timeSpentRef.current > 0) {
        updateProgress.mutate({
          courseId: course.id,
          lectureId: activeLecture.id,
          timeSpent: timeSpentRef.current,
        });
      }
      setActiveLecture(lecture);
      setActiveSection(section);
    },
    [course, activeLecture, updateProgress]
  );

  const handleMarkComplete = useCallback(() => {
    if (!course || !activeLecture) return;
    completeLecture.mutate(
      { courseId: course.id, lectureId: activeLecture.id },
      {
        onSuccess: () => {
          setCompletedLectures((prev) => new Set(prev).add(activeLecture.id));
        },
      }
    );
  }, [course, activeLecture, completeLecture]);

  const handleNextLecture = useCallback(() => {
    if (!course || !activeLecture || !activeSection) return;
    const sections = course.sections.filter((s) => s.isPublished);
    const sectionIdx = sections.findIndex((s) => s.id === activeSection.id);
    const lectures = sections[sectionIdx]?.lectures.filter((l) => l.isPublished) ?? [];
    const lectureIdx = lectures.findIndex((l) => l.id === activeLecture.id);

    // Try next lecture in same section
    if (lectureIdx < lectures.length - 1) {
      handleSelectLecture(sections[sectionIdx], lectures[lectureIdx + 1]);
      return;
    }
    // Try first lecture of next section
    if (sectionIdx < sections.length - 1) {
      const nextSection = sections[sectionIdx + 1];
      const nextLecture = nextSection.lectures.filter((l) => l.isPublished)[0];
      if (nextLecture) {
        handleSelectLecture(nextSection, nextLecture);
      }
    }
  }, [course, activeLecture, activeSection, handleSelectLecture]);

  if (courseLoading) {
    return (
      <div className="flex h-[80vh] items-center justify-center">
        <div className="h-10 w-10 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
      </div>
    );
  }

  if (!course) {
    return (
      <div className="flex h-[80vh] flex-col items-center justify-center gap-4">
        <h2 className="text-xl font-semibold text-gray-900">Course not found</h2>
        <button
          type="button"
          onClick={() => router.push("/dashboard/my-courses")}
          className="text-teal-700 hover:underline"
        >
          Back to My Courses
        </button>
      </div>
    );
  }

  const sections = course.sections.filter((s) => s.isPublished);
  const totalLectures = sections.reduce(
    (sum, s) => sum + s.lectures.filter((l) => l.isPublished).length,
    0
  );
  const progressPercent = progress?.percentComplete ?? 0;

  return (
    <div className="flex h-[calc(100vh-4rem)] overflow-hidden">
      {/* Main content area */}
      <div className="flex flex-1 flex-col overflow-hidden">
        {/* Video / content area */}
        <div className="relative bg-black">
          {activeLecture?.type === "Video" && activeLecture.videoUrl ? (
            <div className="relative aspect-video w-full">
              <video
                key={activeLecture.id}
                src={activeLecture.videoUrl}
                controls
                autoPlay
                className="h-full w-full"
              >
                <track kind="captions" />
              </video>
            </div>
          ) : activeLecture?.type === "Text" ? (
            <div className="aspect-video overflow-y-auto bg-white p-8">
              <div className="prose mx-auto max-w-3xl">
                <h1>{activeLecture.title}</h1>
                {activeLecture.description && <p>{activeLecture.description}</p>}
              </div>
            </div>
          ) : (
            <div className="flex aspect-video items-center justify-center bg-gray-900 text-gray-400">
              <div className="text-center">
                <PlayIcon className="mx-auto mb-2 h-12 w-12 opacity-50" />
                <p>Select a lecture to begin</p>
              </div>
            </div>
          )}
        </div>

        {/* Lecture info bar */}
        <div className="flex items-center justify-between border-b border-gray-200 bg-white px-4 py-3">
          <div className="min-w-0 flex-1">
            <h2 className="truncate text-lg font-semibold text-gray-900">
              {activeLecture?.title ?? "No lecture selected"}
            </h2>
            {activeSection && (
              <p className="text-sm text-gray-500">{activeSection.title}</p>
            )}
          </div>
          <div className="flex items-center gap-3">
            <button
              type="button"
              onClick={handleMarkComplete}
              disabled={completeLecture.isPending || completedLectures.has(activeLecture?.id ?? "")}
              className="rounded-lg bg-teal-700 px-4 py-1.5 text-sm font-medium text-white hover:bg-teal-800 disabled:cursor-not-allowed disabled:opacity-50"
            >
              {completedLectures.has(activeLecture?.id ?? "")
                ? "✓ Completed"
                : completeLecture.isPending
                  ? "Marking..."
                  : "Mark Complete"}
            </button>
            <button
              type="button"
              onClick={handleNextLecture}
              className="rounded-lg border border-gray-200 px-4 py-1.5 text-sm font-medium text-gray-700 hover:bg-gray-50"
            >
              Next →
            </button>
            <button
              type="button"
              onClick={() => setSidebarOpen(!sidebarOpen)}
              className="rounded-lg border border-gray-200 p-1.5 text-gray-500 hover:bg-gray-50 lg:hidden"
            >
              <MenuIcon className="h-5 w-5" />
            </button>
          </div>
        </div>

        {/* Resources */}
        {activeLecture && activeLecture.resources.length > 0 && (
          <div className="border-b border-gray-200 bg-gray-50 px-4 py-2">
            <div className="flex flex-wrap items-center gap-2">
              <span className="text-xs font-medium text-gray-500">Resources:</span>
              {activeLecture.resources.map((r) => (
                <a
                  key={r.id}
                  href={r.url}
                  target="_blank"
                  rel="noopener noreferrer"
                  className="inline-flex items-center gap-1 rounded-md bg-white px-2 py-1 text-xs text-teal-700 shadow-sm hover:bg-teal-50"
                >
                  📎 {r.originalFileName}
                </a>
              ))}
            </div>
          </div>
        )}

        {/* Description / notes area */}
        {activeLecture?.description && (
          <div className="flex-1 overflow-y-auto bg-white p-6">
            <div className="mx-auto max-w-3xl">
              <h3 className="mb-2 text-sm font-semibold text-gray-700">About this lecture</h3>
              <p className="text-sm text-gray-600 whitespace-pre-wrap">{activeLecture.description}</p>
            </div>
          </div>
        )}
      </div>

      {/* Sidebar — course outline */}
      <div
        className={`${
          sidebarOpen ? "w-80" : "w-0"
        } flex flex-col overflow-hidden border-l border-gray-200 bg-white transition-all duration-200`}
      >
        {/* Progress header */}
        <div className="border-b border-gray-200 px-4 py-3">
          <div className="flex items-center justify-between text-sm">
            <span className="font-medium text-gray-900">{course.title}</span>
            <span className="text-gray-500">{Math.round(progressPercent)}%</span>
          </div>
          <div className="mt-2 h-1.5 w-full overflow-hidden rounded-full bg-gray-200">
            <div
              className="h-full rounded-full bg-teal-600 transition-all"
              style={{ width: `${progressPercent}%` }}
            />
          </div>
          <p className="mt-1 text-xs text-gray-400">
            {progress?.completedLectures ?? 0} of {totalLectures} lectures complete
          </p>
        </div>

        {/* Sections */}
        <div className="flex-1 overflow-y-auto">
          {sections.map((section) => (
            <SectionAccordion
              key={section.id}
              section={section}
              activeLectureId={activeLecture?.id}
              completedLectures={completedLectures}
              onSelect={(lecture) => handleSelectLecture(section, lecture)}
            />
          ))}
        </div>
      </div>
    </div>
  );
}

// ——— Section Accordion ————————————————————————————————

function SectionAccordion({
  section,
  activeLectureId,
  completedLectures,
  onSelect,
}: {
  section: SectionDto;
  activeLectureId: string | undefined;
  completedLectures: Set<string>;
  onSelect: (lecture: LectureDto) => void;
}) {
  const [expanded, setExpanded] = useState(true);
  const publishedLectures = section.lectures.filter((l) => l.isPublished);

  return (
    <div className="border-b border-gray-100">
      <button
        type="button"
        onClick={() => setExpanded(!expanded)}
        className="flex w-full items-center justify-between px-4 py-3 text-left hover:bg-gray-50"
      >
        <div className="min-w-0 flex-1">
          <div className="text-sm font-medium text-gray-900">{section.title}</div>
          <div className="text-xs text-gray-400">
            {publishedLectures.length} lecture{publishedLectures.length !== 1 ? "s" : ""}
            {section.description && ` · ${section.description}`}
          </div>
        </div>
        <ChevronIcon className={`h-4 w-4 text-gray-400 transition-transform ${expanded ? "rotate-180" : ""}`} />
      </button>

      {expanded && (
        <div className="pb-1">
          {publishedLectures.map((lecture, idx) => {
            const isActive = lecture.id === activeLectureId;
            const isCompleted = completedLectures.has(lecture.id);

            return (
              <button
                key={lecture.id}
                type="button"
                onClick={() => onSelect(lecture)}
                className={`flex w-full items-center gap-3 px-4 py-2 text-left text-sm transition ${
                  isActive
                    ? "bg-teal-50 text-teal-700 font-medium"
                    : "text-gray-600 hover:bg-gray-50"
                }`}
              >
                <span className="flex h-5 w-5 flex-shrink-0 items-center justify-center">
                  {isCompleted ? (
                    <CheckCircleIcon className="h-4 w-4 text-teal-600" />
                  ) : isActive ? (
                    <PlayCircleIcon className="h-4 w-4 text-teal-600" />
                  ) : (
                    <span className="text-xs text-gray-400">{idx + 1}</span>
                  )}
                </span>
                <div className="min-w-0 flex-1">
                  <div className="truncate">{lecture.title}</div>
                  <div className="flex items-center gap-2 text-xs text-gray-400">
                    <LectureTypeIcon type={lecture.type} />
                    {lecture.durationMinutes > 0 && <span>{lecture.durationMinutes}m</span>}
                    {lecture.isFreePreview && (
                      <span className="rounded bg-green-100 px-1 text-green-700">Free</span>
                    )}
                  </div>
                </div>
              </button>
            );
          })}
        </div>
      )}
    </div>
  );
}

// ——— Small icon components ————————————————————————————

function LectureTypeIcon({ type }: { type: string }) {
  switch (type) {
    case "Video":
      return <span>🎬</span>;
    case "Text":
      return <span>📄</span>;
    case "Quiz":
      return <span>❓</span>;
    case "Pdf":
      return <span>📑</span>;
    default:
      return null;
  }
}

function PlayIcon({ className }: { className?: string }) {
  return (
    <svg className={className} fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor">
      <path strokeLinecap="round" strokeLinejoin="round" d="M5.25 5.653c0-.856.917-1.398 1.667-.986l11.54 6.347a1.125 1.125 0 0 1 0 1.972l-11.54 6.347a1.125 1.125 0 0 1-1.667-.986V5.653Z" />
    </svg>
  );
}

function MenuIcon({ className }: { className?: string }) {
  return (
    <svg className={className} fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor">
      <path strokeLinecap="round" strokeLinejoin="round" d="M3.75 6.75h16.5M3.75 12h16.5m-16.5 5.25h16.5" />
    </svg>
  );
}

function ChevronIcon({ className }: { className?: string }) {
  return (
    <svg className={className} fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor">
      <path strokeLinecap="round" strokeLinejoin="round" d="m19.5 8.25-7.5 7.5-7.5-7.5" />
    </svg>
  );
}

function CheckCircleIcon({ className }: { className?: string }) {
  return (
    <svg className={className} fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor">
      <path strokeLinecap="round" strokeLinejoin="round" d="M9 12.75 11.25 15 15 9.75M21 12a9 9 0 1 1-18 0 9 9 0 0 1 18 0Z" />
    </svg>
  );
}

function PlayCircleIcon({ className }: { className?: string }) {
  return (
    <svg className={className} fill="currentColor" viewBox="0 0 24 24">
      <path fillRule="evenodd" d="M2.25 12c0-5.385 4.365-9.75 9.75-9.75s9.75 4.365 9.75 9.75-4.365 9.75-9.75 9.75S2.25 17.385 2.25 12Zm14.024-.983a1.125 1.125 0 0 1 0 1.966l-5.603 3.113A1.125 1.125 0 0 1 9 15.113V8.887c0-.857.921-1.4 1.671-.983l5.603 3.113Z" clipRule="evenodd" />
    </svg>
  );
}
