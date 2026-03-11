import Link from "next/link";

export default function PublicLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <div className="flex min-h-screen flex-col">
      {/* Navbar */}
      <header className="sticky top-0 z-40 border-b border-gray-200 bg-white/95 backdrop-blur">
        <div className="mx-auto flex h-16 max-w-7xl items-center justify-between px-4 sm:px-6 lg:px-8">
          <Link href="/" className="flex items-center gap-2">
            <div className="flex h-8 w-8 items-center justify-center rounded-lg bg-teal-700 text-sm font-bold text-white">
              F
            </div>
            <span className="text-lg font-semibold text-gray-900">FAME</span>
          </Link>

          <nav className="hidden items-center gap-6 md:flex">
            <Link
              href="/courses"
              className="text-sm font-medium text-gray-600 hover:text-gray-900 transition-colors"
            >
              Courses
            </Link>
            <Link
              href="/exams"
              className="text-sm font-medium text-gray-600 hover:text-gray-900 transition-colors"
            >
              Exams
            </Link>
            <Link
              href="/blog"
              className="text-sm font-medium text-gray-600 hover:text-gray-900 transition-colors"
            >
              Blog
            </Link>
            <Link
              href="/faq"
              className="text-sm font-medium text-gray-600 hover:text-gray-900 transition-colors"
            >
              FAQ
            </Link>
          </nav>

          <div className="flex items-center gap-3">
            <Link
              href="/login"
              className="text-sm font-medium text-gray-600 hover:text-gray-900 transition-colors"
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

      {/* Page content */}
      <main className="flex-1">{children}</main>

      {/* Footer */}
      <footer className="border-t border-gray-200 bg-gray-50">
        <div className="mx-auto max-w-7xl px-4 py-12 sm:px-6 lg:px-8">
          <div className="grid gap-8 sm:grid-cols-2 lg:grid-cols-4">
            <div>
              <div className="flex items-center gap-2">
                <div className="flex h-8 w-8 items-center justify-center rounded-lg bg-teal-700 text-sm font-bold text-white">
                  F
                </div>
                <span className="text-lg font-semibold text-gray-900">
                  FAME
                </span>
              </div>
              <p className="mt-3 text-sm text-gray-500">
                Pakistan&apos;s leading medical exam preparation platform.
              </p>
            </div>
            <div>
              <h4 className="text-sm font-semibold text-gray-900">Platform</h4>
              <ul className="mt-3 space-y-2 text-sm text-gray-500">
                <li>
                  <Link href="/courses" className="hover:text-gray-700">
                    Courses
                  </Link>
                </li>
                <li>
                  <Link href="/exams" className="hover:text-gray-700">
                    Exam Tracks
                  </Link>
                </li>
                <li>
                  <Link href="/blog" className="hover:text-gray-700">
                    Blog
                  </Link>
                </li>
                <li>
                  <Link href="/faq" className="hover:text-gray-700">
                    FAQ
                  </Link>
                </li>
              </ul>
            </div>
            <div>
              <h4 className="text-sm font-semibold text-gray-900">Company</h4>
              <ul className="mt-3 space-y-2 text-sm text-gray-500">
                <li>
                  <Link href="/about" className="hover:text-gray-700">
                    About Us
                  </Link>
                </li>
                <li>
                  <Link href="/contact" className="hover:text-gray-700">
                    Contact
                  </Link>
                </li>
                <li>
                  <Link href="/pricing" className="hover:text-gray-700">
                    Pricing
                  </Link>
                </li>
              </ul>
            </div>
            <div>
              <h4 className="text-sm font-semibold text-gray-900">Legal</h4>
              <ul className="mt-3 space-y-2 text-sm text-gray-500">
                <li>
                  <Link href="/privacy" className="hover:text-gray-700">
                    Privacy Policy
                  </Link>
                </li>
                <li>
                  <Link href="/terms" className="hover:text-gray-700">
                    Terms of Service
                  </Link>
                </li>
              </ul>
            </div>
          </div>
          <div className="mt-8 border-t border-gray-200 pt-8 text-center text-sm text-gray-500">
            © {new Date().getFullYear()} First Aid Made Easy. All rights
            reserved.
          </div>
        </div>
      </footer>
    </div>
  );
}
