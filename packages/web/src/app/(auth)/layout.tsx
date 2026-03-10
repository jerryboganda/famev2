export default function AuthLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <div className="flex min-h-screen">
      {/* Left: Auth form */}
      <div className="flex flex-1 flex-col items-center justify-center px-4 sm:px-6 lg:px-8">
        <div className="w-full max-w-md">
          <div className="mb-8 flex items-center justify-center gap-2">
            <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-teal-700 text-lg font-bold text-white">
              F
            </div>
            <span className="text-2xl font-bold text-gray-900">FAME</span>
          </div>
          {children}
        </div>
      </div>

      {/* Right: Brand panel (hidden on mobile) */}
      <div className="hidden bg-teal-700 lg:flex lg:w-1/2 lg:flex-col lg:items-center lg:justify-center lg:px-12">
        <div className="max-w-lg text-center text-white">
          <h2 className="text-3xl font-bold">
            Pakistan&apos;s #1 Medical Exam Prep Platform
          </h2>
          <p className="mt-4 text-lg text-teal-100">
            77,000+ MCQs &middot; 13+ Exam Tracks &middot; Expert Video
            Lectures &middot; Join 20,000+ medical professionals
          </p>
          <div className="mt-8 grid grid-cols-3 gap-4 text-center">
            <div>
              <div className="text-3xl font-bold">77K+</div>
              <div className="text-sm text-teal-200">MCQs</div>
            </div>
            <div>
              <div className="text-3xl font-bold">13+</div>
              <div className="text-sm text-teal-200">Exam Tracks</div>
            </div>
            <div>
              <div className="text-3xl font-bold">20K+</div>
              <div className="text-sm text-teal-200">Students</div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
