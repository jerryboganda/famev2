import Link from "next/link";

const examTracks = [
  "FCPS Part 1", "USMLE Step 1", "AMC MCQ", "PLAB Part 1",
  "MRCP Part 1", "MRCS Part A", "NEET PG", "PMDC NLE",
  "MDCAT", "NUMS", "AKU Entry", "SZABMU", "MCAT",
];

const features = [
  {
    title: "77,000+ Practice MCQs",
    desc: "Comprehensive question bank with detailed explanations, references, and difficulty ratings for every question.",
    icon: "📝",
  },
  {
    title: "Expert Video Lectures",
    desc: "Learn from Pakistan's top medical educators with structured courses covering high-yield topics.",
    icon: "🎥",
  },
  {
    title: "Smart Revision System",
    desc: "AI-powered spaced repetition tracks your weak areas and builds personalized revision plans.",
    icon: "🧠",
  },
  {
    title: "Mock Exams & Analytics",
    desc: "Timed mock tests simulate real exam conditions with detailed performance analytics.",
    icon: "📊",
  },
  {
    title: "Real-Time Leaderboard",
    desc: "Compete with peers, track your ranking, and stay motivated throughout your preparation.",
    icon: "🏆",
  },
  {
    title: "Mobile Friendly",
    desc: "Study anywhere — optimized for phones, tablets, and desktops with offline support.",
    icon: "📱",
  },
];

const testimonials = [
  {
    name: "Dr. Ayesha Khan",
    role: "FCPS Part 1 — Passed",
    quote: "FAME's MCQ bank was the single best resource for my FCPS prep. The explanations are phenomenal.",
  },
  {
    name: "Dr. Ahmed Raza",
    role: "USMLE Step 1 — Score 250+",
    quote: "The mock exams and analytics helped me identify my weak areas early. Highly recommended!",
  },
  {
    name: "Dr. Fatima Malik",
    role: "AMC MCQ — First Attempt",
    quote: "I passed on my first attempt thanks to FAME. The question quality is unmatched in Pakistan.",
  },
];

export default function HomePage() {
  return (
    <div className="flex min-h-screen flex-col">
      {/* Header */}
      <header className="sticky top-0 z-40 border-b border-gray-200 bg-white/95 backdrop-blur supports-[backdrop-filter]:bg-white/80">
        <div className="mx-auto flex h-16 max-w-7xl items-center justify-between px-4 sm:px-6 lg:px-8">
          <div className="flex items-center gap-2">
            <div className="flex h-8 w-8 items-center justify-center rounded-lg bg-teal-700 text-sm font-bold text-white">
              F
            </div>
            <span className="text-lg font-semibold text-gray-900">FAME</span>
          </div>
          <nav className="hidden sm:flex items-center gap-6">
            <Link href="/courses" className="text-sm font-medium text-gray-600 hover:text-gray-900 transition-colors">Courses</Link>
            <Link href="/exams" className="text-sm font-medium text-gray-600 hover:text-gray-900 transition-colors">Exams</Link>
            <Link href="/pricing" className="text-sm font-medium text-gray-600 hover:text-gray-900 transition-colors">Pricing</Link>
            <Link href="/blog" className="text-sm font-medium text-gray-600 hover:text-gray-900 transition-colors">Blog</Link>
          </nav>
          <div className="flex items-center gap-3">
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
          </div>
        </div>
      </header>

      <main className="flex-1">
        {/* Hero */}
        <section className="relative overflow-hidden bg-gradient-to-b from-teal-50/50 to-white py-20 sm:py-28 lg:py-36">
          <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 text-center">
            <span className="inline-flex items-center rounded-full bg-teal-100 px-4 py-1.5 text-sm font-medium text-teal-800 mb-8">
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
            <div className="mt-10 flex flex-col sm:flex-row items-center justify-center gap-4">
              <Link
                href="/register"
                className="w-full sm:w-auto rounded-lg bg-teal-700 px-8 py-3.5 text-base font-semibold text-white shadow-md hover:bg-teal-800 hover:shadow-lg transition-all"
              >
                Start Learning Free
              </Link>
              <Link
                href="/courses"
                className="w-full sm:w-auto rounded-lg border border-gray-300 px-8 py-3.5 text-base font-semibold text-gray-700 hover:bg-gray-50 transition-colors"
              >
                Browse Courses
              </Link>
            </div>
            {/* Stats */}
            <div className="mt-16 grid grid-cols-3 gap-6 max-w-lg mx-auto">
              <div>
                <div className="text-3xl font-bold text-gray-900">77K+</div>
                <div className="mt-1 text-sm text-gray-500">Practice MCQs</div>
              </div>
              <div>
                <div className="text-3xl font-bold text-gray-900">13+</div>
                <div className="mt-1 text-sm text-gray-500">Exam Tracks</div>
              </div>
              <div>
                <div className="text-3xl font-bold text-gray-900">20K+</div>
                <div className="mt-1 text-sm text-gray-500">Students</div>
              </div>
            </div>
          </div>
        </section>

        {/* Exam Tracks Marquee */}
        <section className="border-y border-gray-200 bg-gray-50 py-6 overflow-hidden">
          <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
            <p className="text-center text-xs font-medium uppercase tracking-wider text-gray-400 mb-4">
              Covering all major medical exams
            </p>
            <div className="flex flex-wrap items-center justify-center gap-3">
              {examTracks.map((track) => (
                <span
                  key={track}
                  className="rounded-full bg-white border border-gray-200 px-4 py-1.5 text-sm font-medium text-gray-700"
                >
                  {track}
                </span>
              ))}
            </div>
          </div>
        </section>

        {/* Features */}
        <section className="py-20 sm:py-28">
          <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
            <div className="text-center mb-16">
              <h2 className="text-3xl font-bold text-gray-900 sm:text-4xl">
                Everything You Need to Pass
              </h2>
              <p className="mt-4 text-lg text-gray-600 max-w-2xl mx-auto">
                A complete ecosystem designed by doctors, for doctors. Study smarter, not harder.
              </p>
            </div>
            <div className="grid grid-cols-1 gap-8 md:grid-cols-2 lg:grid-cols-3">
              {features.map((feature) => (
                <div
                  key={feature.title}
                  className="rounded-2xl border border-gray-200 bg-white p-8 hover:shadow-lg hover:border-teal-200 transition-all duration-300"
                >
                  <div className="text-3xl mb-4">{feature.icon}</div>
                  <h3 className="text-lg font-semibold text-gray-900">
                    {feature.title}
                  </h3>
                  <p className="mt-2 text-sm text-gray-600 leading-relaxed">
                    {feature.desc}
                  </p>
                </div>
              ))}
            </div>
          </div>
        </section>

        {/* Testimonials */}
        <section className="bg-gray-50 py-20 sm:py-28">
          <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
            <div className="text-center mb-16">
              <h2 className="text-3xl font-bold text-gray-900 sm:text-4xl">
                Trusted by Doctors Across Pakistan
              </h2>
              <p className="mt-4 text-lg text-gray-600">
                Hear from students who passed their exams with FAME.
              </p>
            </div>
            <div className="grid grid-cols-1 gap-8 md:grid-cols-3">
              {testimonials.map((t) => (
                <div
                  key={t.name}
                  className="rounded-2xl bg-white border border-gray-200 p-8"
                >
                  <div className="flex items-center gap-1 text-amber-400 mb-4">
                    {Array.from({ length: 5 }).map((_, i) => (
                      <svg key={i} className="h-5 w-5 fill-current" viewBox="0 0 20 20">
                        <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z" />
                      </svg>
                    ))}
                  </div>
                  <p className="text-gray-700 text-sm leading-relaxed">
                    &ldquo;{t.quote}&rdquo;
                  </p>
                  <div className="mt-6 border-t border-gray-100 pt-4">
                    <p className="font-semibold text-gray-900 text-sm">{t.name}</p>
                    <p className="text-xs text-gray-500">{t.role}</p>
                  </div>
                </div>
              ))}
            </div>
          </div>
        </section>

        {/* CTA */}
        <section className="py-20 sm:py-28">
          <div className="mx-auto max-w-4xl px-4 text-center">
            <h2 className="text-3xl font-bold text-gray-900 sm:text-4xl">
              Ready to Start Your Journey?
            </h2>
            <p className="mt-4 text-lg text-gray-600">
              Join 20,000+ medical professionals. Create your free account today.
            </p>
            <div className="mt-10 flex flex-col sm:flex-row items-center justify-center gap-4">
              <Link
                href="/register"
                className="w-full sm:w-auto rounded-lg bg-teal-700 px-8 py-3.5 text-base font-semibold text-white shadow-md hover:bg-teal-800 hover:shadow-lg transition-all"
              >
                Create Free Account
              </Link>
              <Link
                href="/pricing"
                className="w-full sm:w-auto rounded-lg border border-gray-300 px-8 py-3.5 text-base font-semibold text-gray-700 hover:bg-gray-50 transition-colors"
              >
                View Pricing
              </Link>
            </div>
          </div>
        </section>
      </main>

      {/* Footer */}
      <footer className="border-t border-gray-200 bg-gray-900 text-gray-400">
        <div className="mx-auto max-w-7xl px-4 py-12 sm:px-6 lg:px-8">
          <div className="grid grid-cols-2 gap-8 md:grid-cols-4">
            <div className="col-span-2 md:col-span-1">
              <div className="flex items-center gap-2 mb-4">
                <div className="flex h-8 w-8 items-center justify-center rounded-lg bg-teal-600 text-sm font-bold text-white">
                  F
                </div>
                <span className="text-lg font-semibold text-white">FAME</span>
              </div>
              <p className="text-sm leading-relaxed">
                Pakistan&apos;s leading medical exam preparation platform. Study smarter, pass faster.
              </p>
            </div>
            <div>
              <h4 className="font-semibold text-white text-sm mb-3">Platform</h4>
              <ul className="space-y-2 text-sm">
                <li><Link href="/courses" className="hover:text-white transition-colors">Courses</Link></li>
                <li><Link href="/exams" className="hover:text-white transition-colors">Exam Tracks</Link></li>
                <li><Link href="/pricing" className="hover:text-white transition-colors">Pricing</Link></li>
                <li><Link href="/blog" className="hover:text-white transition-colors">Blog</Link></li>
              </ul>
            </div>
            <div>
              <h4 className="font-semibold text-white text-sm mb-3">Support</h4>
              <ul className="space-y-2 text-sm">
                <li><Link href="/faq" className="hover:text-white transition-colors">FAQ</Link></li>
                <li><Link href="/login" className="hover:text-white transition-colors">Help Center</Link></li>
                <li><a href="mailto:support@firstaidmadeeasy.com.pk" className="hover:text-white transition-colors">Email Support</a></li>
              </ul>
            </div>
            <div>
              <h4 className="font-semibold text-white text-sm mb-3">Legal</h4>
              <ul className="space-y-2 text-sm">
                <li><Link href="/faq" className="hover:text-white transition-colors">Terms of Service</Link></li>
                <li><Link href="/faq" className="hover:text-white transition-colors">Privacy Policy</Link></li>
                <li><Link href="/faq" className="hover:text-white transition-colors">Refund Policy</Link></li>
              </ul>
            </div>
          </div>
          <div className="mt-10 border-t border-gray-800 pt-8 text-center text-sm">
            © {new Date().getFullYear()} First Aid Made Easy. All rights reserved.
          </div>
        </div>
      </footer>
    </div>
  );
}
