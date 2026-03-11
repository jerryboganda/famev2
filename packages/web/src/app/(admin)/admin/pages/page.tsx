"use client";

import { useState } from "react";
import {
  useAdminPages,
  useCreatePage,
  useUpdatePage,
  usePublishPage,
  useUnpublishPage,
  useDeletePage,
} from "@/hooks/use-admin-content";
import type { CreatePageRequest, CmsPage } from "@/lib/content-api";

function StatusBadge({ status }: { status: string }) {
  const styles: Record<string, string> = {
    Draft: "bg-gray-100 text-gray-600",
    Published: "bg-green-50 text-green-700",
    Archived: "bg-amber-50 text-amber-700",
  };
  return (
    <span
      className={`inline-flex rounded-full px-2 py-0.5 text-xs font-medium ${styles[status] ?? styles.Draft}`}
    >
      {status}
    </span>
  );
}

function pageStatus(p: CmsPage): string {
  if (p.status === "Archived") return "Archived";
  if (p.status === "Published") return "Published";
  return "Draft";
}

export default function AdminPagesPage() {
  const { data: pages, isLoading } = useAdminPages();
  const createMut = useCreatePage();
  const updateMut = useUpdatePage();
  const publishMut = usePublishPage();
  const unpublishMut = useUnpublishPage();
  const deleteMut = useDeletePage();

  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState<string>("all");
  const [showForm, setShowForm] = useState(false);
  const [editPage, setEditPage] = useState<CmsPage | null>(null);

  const filtered = (pages ?? []).filter((p) => {
    const matchSearch =
      !search || p.title.toLowerCase().includes(search.toLowerCase());
    const matchStatus =
      statusFilter === "all" || pageStatus(p) === statusFilter;
    return matchSearch && matchStatus;
  });

  return (
    <div>
      <div className="mb-6 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">CMS Pages</h1>
          <p className="mt-1 text-sm text-gray-500">
            Manage static content pages.
          </p>
        </div>
        <button
          onClick={() => {
            setEditPage(null);
            setShowForm(true);
          }}
          className="rounded-lg bg-teal-700 px-4 py-2.5 text-sm font-medium text-white hover:bg-teal-800 transition-colors"
        >
          + New Page
        </button>
      </div>

      {/* Filters */}
      <div className="mb-4 flex flex-col gap-3 sm:flex-row">
        <input
          type="text"
          placeholder="Search pages..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500 sm:max-w-xs"
        />
        <select
          value={statusFilter}
          onChange={(e) => setStatusFilter(e.target.value)}
          className="rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
        >
          <option value="all">All Statuses</option>
          <option value="Draft">Draft</option>
          <option value="Published">Published</option>
          <option value="Archived">Archived</option>
        </select>
      </div>

      {/* Table */}
      {isLoading ? (
        <div className="animate-pulse space-y-3">
          {Array.from({ length: 5 }).map((_, i) => (
            <div key={i} className="h-12 rounded bg-gray-100" />
          ))}
        </div>
      ) : filtered.length === 0 ? (
        <div className="rounded-lg border border-gray-200 bg-white py-12 text-center">
          <p className="text-sm text-gray-500">No pages found.</p>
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
                  Slug
                </th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase text-gray-500">
                  Order
                </th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase text-gray-500">
                  Status
                </th>
                <th className="px-4 py-3 text-right text-xs font-medium uppercase text-gray-500">
                  Actions
                </th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-200">
              {filtered.map((pg) => {
                const st = pageStatus(pg);
                return (
                  <tr key={pg.id} className="hover:bg-gray-50">
                    <td className="max-w-xs px-4 py-3">
                      <span className="truncate text-sm font-medium text-gray-900">
                        {pg.title}
                      </span>
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-500 font-mono">
                      /{pg.slug}
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-400">
                      {pg.sortOrder}
                    </td>
                    <td className="px-4 py-3">
                      <StatusBadge status={st} />
                    </td>
                    <td className="px-4 py-3 text-right">
                      <div className="flex items-center justify-end gap-2">
                        <button
                          onClick={() => {
                            setEditPage(pg);
                            setShowForm(true);
                          }}
                          className="rounded px-2 py-1 text-xs font-medium text-teal-700 hover:bg-teal-50"
                        >
                          Edit
                        </button>
                        {st === "Draft" && (
                          <button
                            onClick={() => publishMut.mutate(pg.id)}
                            className="rounded px-2 py-1 text-xs font-medium text-green-700 hover:bg-green-50"
                          >
                            Publish
                          </button>
                        )}
                        {st === "Published" && (
                          <button
                            onClick={() => unpublishMut.mutate(pg.id)}
                            className="rounded px-2 py-1 text-xs font-medium text-amber-700 hover:bg-amber-50"
                          >
                            Unpublish
                          </button>
                        )}
                        <button
                          onClick={() => {
                            if (confirm("Delete this page?"))
                              deleteMut.mutate(pg.id);
                          }}
                          className="rounded px-2 py-1 text-xs font-medium text-red-700 hover:bg-red-50"
                        >
                          Delete
                        </button>
                      </div>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      )}

      {showForm && (
        <PageFormModal
          page={editPage}
          onClose={() => {
            setShowForm(false);
            setEditPage(null);
          }}
          onSubmit={(data) => {
            if (editPage) {
              updateMut.mutate(
                { id: editPage.id, data },
                { onSuccess: () => { setShowForm(false); setEditPage(null); } }
              );
            } else {
              createMut.mutate(data, {
                onSuccess: () => { setShowForm(false); setEditPage(null); },
              });
            }
          }}
          isSubmitting={createMut.isPending || updateMut.isPending}
        />
      )}
    </div>
  );
}

/* ─── Page Form Modal ─────────────────────────────────────── */

function toSlug(s: string) {
  return s
    .toLowerCase()
    .replace(/[^a-z0-9]+/g, "-")
    .replace(/(^-|-$)/g, "");
}

function PageFormModal({
  page,
  onClose,
  onSubmit,
  isSubmitting,
}: {
  page: CmsPage | null;
  onClose: () => void;
  onSubmit: (data: CreatePageRequest) => void;
  isSubmitting: boolean;
}) {
  const [title, setTitle] = useState(page?.title ?? "");
  const [slug, setSlug] = useState(page?.slug ?? "");
  const [body, setBody] = useState(page?.body ?? "");
  const [metaDescription, setMetaDescription] = useState(
    page?.metaDescription ?? ""
  );
  const [sortOrder, setSortOrder] = useState(page?.sortOrder ?? 0);
  const [autoSlug, setAutoSlug] = useState(!page);

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4">
      <div className="w-full max-w-lg max-h-[90vh] overflow-y-auto rounded-xl bg-white shadow-xl">
        <div className="flex items-center justify-between border-b border-gray-200 px-6 py-4">
          <h2 className="text-lg font-semibold text-gray-900">
            {page ? "Edit Page" : "New Page"}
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
              onChange={(e) => {
                setTitle(e.target.value);
                if (autoSlug) setSlug(toSlug(e.target.value));
              }}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
            />
          </div>
          <div>
            <label className="mb-1 block text-sm font-medium text-gray-700">
              Slug
            </label>
            <input
              value={slug}
              onChange={(e) => {
                setSlug(e.target.value);
                setAutoSlug(false);
              }}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm font-mono focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
            />
          </div>
          <div>
            <label className="mb-1 block text-sm font-medium text-gray-700">
              Body (HTML)
            </label>
            <textarea
              rows={8}
              value={body}
              onChange={(e) => setBody(e.target.value)}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm font-mono focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
            />
          </div>
          <div>
            <label className="mb-1 block text-sm font-medium text-gray-700">
              Meta Description
            </label>
            <input
              value={metaDescription}
              onChange={(e) => setMetaDescription(e.target.value)}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
            />
          </div>
          <div>
            <label className="mb-1 block text-sm font-medium text-gray-700">
              Sort Order
            </label>
            <input
              type="number"
              value={sortOrder}
              onChange={(e) => setSortOrder(Number(e.target.value))}
              className="w-24 rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
            />
          </div>
        </div>
        <div className="flex justify-end gap-3 border-t border-gray-200 px-6 py-4">
          <button
            onClick={onClose}
            className="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50"
          >
            Cancel
          </button>
          <button
            disabled={isSubmitting || !title || !slug || !body}
            onClick={() =>
              onSubmit({
                title,
                slug,
                body,
                metaDescription: metaDescription || undefined,
                sortOrder,
              })
            }
            className="rounded-lg bg-teal-700 px-4 py-2 text-sm font-medium text-white hover:bg-teal-800 disabled:opacity-50"
          >
            {isSubmitting ? "Saving..." : page ? "Update" : "Create"}
          </button>
        </div>
      </div>
    </div>
  );
}
