"use client";

import { useState, useMemo } from "react";
import {
  useAdminFaqs,
  useCreateFaq,
  useUpdateFaq,
  usePublishFaq,
  useUnpublishFaq,
  useDeleteFaq,
} from "@/hooks/use-admin-content";
import type { CreateFaqRequest, Faq } from "@/lib/content-api";

export default function AdminFaqPage() {
  const { data: faqs, isLoading } = useAdminFaqs();
  const createMut = useCreateFaq();
  const updateMut = useUpdateFaq();
  const publishMut = usePublishFaq();
  const unpublishMut = useUnpublishFaq();
  const deleteMut = useDeleteFaq();

  const [search, setSearch] = useState("");
  const [catFilter, setCatFilter] = useState<string>("all");
  const [showForm, setShowForm] = useState(false);
  const [editFaq, setEditFaq] = useState<Faq | null>(null);

  const categories = useMemo(() => {
    if (!faqs) return [];
    return Array.from(new Set(faqs.map((f) => f.category).filter(Boolean))).sort();
  }, [faqs]);

  const filtered = (faqs ?? [])
    .filter((f) => {
      const matchSearch =
        !search || f.question.toLowerCase().includes(search.toLowerCase());
      const matchCat = catFilter === "all" || f.category === catFilter;
      return matchSearch && matchCat;
    })
    .sort((a, b) => a.sortOrder - b.sortOrder);

  return (
    <div>
      <div className="mb-6 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">FAQ Management</h1>
          <p className="mt-1 text-sm text-gray-500">
            Manage frequently asked questions.
          </p>
        </div>
        <button
          onClick={() => {
            setEditFaq(null);
            setShowForm(true);
          }}
          className="rounded-lg bg-teal-700 px-4 py-2.5 text-sm font-medium text-white hover:bg-teal-800 transition-colors"
        >
          + New FAQ
        </button>
      </div>

      {/* Filters */}
      <div className="mb-4 flex flex-col gap-3 sm:flex-row">
        <input
          type="text"
          placeholder="Search questions..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500 sm:max-w-xs"
        />
        <select
          value={catFilter}
          onChange={(e) => setCatFilter(e.target.value)}
          className="rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
        >
          <option value="all">All Categories</option>
          {categories.map((c) => (
            <option key={c} value={c}>
              {c}
            </option>
          ))}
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
          <p className="text-sm text-gray-500">No FAQs found.</p>
        </div>
      ) : (
        <div className="overflow-hidden rounded-lg border border-gray-200 bg-white">
          <table className="min-w-full divide-y divide-gray-200">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase text-gray-500">
                  #
                </th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase text-gray-500">
                  Question
                </th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase text-gray-500">
                  Category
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
              {filtered.map((faq) => (
                <tr key={faq.id} className="hover:bg-gray-50">
                  <td className="px-4 py-3 text-sm text-gray-400">
                    {faq.sortOrder}
                  </td>
                  <td className="max-w-md px-4 py-3">
                    <div className="truncate text-sm font-medium text-gray-900">
                      {faq.question}
                    </div>
                  </td>
                  <td className="px-4 py-3">
                    <span className="rounded-full bg-gray-100 px-2 py-0.5 text-xs font-medium text-gray-600">
                      {faq.category}
                    </span>
                  </td>
                  <td className="px-4 py-3">
                    <span
                      className={`inline-flex rounded-full px-2 py-0.5 text-xs font-medium ${
                        faq.isPublished
                          ? "bg-green-50 text-green-700"
                          : "bg-gray-100 text-gray-600"
                      }`}
                    >
                      {faq.isPublished ? "Published" : "Draft"}
                    </span>
                  </td>
                  <td className="px-4 py-3 text-right">
                    <div className="flex items-center justify-end gap-2">
                      <button
                        onClick={() => {
                          setEditFaq(faq);
                          setShowForm(true);
                        }}
                        className="rounded px-2 py-1 text-xs font-medium text-teal-700 hover:bg-teal-50"
                      >
                        Edit
                      </button>
                      {!faq.isPublished ? (
                        <button
                          onClick={() => publishMut.mutate(faq.id)}
                          className="rounded px-2 py-1 text-xs font-medium text-green-700 hover:bg-green-50"
                        >
                          Publish
                        </button>
                      ) : (
                        <button
                          onClick={() => unpublishMut.mutate(faq.id)}
                          className="rounded px-2 py-1 text-xs font-medium text-amber-700 hover:bg-amber-50"
                        >
                          Unpublish
                        </button>
                      )}
                      <button
                        onClick={() => {
                          if (confirm("Delete this FAQ?"))
                            deleteMut.mutate(faq.id);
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

      {/* Create / Edit Modal */}
      {showForm && (
        <FaqFormModal
          faq={editFaq}
          categories={categories}
          onClose={() => {
            setShowForm(false);
            setEditFaq(null);
          }}
          onSubmit={(data) => {
            if (editFaq) {
              updateMut.mutate(
                { id: editFaq.id, data },
                {
                  onSuccess: () => {
                    setShowForm(false);
                    setEditFaq(null);
                  },
                }
              );
            } else {
              createMut.mutate(data, {
                onSuccess: () => {
                  setShowForm(false);
                  setEditFaq(null);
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

/* ─── FAQ Form Modal ──────────────────────────────────────── */

function FaqFormModal({
  faq,
  categories,
  onClose,
  onSubmit,
  isSubmitting,
}: {
  faq: Faq | null;
  categories: string[];
  onClose: () => void;
  onSubmit: (data: CreateFaqRequest) => void;
  isSubmitting: boolean;
}) {
  const [question, setQuestion] = useState(faq?.question ?? "");
  const [answer, setAnswer] = useState(faq?.answer ?? "");
  const [category, setCategory] = useState(faq?.category ?? "");
  const [sortOrder, setSortOrder] = useState(faq?.sortOrder ?? 0);

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4">
      <div className="w-full max-w-lg rounded-xl bg-white shadow-xl">
        <div className="flex items-center justify-between border-b border-gray-200 px-6 py-4">
          <h2 className="text-lg font-semibold text-gray-900">
            {faq ? "Edit FAQ" : "New FAQ"}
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
              Question
            </label>
            <input
              value={question}
              onChange={(e) => setQuestion(e.target.value)}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
            />
          </div>
          <div>
            <label className="mb-1 block text-sm font-medium text-gray-700">
              Answer (HTML)
            </label>
            <textarea
              rows={4}
              value={answer}
              onChange={(e) => setAnswer(e.target.value)}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm font-mono focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="mb-1 block text-sm font-medium text-gray-700">
                Category
              </label>
              <input
                value={category}
                onChange={(e) => setCategory(e.target.value)}
                list="faq-categories"
                className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
                placeholder="e.g. General, Billing"
              />
              <datalist id="faq-categories">
                {categories.map((c) => (
                  <option key={c} value={c} />
                ))}
              </datalist>
            </div>
            <div>
              <label className="mb-1 block text-sm font-medium text-gray-700">
                Sort Order
              </label>
              <input
                type="number"
                value={sortOrder}
                onChange={(e) => setSortOrder(Number(e.target.value))}
                className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
              />
            </div>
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
            disabled={isSubmitting || !question || !answer || !category}
            onClick={() => onSubmit({ question, answer, category, sortOrder })}
            className="rounded-lg bg-teal-700 px-4 py-2 text-sm font-medium text-white hover:bg-teal-800 disabled:opacity-50"
          >
            {isSubmitting ? "Saving..." : faq ? "Update" : "Create"}
          </button>
        </div>
      </div>
    </div>
  );
}
