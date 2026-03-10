import Link from "next/link";

export default function HomePage() {
  return (
    <div className="flex min-h-screen flex-col">
      {/* Header */}
      <header className="border-b border-gray-200 bg-white">
        <div className="mx-auto flex h-16 max-w-7xl items-center justify-between px-4 sm:px-6 lg:px-8">
          <div className="flex items-center gap-2">
            <div className="flex h-8 w-8 items-center justify-center rounded-lg bg-teal-700 text-sm font-bold text-white">
              F
            </div>
            <span className="text-lg font-semibold text-gray-900">
              FAME
            </span>
          </div>
          <nav className="flex items-center gap-4">
            <Link
              href="/login"
              className="text-sm font-medium text-gray-600 hover:text-gray-900"
            >
              Sign in
            </Link>
            <Link
              href="/register"
              className="rounded-lg bg-teal-700 px-4 py-2 text-sm font-medium text-white hover:bg-teal-800 transition-colors"
            >
              Get Started
            </Link>
          </nav>
        </div>
      </header>

      {/* Hero */}
      <main className="flex flex-1 flex-col items-center justify-center px-4 text-center">
        <div className="mx-auto max-w-3xl">
          <span className="inline-flex items-center rounded-full bg-teal-50 px-3 py-1 text-sm font-medium text-teal-700 mb-6">
            🎓 Pakistan&apos;s #1 Medical Exam Prep Platform
          </span>
          <h1 className="text-4xl font-bold tracking-tight text-gray-900 sm:text-5xl lg:text-6xl">
            Master Your Medical Exams with{" "}
            <span className="text-teal-700">Confidence</span>
          </h1>
          <p className="mt-6 text-lg text-gray-600 max-w-2xl mx-auto">
            77,000+ MCQs across 13+ exam tracks. Expert video lectures.
            Intelligent revision system. Join 20,000+ medical professionals
            who trust FAME for FCPS, USMLE, AMC, PLAB, and more.
          </p>
          <div className="mt-8 flex items-center justify-center gap-4">
            <Link
              href="/register"
              className="rounded-lg bg-teal-700 px-6 py-3 text-base font-semibold text-white shadow-sm hover:bg-teal-800 transition-colors"
            >
              Start Learning Free
            </Link>
            <Link
              href="/courses"
              className="rounded-lg border border-gray-300 px-6 py-3 text-base font-semibold text-gray-700 hover:bg-gray-50 transition-colors"
            >
              Browse Courses
            </Link>
          </div>
          <div className="mt-12 flex items-center justify-center gap-8 text-sm text-gray-500">
            <div className="flex items-center gap-2">
              <span className="font-semibold text-gray-900">77,000+</span> MCQs
            </div>
            <div className="flex items-center gap-2">
              <span className="font-semibold text-gray-900">13+</span> Exam Tracks
            </div>
            <div className="flex items-center gap-2">
              <span className="font-semibold text-gray-900">20,000+</span> Students
            </div>
          </div>
        </div>
      </main>

      {/* Footer */}
      <footer className="border-t border-gray-200 bg-gray-50 py-8">
        <div className="mx-auto max-w-7xl px-4 text-center text-sm text-gray-500">
          © {new Date().getFullYear()} First Aid Made Easy. All rights reserved.
        </div>
      </footer>
    </div>
  );
}
