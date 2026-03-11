"use client";

import { useState } from "react";
import {
  useAdminEnrollments,
  useCancelEnrollment,
} from "@/hooks/use-admin-plans";

const statusColors: Record<string, string> = {
  Active: "bg-green-50 text-green-700",
  Expired: "bg-gray-100 text-gray-500",
  Cancelled: "bg-red-50 text-red-600",
  Suspended: "bg-amber-50 text-amber-700",
};

export default function AdminEnrollmentsPage() {
  const { data: enrollments, isLoading } = useAdminEnrollments();
  const cancelMut = useCancelEnrollment();

  const [statusFilter, setStatusFilter] = useState<string>("all");
  const [search, setSearch] = useState("");

  const filtered = enrollments?.filter((e) => {
    if (statusFilter !== "all" && e.status !== statusFilter) return false;
    if (search) {
      const q = search.toLowerCase();
      return (
        e.planName.toLowerCase().includes(q) ||
        e.studentId.toLowerCase().includes(q)
      );
    }
    return true;
  });

  return (
    <div>
      <div className="mb-6">
        <h1 className="text-2xl font-bold text-gray-900">Enrollments</h1>
        <p className="mt-1 text-sm text-gray-500">
          View and manage student enrollments.
        </p>
      </div>

      {/* Filters */}
      <div className="mb-4 flex flex-col gap-3 sm:flex-row sm:items-center">
        <input
          type="text"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          placeholder="Search by student or plan..."
          className="rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500 sm:w-64"
        />
        <div className="flex gap-1 rounded-lg bg-gray-100 p-1 w-fit">
          {["all", "Active", "Expired", "Cancelled", "Suspended"].map((s) => (
            <button
              key={s}
              onClick={() => setStatusFilter(s)}
              className={`rounded-md px-3 py-1.5 text-xs font-medium transition-colors ${
                statusFilter === s
                  ? "bg-white text-gray-900 shadow-sm"
                  : "text-gray-500 hover:text-gray-700"
              }`}
            >
              {s === "all" ? "All" : s}
            </button>
          ))}
        </div>
      </div>

      {isLoading ? (
        <div className="animate-pulse space-y-3">
          {Array.from({ length: 5 }).map((_, i) => (
            <div key={i} className="h-14 rounded bg-gray-100" />
          ))}
        </div>
      ) : !filtered || filtered.length === 0 ? (
        <div className="rounded-lg border border-gray-200 bg-white py-12 text-center">
          <p className="text-sm text-gray-500">No enrollments found.</p>
        </div>
      ) : (
        <div className="overflow-x-auto rounded-lg border border-gray-200 bg-white">
          <table className="min-w-full divide-y divide-gray-200 text-sm">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-4 py-3 text-left font-medium text-gray-500">
                  Student
                </th>
                <th className="px-4 py-3 text-left font-medium text-gray-500">
                  Plan
                </th>
                <th className="px-4 py-3 text-left font-medium text-gray-500">
                  Status
                </th>
                <th className="px-4 py-3 text-left font-medium text-gray-500">
                  Amount
                </th>
                <th className="px-4 py-3 text-left font-medium text-gray-500">
                  Start
                </th>
                <th className="px-4 py-3 text-left font-medium text-gray-500">
                  Expires
                </th>
                <th className="px-4 py-3 text-right font-medium text-gray-500">
                  Actions
                </th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {filtered.map((enrollment) => (
                <tr key={enrollment.id} className="hover:bg-gray-50">
                  <td className="px-4 py-3">
                    <p className="font-medium text-gray-900 font-mono text-xs">
                      {enrollment.studentId}
                    </p>
                  </td>
                  <td className="px-4 py-3 text-gray-700">
                    {enrollment.planName}
                  </td>
                  <td className="px-4 py-3">
                    <span
                      className={`inline-flex rounded-full px-2 py-0.5 text-xs font-medium ${
                        statusColors[enrollment.status] ??
                        "bg-gray-100 text-gray-500"
                      }`}
                    >
                      {enrollment.status}
                    </span>
                    {enrollment.isActiveNow && (
                      <span className="ml-1 inline-flex h-2 w-2 rounded-full bg-green-500" />
                    )}
                  </td>
                  <td className="px-4 py-3 font-mono text-gray-700">
                    {enrollment.amountPaid.toLocaleString()}{" "}
                    <span className="text-xs text-gray-400">
                      {enrollment.currency}
                    </span>
                  </td>
                  <td className="px-4 py-3 text-gray-600">
                    {new Date(enrollment.startDate).toLocaleDateString()}
                  </td>
                  <td className="px-4 py-3 text-gray-600">
                    {enrollment.expiresAt
                      ? new Date(enrollment.expiresAt).toLocaleDateString()
                      : "—"}
                  </td>
                  <td className="px-4 py-3 text-right">
                    {enrollment.status === "Active" && (
                      <button
                        onClick={() => {
                          if (confirm("Cancel this enrollment?"))
                            cancelMut.mutate({ id: enrollment.id });
                        }}
                        className="text-xs font-medium text-red-600 hover:text-red-800"
                      >
                        Cancel
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {filtered && (
        <p className="mt-3 text-xs text-gray-400">
          Showing {filtered.length} enrollment{filtered.length !== 1 && "s"}
        </p>
      )}
    </div>
  );
}
