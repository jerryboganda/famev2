"use client";

import { useState } from "react";
import {
  useAdminAnnouncements,
  useCreateAnnouncement,
  useUpdateAnnouncement,
  usePublishAnnouncement,
  useUnpublishAnnouncement,
  useDeleteAnnouncement,
} from "@/hooks/use-admin-announcements";
import type {
  Announcement,
  CreateAnnouncementRequest,
} from "@/lib/announcement-api";

const AUDIENCES = ["All", "Students", "Teachers", "Ambassadors"];

export default function AdminAnnouncementsPage() {
  const { data: announcements, isLoading } = useAdminAnnouncements();
  const createMut = useCreateAnnouncement();
  const updateMut = useUpdateAnnouncement();
  const publishMut = usePublishAnnouncement();
  const unpublishMut = useUnpublishAnnouncement();
  const deleteMut = useDeleteAnnouncement();

  const [search, setSearch] = useState("");
  const [showForm, setShowForm] = useState(false);
  const [editItem, setEditItem] = useState<Announcement | null>(null);

  const filtered = (announcements ?? []).filter(
    (a) => !search || a.title.toLowerCase().includes(search.toLowerCase())
  );

  return (
    <div>
      <div className="mb-6 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Announcements</h1>
          <p className="mt-1 text-sm text-gray-500">
            Manage system-wide announcements.
          </p>
        </div>
        <button
          onClick={() => {
            setEditItem(null);
            setShowForm(true);
          }}
          className="rounded-lg bg-teal-700 px-4 py-2.5 text-sm font-medium text-white hover:bg-teal-800 transition-colors"
        >
          + New Announcement
        </button>
      </div>

      {/* Search */}
      <div className="mb-4">
        <input
          type="text"
          placeholder="Search announcements..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          className="w-full max-w-xs rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
        />
      </div>

      {/* Table */}
      {isLoading ? (
        <div className="animate-pulse space-y-3">
          {Array.from({ length: 4 }).map((_, i) => (
            <div key={i} className="h-12 rounded bg-gray-100" />
          ))}
        </div>
      ) : filtered.length === 0 ? (
        <div className="rounded-lg border border-gray-200 bg-white py-12 text-center">
          <p className="text-sm text-gray-500">No announcements found.</p>
        </div>
      ) : (
        <div className="overflow-hidden rounded-lg border border-gray-200 bg-white">
          <table className="min-w-full divide-y divide-gray-200">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase text-gray-500">
                  Title
                </th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase text-gray-500">
                  Audience
                </th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase text-gray-500">
                  Status
                </th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase text-gray-500">
                  Pinned
                </th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase text-gray-500">
                  Expires
                </th>
                <th className="px-4 py-3 text-right text-xs font-medium uppercase text-gray-500">
                  Actions
                </th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-200">
              {filtered.map((ann) => (
                <tr key={ann.id} className="hover:bg-gray-50">
                  <td className="max-w-xs px-4 py-3">
                    <span className="truncate text-sm font-medium text-gray-900">
                      {ann.title}
                    </span>
                  </td>
                  <td className="px-4 py-3">
                    <span className="rounded-full bg-blue-50 px-2 py-0.5 text-xs font-medium text-blue-700">
                      {ann.audience}
                    </span>
                  </td>
                  <td className="px-4 py-3">
                    <span
                      className={`inline-flex rounded-full px-2 py-0.5 text-xs font-medium ${
                        ann.isPublished
                          ? "bg-green-50 text-green-700"
                          : "bg-gray-100 text-gray-600"
                      }`}
                    >
                      {ann.isPublished ? "Published" : "Draft"}
                    </span>
                  </td>
                  <td className="px-4 py-3 text-sm text-gray-500">
                    {ann.isPinned ? "📌" : "—"}
                  </td>
                  <td className="px-4 py-3 text-sm text-gray-500">
                    {ann.expiresAt
                      ? new Date(ann.expiresAt).toLocaleDateString()
                      : "—"}
                  </td>
                  <td className="px-4 py-3 text-right">
                    <div className="flex items-center justify-end gap-2">
                      <button
                        onClick={() => {
                          setEditItem(ann);
                          setShowForm(true);
                        }}
                        className="rounded px-2 py-1 text-xs font-medium text-teal-700 hover:bg-teal-50"
                      >
                        Edit
                      </button>
                      {!ann.isPublished ? (
                        <button
                          onClick={() => publishMut.mutate(ann.id)}
                          className="rounded px-2 py-1 text-xs font-medium text-green-700 hover:bg-green-50"
                        >
                          Publish
                        </button>
                      ) : (
                        <button
                          onClick={() => unpublishMut.mutate(ann.id)}
                          className="rounded px-2 py-1 text-xs font-medium text-amber-700 hover:bg-amber-50"
                        >
                          Unpublish
                        </button>
                      )}
                      <button
                        onClick={() => {
                          if (confirm("Delete this announcement?"))
                            deleteMut.mutate(ann.id);
                        }}
                        className="rounded px-2 py-1 text-xs font-medium text-red-700 hover:bg-red-50"
                      >
                        Delete
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {showForm && (
        <AnnouncementFormModal
          announcement={editItem}
          onClose={() => {
            setShowForm(false);
            setEditItem(null);
          }}
          onSubmit={(data) => {
            if (editItem) {
              updateMut.mutate(
                { id: editItem.id, data },
                {
                  onSuccess: () => {
                    setShowForm(false);
                    setEditItem(null);
                  },
                }
              );
            } else {
              createMut.mutate(data, {
                onSuccess: () => {
                  setShowForm(false);
                  setEditItem(null);
                },
              });
            }
          }}
          isSubmitting={createMut.isPending || updateMut.isPending}
        />
      )}
    </div>
  );
}

/* ─── Announcement Form Modal ─────────────────────────── */

function AnnouncementFormModal({
  announcement,
  onClose,
  onSubmit,
  isSubmitting,
}: {
  announcement: Announcement | null;
  onClose: () => void;
  onSubmit: (data: CreateAnnouncementRequest) => void;
  isSubmitting: boolean;
}) {
  const [title, setTitle] = useState(announcement?.title ?? "");
  const [content, setContent] = useState(announcement?.content ?? "");
  const [audience, setAudience] = useState(announcement?.audience ?? "All");
  const [isPinned, setIsPinned] = useState(announcement?.isPinned ?? false);
  const [expiresAt, setExpiresAt] = useState(
    announcement?.expiresAt?.slice(0, 10) ?? ""
  );

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4">
      <div className="w-full max-w-lg max-h-[90vh] overflow-y-auto rounded-xl bg-white shadow-xl">
        <div className="flex items-center justify-between border-b border-gray-200 px-6 py-4">
          <h2 className="text-lg font-semibold text-gray-900">
            {announcement ? "Edit Announcement" : "New Announcement"}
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
              Title
            </label>
            <input
              value={title}
              onChange={(e) => setTitle(e.target.value)}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
            />
          </div>
          <div>
            <label className="mb-1 block text-sm font-medium text-gray-700">
              Content (HTML)
            </label>
            <textarea
              rows={5}
              value={content}
              onChange={(e) => setContent(e.target.value)}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm font-mono focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="mb-1 block text-sm font-medium text-gray-700">
                Audience
              </label>
              <select
                value={audience}
                onChange={(e) => setAudience(e.target.value)}
                className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
              >
                {AUDIENCES.map((a) => (
                  <option key={a} value={a}>
                    {a}
                  </option>
                ))}
              </select>
            </div>
            <div>
              <label className="mb-1 block text-sm font-medium text-gray-700">
                Expires At
              </label>
              <input
                type="date"
                value={expiresAt}
                onChange={(e) => setExpiresAt(e.target.value)}
                className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
              />
            </div>
          </div>
          <label className="flex items-center gap-2">
            <input
              type="checkbox"
              checked={isPinned}
              onChange={(e) => setIsPinned(e.target.checked)}
              className="rounded border-gray-300 text-teal-600 focus:ring-teal-500"
            />
            <span className="text-sm text-gray-700">Pin this announcement</span>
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
            disabled={isSubmitting || !title || !content}
            onClick={() =>
              onSubmit({
                title,
                content,
                audience,
                isPinned,
                expiresAt: expiresAt || undefined,
              })
            }
            className="rounded-lg bg-teal-700 px-4 py-2 text-sm font-medium text-white hover:bg-teal-800 disabled:opacity-50"
          >
            {isSubmitting
              ? "Saving..."
              : announcement
                ? "Update"
                : "Create"}
          </button>
        </div>
      </div>
    </div>
  );
}
