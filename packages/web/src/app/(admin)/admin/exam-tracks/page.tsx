"use client";

import { useState, useCallback } from "react";
import {
  useExamTracks,
  useCreateExamTrack,
  useUpdateExamTrack,
  useDeleteExamTrack,
} from "@/hooks/use-catalog";
import type { ExamTrack, CreateExamTrackRequest, UpdateExamTrackRequest } from "@/lib/catalog-api";

type Modal = "none" | "create" | "edit";

export default function AdminExamTracksPage() {
  const [modal, setModal] = useState<Modal>("none");
  const [editingTrack, setEditingTrack] = useState<ExamTrack | null>(null);

  const { data: tracks = [], isLoading } = useExamTracks(true);
  const createTrack = useCreateExamTrack();
  const updateTrack = useUpdateExamTrack();
  const deleteTrack = useDeleteExamTrack();

  const handleCreate = useCallback(
    async (data: CreateExamTrackRequest) => {
      await createTrack.mutateAsync(data);
      setModal("none");
    },
    [createTrack]
  );

  const handleUpdate = useCallback(
    async (id: string, data: UpdateExamTrackRequest) => {
      await updateTrack.mutateAsync({ id, data });
      setModal("none");
      setEditingTrack(null);
    },
    [updateTrack]
  );

  const handleDelete = useCallback(
    (id: string) => {
      if (window.confirm("Delete this exam track? All associated courses will be orphaned.")) {
        deleteTrack.mutate(id);
      }
    },
    [deleteTrack]
  );

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Exam Tracks</h1>
          <p className="mt-1 text-sm text-gray-500">
            Manage exam categories and their associated courses.
          </p>
        </div>
        <button
          type="button"
          onClick={() => setModal("create")}
          className="rounded-lg bg-teal-700 px-4 py-2 text-sm font-semibold text-white hover:bg-teal-800"
        >
          + New Track
        </button>
      </div>

      {/* Grid */}
      {isLoading ? (
        <div className="py-12 text-center text-gray-500">Loading tracks...</div>
      ) : tracks.length === 0 ? (
        <div className="py-12 text-center text-gray-400">
          No exam tracks yet. Create one to organize courses.
        </div>
      ) : (
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {tracks.map((track) => (
            <div
              key={track.id}
              className="rounded-xl border border-gray-200 bg-white p-5 transition hover:shadow-md"
            >
              <div className="flex items-start justify-between">
                <div className="flex items-center gap-3">
                  {track.iconUrl ? (
                    <span className="text-2xl">{track.iconUrl}</span>
                  ) : (
                    <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-teal-100 text-lg font-bold text-teal-700">
                      {track.name[0]}
                    </div>
                  )}
                  <div>
                    <h3 className="font-semibold text-gray-900">{track.name}</h3>
                    <p className="text-xs text-gray-400">/{track.slug}</p>
                  </div>
                </div>
                <span
                  className={`inline-flex rounded-full px-2 py-0.5 text-xs font-medium ${
                    track.isActive ? "bg-green-50 text-green-700" : "bg-gray-100 text-gray-500"
                  }`}
                >
                  {track.isActive ? "Active" : "Inactive"}
                </span>
              </div>

              {track.description && (
                <p className="mt-3 text-sm text-gray-500 line-clamp-2">
                  {track.description}
                </p>
              )}

              <div className="mt-4 flex items-center justify-between">
                <span className="text-sm text-gray-600">
                  {track.courseCount} course{track.courseCount !== 1 ? "s" : ""}
                </span>
                <div className="flex gap-2">
                  <button
                    type="button"
                    onClick={() => {
                      setEditingTrack(track);
                      setModal("edit");
                    }}
                    className="rounded border border-gray-200 px-2 py-1 text-xs font-medium text-gray-600 hover:bg-gray-50"
                  >
                    Edit
                  </button>
                  <button
                    type="button"
                    onClick={() => handleDelete(track.id)}
                    className="rounded border border-red-200 px-2 py-1 text-xs font-medium text-red-600 hover:bg-red-50"
                  >
                    Delete
                  </button>
                </div>
              </div>
            </div>
          ))}
        </div>
      )}

      {/* Create Modal */}
      {modal === "create" && (
        <TrackFormModal
          title="Create Exam Track"
          onClose={() => setModal("none")}
          onSubmit={(data) => handleCreate(data as CreateExamTrackRequest)}
          isPending={createTrack.isPending}
        />
      )}

      {/* Edit Modal */}
      {modal === "edit" && editingTrack && (
        <TrackFormModal
          title="Edit Exam Track"
          initial={editingTrack}
          onClose={() => { setModal("none"); setEditingTrack(null); }}
          onSubmit={(data) => handleUpdate(editingTrack.id, data as UpdateExamTrackRequest)}
          isPending={updateTrack.isPending}
        />
      )}
    </div>
  );
}

// ─── Track Form Modal ────────────────────────────────────

function TrackFormModal({
  title,
  initial,
  onClose,
  onSubmit,
  isPending,
}: {
  title: string;
  initial?: ExamTrack;
  onClose: () => void;
  onSubmit: (data: CreateExamTrackRequest | UpdateExamTrackRequest) => void;
  isPending: boolean;
}) {
  const [name, setName] = useState(initial?.name ?? "");
  const [slug, setSlug] = useState(initial?.slug ?? "");
  const [description, setDescription] = useState(initial?.description ?? "");
  const [iconUrl, setIconUrl] = useState(initial?.iconUrl ?? "");
  const [sortOrder, setSortOrder] = useState(initial?.sortOrder ?? 0);

  const autoSlug = (t: string) =>
    t.toLowerCase().replace(/[^a-z0-9]+/g, "-").replace(/^-|-$/g, "");

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40">
      <div className="w-full max-w-md rounded-2xl bg-white p-6 shadow-xl">
        <h2 className="text-lg font-bold text-gray-900">{title}</h2>

        <div className="mt-4 space-y-4">
          <div>
            <label className="block text-sm font-medium text-gray-700">Name *</label>
            <input
              type="text"
              value={name}
              onChange={(e) => {
                setName(e.target.value);
                if (!initial) setSlug(autoSlug(e.target.value));
              }}
              className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700">Slug</label>
            <input
              type="text"
              value={slug}
              onChange={(e) => setSlug(e.target.value)}
              className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700">Description</label>
            <textarea
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              rows={3}
              className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm"
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium text-gray-700">Icon (emoji/URL)</label>
              <input
                type="text"
                value={iconUrl}
                onChange={(e) => setIconUrl(e.target.value)}
                placeholder="🏥"
                className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700">Sort Order</label>
              <input
                type="number"
                value={sortOrder}
                onChange={(e) => setSortOrder(Number(e.target.value))}
                className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm"
              />
            </div>
          </div>
        </div>

        <div className="mt-6 flex justify-end gap-3">
          <button
            type="button"
            onClick={onClose}
            className="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50"
          >
            Cancel
          </button>
          <button
            type="button"
            disabled={!name || !slug || isPending}
            onClick={() =>
              onSubmit({
                name,
                slug,
                description: description || null,
                iconUrl: iconUrl || null,
                sortOrder,
              })
            }
            className="rounded-lg bg-teal-700 px-4 py-2 text-sm font-semibold text-white hover:bg-teal-800 disabled:opacity-50"
          >
            {isPending ? "Saving..." : initial ? "Update" : "Create"}
          </button>
        </div>
      </div>
    </div>
  );
}
