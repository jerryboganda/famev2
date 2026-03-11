"use client";

import { useState } from "react";
import {
  useAdminTemplates,
  useCreateTemplate,
  useUpdateTemplate,
  useActivateTemplate,
  useDeactivateTemplate,
  useDeleteTemplate,
} from "@/hooks/use-admin-templates";
import type {
  CertificateTemplate,
  CreateTemplateRequest,
} from "@/lib/certificate-api";

export default function AdminTemplatesPage() {
  const { data: templates, isLoading } = useAdminTemplates();
  const createMut = useCreateTemplate();
  const updateMut = useUpdateTemplate();
  const activateMut = useActivateTemplate();
  const deactivateMut = useDeactivateTemplate();
  const deleteMut = useDeleteTemplate();

  const [search, setSearch] = useState("");
  const [showForm, setShowForm] = useState(false);
  const [editTpl, setEditTpl] = useState<CertificateTemplate | null>(null);

  const filtered = (templates ?? []).filter(
    (t) => !search || t.name.toLowerCase().includes(search.toLowerCase())
  );

  return (
    <div>
      <div className="mb-6 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">
            Certificate Templates
          </h1>
          <p className="mt-1 text-sm text-gray-500">
            Manage certificate templates issued to students.
          </p>
        </div>
        <button
          onClick={() => {
            setEditTpl(null);
            setShowForm(true);
          }}
          className="rounded-lg bg-teal-700 px-4 py-2.5 text-sm font-medium text-white hover:bg-teal-800 transition-colors"
        >
          + New Template
        </button>
      </div>

      {/* Search */}
      <div className="mb-4">
        <input
          type="text"
          placeholder="Search templates..."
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
          <p className="text-sm text-gray-500">No templates found.</p>
        </div>
      ) : (
        <div className="overflow-hidden rounded-lg border border-gray-200 bg-white">
          <table className="min-w-full divide-y divide-gray-200">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase text-gray-500">
                  Name
                </th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase text-gray-500">
                  Description
                </th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase text-gray-500">
                  Status
                </th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase text-gray-500">
                  Created
                </th>
                <th className="px-4 py-3 text-right text-xs font-medium uppercase text-gray-500">
                  Actions
                </th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-200">
              {filtered.map((tpl) => (
                <tr key={tpl.id} className="hover:bg-gray-50">
                  <td className="px-4 py-3 text-sm font-medium text-gray-900">
                    {tpl.name}
                  </td>
                  <td className="max-w-xs px-4 py-3">
                    <span className="truncate text-sm text-gray-500">
                      {tpl.description ?? "—"}
                    </span>
                  </td>
                  <td className="px-4 py-3">
                    <span
                      className={`inline-flex rounded-full px-2 py-0.5 text-xs font-medium ${
                        tpl.isActive
                          ? "bg-green-50 text-green-700"
                          : "bg-gray-100 text-gray-600"
                      }`}
                    >
                      {tpl.isActive ? "Active" : "Inactive"}
                    </span>
                  </td>
                  <td className="px-4 py-3 text-sm text-gray-500">
                    {new Date(tpl.createdAt).toLocaleDateString()}
                  </td>
                  <td className="px-4 py-3 text-right">
                    <div className="flex items-center justify-end gap-2">
                      <button
                        onClick={() => {
                          setEditTpl(tpl);
                          setShowForm(true);
                        }}
                        className="rounded px-2 py-1 text-xs font-medium text-teal-700 hover:bg-teal-50"
                      >
                        Edit
                      </button>
                      {tpl.isActive ? (
                        <button
                          onClick={() => deactivateMut.mutate(tpl.id)}
                          className="rounded px-2 py-1 text-xs font-medium text-amber-700 hover:bg-amber-50"
                        >
                          Deactivate
                        </button>
                      ) : (
                        <button
                          onClick={() => activateMut.mutate(tpl.id)}
                          className="rounded px-2 py-1 text-xs font-medium text-green-700 hover:bg-green-50"
                        >
                          Activate
                        </button>
                      )}
                      <button
                        onClick={() => {
                          if (confirm("Delete this template?"))
                            deleteMut.mutate(tpl.id);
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
        <TemplateFormModal
          template={editTpl}
          onClose={() => {
            setShowForm(false);
            setEditTpl(null);
          }}
          onSubmit={(data) => {
            if (editTpl) {
              updateMut.mutate(
                { id: editTpl.id, data },
                {
                  onSuccess: () => {
                    setShowForm(false);
                    setEditTpl(null);
                  },
                }
              );
            } else {
              createMut.mutate(data, {
                onSuccess: () => {
                  setShowForm(false);
                  setEditTpl(null);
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

/* ─── Template Form Modal ─────────────────────────────── */

function TemplateFormModal({
  template,
  onClose,
  onSubmit,
  isSubmitting,
}: {
  template: CertificateTemplate | null;
  onClose: () => void;
  onSubmit: (data: CreateTemplateRequest) => void;
  isSubmitting: boolean;
}) {
  const [name, setName] = useState(template?.name ?? "");
  const [description, setDescription] = useState(template?.description ?? "");
  const [templateHtml, setTemplateHtml] = useState(
    template?.templateHtml ?? ""
  );
  const [backgroundImageUrl, setBackgroundImageUrl] = useState(
    template?.backgroundImageUrl ?? ""
  );
  const [examTrackId, setExamTrackId] = useState(
    template?.examTrackId ?? ""
  );

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4">
      <div className="w-full max-w-2xl max-h-[90vh] overflow-y-auto rounded-xl bg-white shadow-xl">
        <div className="flex items-center justify-between border-b border-gray-200 px-6 py-4">
          <h2 className="text-lg font-semibold text-gray-900">
            {template ? "Edit Template" : "New Template"}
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
              Name
            </label>
            <input
              value={name}
              onChange={(e) => setName(e.target.value)}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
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
          <div>
            <label className="mb-1 block text-sm font-medium text-gray-700">
              Template HTML
            </label>
            <textarea
              rows={10}
              value={templateHtml}
              onChange={(e) => setTemplateHtml(e.target.value)}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm font-mono focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
              placeholder="<div class='certificate'>{{StudentName}} — {{CourseName}}</div>"
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="mb-1 block text-sm font-medium text-gray-700">
                Background Image URL
              </label>
              <input
                value={backgroundImageUrl}
                onChange={(e) => setBackgroundImageUrl(e.target.value)}
                className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
                placeholder="https://..."
              />
            </div>
            <div>
              <label className="mb-1 block text-sm font-medium text-gray-700">
                Exam Track ID (optional)
              </label>
              <input
                value={examTrackId}
                onChange={(e) => setExamTrackId(e.target.value)}
                className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
                placeholder="GUID or leave empty"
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
            disabled={isSubmitting || !name || !templateHtml}
            onClick={() =>
              onSubmit({
                name,
                templateHtml,
                description: description || undefined,
                backgroundImageUrl: backgroundImageUrl || undefined,
                examTrackId: examTrackId || undefined,
              })
            }
            className="rounded-lg bg-teal-700 px-4 py-2 text-sm font-medium text-white hover:bg-teal-800 disabled:opacity-50"
          >
            {isSubmitting ? "Saving..." : template ? "Update" : "Create"}
          </button>
        </div>
      </div>
    </div>
  );
}
