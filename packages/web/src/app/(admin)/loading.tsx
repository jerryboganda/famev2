export default function AdminLoading() {
  return (
    <div className="space-y-6 p-4 lg:p-6">
      {/* Page title */}
      <div>
        <div className="h-7 w-52 animate-pulse rounded bg-gray-200" />
        <div className="mt-2 h-4 w-80 animate-pulse rounded bg-gray-100" />
      </div>
      {/* Filter bar */}
      <div className="flex gap-3">
        <div className="h-10 w-64 animate-pulse rounded-lg bg-gray-100" />
        <div className="h-10 w-36 animate-pulse rounded-lg bg-gray-100" />
      </div>
      {/* Table skeleton */}
      <div className="rounded-lg border border-gray-200 bg-white overflow-hidden">
        <div className="h-12 bg-gray-50 border-b border-gray-200" />
        {Array.from({ length: 8 }).map((_, i) => (
          <div
            key={i}
            className="flex items-center gap-4 border-b border-gray-100 px-4 py-3"
          >
            <div className="h-4 w-1/4 animate-pulse rounded bg-gray-100" />
            <div className="h-4 w-1/6 animate-pulse rounded bg-gray-100" />
            <div className="h-4 w-1/5 animate-pulse rounded bg-gray-100" />
            <div className="h-4 w-1/6 animate-pulse rounded bg-gray-100" />
            <div className="ml-auto h-4 w-16 animate-pulse rounded bg-gray-100" />
          </div>
        ))}
      </div>
    </div>
  );
}
