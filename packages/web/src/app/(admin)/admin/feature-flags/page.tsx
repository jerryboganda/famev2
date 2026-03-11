"use client";

import { useState } from "react";
import {
  useFeatureFlags,
  useCreateFeatureFlag,
  useEnableFeatureFlag,
  useDisableFeatureFlag,
  useDeleteFeatureFlag,
} from "@/hooks/use-admin-analytics";
import type { CreateFeatureFlagRequest } from "@/lib/analytics-api";

export default function AdminFeatureFlagsPage() {
  const { data: flags, isLoading } = useFeatureFlags();
  const createMut = useCreateFeatureFlag();
  const enableMut = useEnableFeatureFlag();
  const disableMut = useDisableFeatureFlag();
  const deleteMut = useDeleteFeatureFlag();

  const [showForm, setShowForm] = useState(false);

  return (
    <div>
      <div className="mb-6 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Feature Flags</h1>
          <p className="mt-1 text-sm text-gray-500">
            Toggle system features on or off.
          </p>
        </div>
        <button
          onClick={() => setShowForm(true)}
          className="rounded-lg bg-teal-700 px-4 py-2.5 text-sm font-medium text-white hover:bg-teal-800 transition-colors"
        >
          + New Flag
        </button>
      </div>

      {isLoading ? (
        <div className="animate-pulse space-y-3">
          {Array.from({ length: 4 }).map((_, i) => (
            <div key={i} className="h-14 rounded bg-gray-100" />
          ))}
        </div>
      ) : !flags || flags.length === 0 ? (
        <div className="rounded-lg border border-gray-200 bg-white py-12 text-center">
          <p className="text-sm text-gray-500">No feature flags configured.</p>
        </div>
      ) : (
        <div className="space-y-3">
          {flags.map((flag) => (
            <div
              key={flag.id}
              className="flex items-center justify-between rounded-lg border border-gray-200 bg-white px-5 py-4"
            >
              <div className="flex-1">
                <div className="flex items-center gap-3">
                  <span className="text-sm font-mono font-semibold text-gray-900">
                    {flag.key}
                  </span>
                  <span
                    className={`inline-flex rounded-full px-2 py-0.5 text-xs font-medium ${
                      flag.isEnabled
                        ? "bg-green-50 text-green-700"
                        : "bg-gray-100 text-gray-500"
                    }`}
                  >
                    {flag.isEnabled ? "Enabled" : "Disabled"}
                  </span>
                </div>
                {flag.description && (
                  <p className="mt-1 text-sm text-gray-500">
                    {flag.description}
                  </p>
                )}
                <p className="mt-1 text-xs text-gray-400">
                  Created {new Date(flag.createdAt).toLocaleDateString()}
                  {flag.modifiedAt &&
                    ` · Modified ${new Date(flag.modifiedAt).toLocaleDateString()}`}
                </p>
              </div>
              <div className="flex items-center gap-2">
                {flag.isEnabled ? (
                  <button
                    onClick={() => disableMut.mutate(flag.id)}
                    className="rounded-lg border border-gray-300 px-3 py-1.5 text-xs font-medium text-gray-600 hover:bg-gray-50 transition-colors"
                  >
                    Disable
                  </button>
                ) : (
                  <button
                    onClick={() => enableMut.mutate(flag.id)}
                    className="rounded-lg bg-green-600 px-3 py-1.5 text-xs font-medium text-white hover:bg-green-700 transition-colors"
                  >
                    Enable
                  </button>
                )}
                <button
                  onClick={() => {
                    if (confirm(`Delete flag "${flag.key}"?`))
                      deleteMut.mutate(flag.id);
                  }}
                  className="rounded-lg border border-red-200 px-3 py-1.5 text-xs font-medium text-red-600 hover:bg-red-50 transition-colors"
                >
                  Delete
                </button>
              </div>
            </div>
          ))}
        </div>
      )}

      {showForm && (
        <CreateFlagModal
          onClose={() => setShowForm(false)}
          onSubmit={(data) => {
            createMut.mutate(data, {
              onSuccess: () => setShowForm(false),
            });
          }}
          isSubmitting={createMut.isPending}
        />
      )}
    </div>
  );
}

/* ─── Create Flag Modal ───────────────────────────────── */

function CreateFlagModal({
  onClose,
  onSubmit,
  isSubmitting,
}: {
  onClose: () => void;
  onSubmit: (data: CreateFeatureFlagRequest) => void;
  isSubmitting: boolean;
}) {
  const [key, setKey] = useState("");
  const [description, setDescription] = useState("");
  const [isEnabled, setIsEnabled] = useState(false);

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4">
      <div className="w-full max-w-md rounded-xl bg-white shadow-xl">
        <div className="flex items-center justify-between border-b border-gray-200 px-6 py-4">
          <h2 className="text-lg font-semibold text-gray-900">
            New Feature Flag
          </h2>
          <button
            onClick={onClose}
            className="text-gray-400 hover:text-gray-600"
          >
            ✕
          </button>
        </div>
        <div className="space-y-4 px-6 py-5">
          <div>
            <label className="mb-1 block text-sm font-medium text-gray-700">
              Key
            </label>
            <input
              value={key}
              onChange={(e) =>
                setKey(
                  e.target.value
                    .toLowerCase()
                    .replace(/[^a-z0-9_-]/g, "_")
                )
              }
              placeholder="e.g. enable_new_dashboard"
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm font-mono focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
            />
          </div>
          <div>
            <label className="mb-1 block text-sm font-medium text-gray-700">
              Description
            </label>
            <input
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
            />
          </div>
          <label className="flex items-center gap-2">
            <input
              type="checkbox"
              checked={isEnabled}
              onChange={(e) => setIsEnabled(e.target.checked)}
              className="rounded border-gray-300 text-teal-600 focus:ring-teal-500"
            />
            <span className="text-sm text-gray-700">
              Enable immediately
            </span>
          </label>
        </div>
        <div className="flex justify-end gap-3 border-t border-gray-200 px-6 py-4">
          <button
            onClick={onClose}
            className="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50"
          >
            Cancel
          </button>
          <button
            disabled={isSubmitting || !key}
            onClick={() =>
              onSubmit({
                key,
                description: description || undefined,
                isEnabled,
              })
            }
            className="rounded-lg bg-teal-700 px-4 py-2 text-sm font-medium text-white hover:bg-teal-800 disabled:opacity-50"
          >
            {isSubmitting ? "Creating..." : "Create"}
          </button>
        </div>
      </div>
    </div>
  );
}
