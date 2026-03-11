export default function AmbassadorLoading() {
  return (
    <div className="space-y-6 p-4 lg:p-6">
      <div className="h-7 w-48 animate-pulse rounded bg-gray-200" />
      <div className="grid grid-cols-1 gap-4 sm:grid-cols-4">
        {Array.from({ length: 4 }).map((_, i) => (
          <div
            key={i}
            className="rounded-xl border border-gray-200 bg-white p-5"
          >
            <div className="h-4 w-20 animate-pulse rounded bg-gray-100" />
            <div className="mt-3 h-8 w-14 animate-pulse rounded bg-gray-200" />
          </div>
        ))}
      </div>
      <div className="h-64 animate-pulse rounded-xl border border-gray-200 bg-gray-50" />
    </div>
  );
}
