"use client";

import { useEffect, useState, useCallback } from "react";
import { adminApi, type UserSummary } from "@/lib/admin-api";
import { PageHeader } from "@/components/ui/page-header";
import { DataTable } from "@/components/ui/data-table";
import { Badge } from "@/components/ui/badge";
import { Input } from "@/components/ui/input";

export default function AdminUsersPage() {
  const [users, setUsers] = useState<UserSummary[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [search, setSearch] = useState("");

  const loadUsers = useCallback(async () => {
    setIsLoading(true);
    try {
      const data = await adminApi.listUsers({
        search: search || undefined,
      });
      setUsers(data);
    } catch {
      // ignore
    } finally {
      setIsLoading(false);
    }
  }, [search]);

  useEffect(() => {
    const timer = setTimeout(() => {
      loadUsers();
    }, 300);
    return () => clearTimeout(timer);
  }, [loadUsers]);

  const handleLock = async (userId: string) => {
    await adminApi.lockUser(userId);
    loadUsers();
  };

  const handleUnlock = async (userId: string) => {
    await adminApi.unlockUser(userId);
    loadUsers();
  };

  return (
    <div className="space-y-6">
      <PageHeader title="Users" description="Manage platform users and roles" />

      <div className="max-w-sm">
        <Input
          placeholder="Search by name or email..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />
      </div>

      <DataTable
        columns={[
          {
            key: "name",
            header: "Name",
            render: (u) => (
              <div>
                <p className="font-medium text-gray-900">
                  {u.firstName} {u.lastName}
                </p>
                <p className="text-xs text-gray-500">{u.email}</p>
              </div>
            ),
          },
          {
            key: "roles",
            header: "Roles",
            render: (u) => (
              <div className="flex flex-wrap gap-1">
                {u.roles.length > 0 ? (
                  u.roles.map((r) => (
                    <Badge key={r} variant="secondary">
                      {r}
                    </Badge>
                  ))
                ) : (
                  <span className="text-xs text-gray-400">No roles</span>
                )}
              </div>
            ),
          },
          {
            key: "emailConfirmed",
            header: "Verified",
            render: (u) => (
              <Badge variant={u.emailConfirmed ? "success" : "warning"}>
                {u.emailConfirmed ? "Yes" : "No"}
              </Badge>
            ),
          },
          {
            key: "isActive",
            header: "Status",
            render: (u) => (
              <Badge variant={u.isActive ? "success" : "danger"}>
                {u.isActive ? "Active" : "Locked"}
              </Badge>
            ),
          },
          {
            key: "actions",
            header: "Actions",
            render: (u) => (
              <button
                onClick={() =>
                  u.isActive ? handleLock(u.id) : handleUnlock(u.id)
                }
                className="text-xs font-medium text-teal-700 hover:text-teal-900"
              >
                {u.isActive ? "Lock" : "Unlock"}
              </button>
            ),
          },
        ]}
        data={users}
        keyExtractor={(u) => u.id}
        isLoading={isLoading}
        emptyMessage="No users found"
      />
    </div>
  );
}
