"use client";

import { useState } from "react";
import {
  useAdminUsers,
  useLockUser,
  useUnlockUser,
  useAssignRole,
  useRemoveRole,
} from "@/hooks/use-admin";
import type { UserSummary } from "@/lib/admin-api";

const ALL_ROLES = ["Admin", "Student", "Teacher", "Ambassador", "ContentManager"];

export default function AdminUsersPage() {
  const [search, setSearch] = useState("");
  const [roleFilter, setRoleFilter] = useState("");
  const [selectedUser, setSelectedUser] = useState<UserSummary | null>(null);

  const { data: users = [], isLoading } = useAdminUsers({
    search: search || undefined,
    role: roleFilter || undefined,
  });
  const lockUser = useLockUser();
  const unlockUser = useUnlockUser();
  const assignRole = useAssignRole();
  const removeRole = useRemoveRole();

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold text-gray-900">Users</h1>
        <p className="mt-1 text-sm text-gray-500">
          Manage platform users, roles, and account status.
        </p>
      </div>

      {/* Filters */}
      <div className="flex flex-wrap gap-3">
        <input
          type="text"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          placeholder="Search by name or email..."
          className="rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
        />
        <select
          value={roleFilter}
          onChange={(e) => setRoleFilter(e.target.value)}
          className="rounded-lg border border-gray-300 px-3 py-2 text-sm"
        >
          <option value="">All Roles</option>
          {ALL_ROLES.map((r) => (
            <option key={r} value={r}>{r}</option>
          ))}
        </select>
      </div>

      {/* Table */}
      {isLoading ? (
        <div className="py-12 text-center text-gray-500">Loading users...</div>
      ) : users.length === 0 ? (
        <div className="py-12 text-center text-gray-400">No users found.</div>
      ) : (
        <div className="overflow-x-auto rounded-xl border border-gray-200 bg-white">
          <table className="min-w-full divide-y divide-gray-200">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase tracking-wider text-gray-500">User</th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase tracking-wider text-gray-500">Roles</th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase tracking-wider text-gray-500">Verified</th>
                <th className="px-4 py-3 text-left text-xs font-medium uppercase tracking-wider text-gray-500">Status</th>
                <th className="px-4 py-3 text-right text-xs font-medium uppercase tracking-wider text-gray-500">Actions</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-200">
              {users.map((u) => (
                <tr key={u.id} className="hover:bg-gray-50">
                  <td className="px-4 py-3">
                    <div className="text-sm font-medium text-gray-900">
                      {u.firstName} {u.lastName}
                    </div>
                    <div className="text-xs text-gray-400">{u.email}</div>
                  </td>
                  <td className="px-4 py-3">
                    <div className="flex flex-wrap gap-1">
                      {u.roles.length > 0 ? (
                        u.roles.map((r) => (
                          <span key={r} className="inline-flex rounded-full bg-teal-50 px-2 py-0.5 text-xs font-medium text-teal-700">
                            {r}
                          </span>
                        ))
                      ) : (
                        <span className="text-xs text-gray-400">No roles</span>
                      )}
                    </div>
                  </td>
                  <td className="px-4 py-3">
                    <span className={`inline-flex rounded-full px-2 py-0.5 text-xs font-medium ${
                      u.emailConfirmed ? "bg-green-50 text-green-700" : "bg-yellow-50 text-yellow-700"
                    }`}>
                      {u.emailConfirmed ? "Yes" : "No"}
                    </span>
                  </td>
                  <td className="px-4 py-3">
                    <span className={`inline-flex rounded-full px-2 py-0.5 text-xs font-medium ${
                      u.isActive ? "bg-green-50 text-green-700" : "bg-red-50 text-red-600"
                    }`}>
                      {u.isActive ? "Active" : "Locked"}
                    </span>
                  </td>
                  <td className="px-4 py-3 text-right">
                    <div className="flex justify-end gap-2">
                      <button
                        type="button"
                        onClick={() => setSelectedUser(u)}
                        className="rounded border border-gray-200 px-2 py-1 text-xs font-medium text-teal-700 hover:bg-teal-50"
                      >
                        Manage
                      </button>
                      <button
                        type="button"
                        onClick={() => u.isActive ? lockUser.mutate(u.id) : unlockUser.mutate(u.id)}
                        className={`rounded border px-2 py-1 text-xs font-medium ${
                          u.isActive
                            ? "border-red-200 text-red-600 hover:bg-red-50"
                            : "border-green-200 text-green-700 hover:bg-green-50"
                        }`}
                      >
                        {u.isActive ? "Lock" : "Unlock"}
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {/* User Detail Panel */}
      {selectedUser && (
        <UserDetailPanel
          user={selectedUser}
          onClose={() => setSelectedUser(null)}
          onAssignRole={(role) =>
            assignRole.mutate(
              { userId: selectedUser.id, data: { roleName: role } },
              { onSuccess: () => setSelectedUser(null) }
            )
          }
          onRemoveRole={(role) =>
            removeRole.mutate(
              { userId: selectedUser.id, data: { roleName: role } },
              { onSuccess: () => setSelectedUser(null) }
            )
          }
          isAssigning={assignRole.isPending}
          isRemoving={removeRole.isPending}
        />
      )}
    </div>
  );
}

// ─── User Detail / Role Management Panel ─────────────────

function UserDetailPanel({
  user,
  onClose,
  onAssignRole,
  onRemoveRole,
  isAssigning,
  isRemoving,
}: {
  user: UserSummary;
  onClose: () => void;
  onAssignRole: (role: string) => void;
  onRemoveRole: (role: string) => void;
  isAssigning: boolean;
  isRemoving: boolean;
}) {
  const [newRole, setNewRole] = useState("");
  const availableRoles = ALL_ROLES.filter((r) => !user.roles.includes(r));

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40">
      <div className="w-full max-w-md rounded-2xl bg-white p-6 shadow-xl">
        <div className="flex items-center justify-between">
          <h2 className="text-lg font-bold text-gray-900">Manage User</h2>
          <button type="button" onClick={onClose} className="text-gray-400 hover:text-gray-600">✕</button>
        </div>

        <div className="mt-4 space-y-3">
          <div>
            <div className="text-sm font-medium text-gray-900">
              {user.firstName} {user.lastName}
            </div>
            <div className="text-sm text-gray-500">{user.email}</div>
          </div>

          <div>
            <div className="text-xs font-medium uppercase text-gray-500">Current Roles</div>
            <div className="mt-2 flex flex-wrap gap-2">
              {user.roles.length > 0 ? (
                user.roles.map((r) => (
                  <div key={r} className="flex items-center gap-1 rounded-full bg-teal-50 px-3 py-1 text-sm font-medium text-teal-700">
                    {r}
                    <button
                      type="button"
                      disabled={isRemoving}
                      onClick={() => onRemoveRole(r)}
                      className="ml-1 text-teal-400 hover:text-red-500"
                      title={`Remove ${r} role`}
                    >
                      ×
                    </button>
                  </div>
                ))
              ) : (
                <span className="text-sm text-gray-400">No roles assigned</span>
              )}
            </div>
          </div>

          {availableRoles.length > 0 && (
            <div>
              <div className="text-xs font-medium uppercase text-gray-500">Assign Role</div>
              <div className="mt-2 flex gap-2">
                <select
                  value={newRole}
                  onChange={(e) => setNewRole(e.target.value)}
                  className="flex-1 rounded-lg border border-gray-300 px-3 py-2 text-sm"
                >
                  <option value="">Select role...</option>
                  {availableRoles.map((r) => (
                    <option key={r} value={r}>{r}</option>
                  ))}
                </select>
                <button
                  type="button"
                  disabled={!newRole || isAssigning}
                  onClick={() => { onAssignRole(newRole); setNewRole(""); }}
                  className="rounded-lg bg-teal-700 px-4 py-2 text-sm font-semibold text-white hover:bg-teal-800 disabled:opacity-50"
                >
                  {isAssigning ? "..." : "Assign"}
                </button>
              </div>
            </div>
          )}
        </div>

        <div className="mt-6 flex justify-end">
          <button type="button" onClick={onClose}
            className="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50">
            Close
          </button>
        </div>
      </div>
    </div>
  );
}
