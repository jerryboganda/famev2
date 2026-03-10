import Link from "next/link";

export default function NotFound() {
  return (
    <div className="flex min-h-[60vh] flex-col items-center justify-center gap-4 px-4">
      <div className="text-6xl font-bold text-gray-200">404</div>
      <h2 className="text-lg font-semibold text-gray-900">Page not found</h2>
      <p className="max-w-md text-center text-sm text-gray-500">
        The page you&apos;re looking for doesn&apos;t exist or has been moved.
      </p>
      <Link
        href="/"
        className="rounded-lg bg-teal-700 px-4 py-2 text-sm font-medium text-white hover:bg-teal-800 transition-colors"
      >
        Go home
      </Link>
    </div>
  );
}
