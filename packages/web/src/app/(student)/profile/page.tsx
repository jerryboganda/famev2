"use client";

import { useAuthStore } from "@/lib/auth-store";
import { PageHeader } from "@/components/ui/page-header";
import { Badge } from "@/components/ui/badge";

export default function ProfilePage() {
  const user = useAuthStore((s) => s.user);

  if (!user) {
    return (
      <div className="flex items-center justify-center py-20">
        <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <PageHeader title="Profile" description="Your account information" />

      <div className="mx-auto max-w-2xl rounded-xl border border-gray-200 bg-white shadow-sm">
        {/* Avatar + name */}
        <div className="flex items-center gap-4 border-b border-gray-100 p-6">
          <div className="flex h-16 w-16 items-center justify-center rounded-full bg-teal-100 text-2xl font-bold text-teal-700">
            {user.firstName?.[0]}
            {user.lastName?.[0]}
          </div>
          <div>
            <h2 className="text-lg font-semibold text-gray-900">
              {user.fullName}
            </h2>
            <p className="text-sm text-gray-500">{user.email}</p>
          </div>
        </div>

        {/* Details */}
        <dl className="divide-y divide-gray-100 p-6">
          <div className="flex items-center justify-between py-3">
            <dt className="text-sm font-medium text-gray-500">First Name</dt>
            <dd className="text-sm text-gray-900">{user.firstName}</dd>
          </div>
          <div className="flex items-center justify-between py-3">
            <dt className="text-sm font-medium text-gray-500">Last Name</dt>
            <dd className="text-sm text-gray-900">{user.lastName}</dd>
          </div>
          <div className="flex items-center justify-between py-3">
            <dt className="text-sm font-medium text-gray-500">Email</dt>
            <dd className="text-sm text-gray-900">{user.email}</dd>
          </div>
          <div className="flex items-center justify-between py-3">
            <dt className="text-sm font-medium text-gray-500">Roles</dt>
            <dd className="flex gap-1">
              {user.roles.length > 0 ? (
                user.roles.map((r) => (
                  <Badge key={r} variant="secondary">
                    {r}
                  </Badge>
                ))
              ) : (
                <span className="text-sm text-gray-400">Student</span>
              )}
            </dd>
          </div>
          <div className="flex items-center justify-between py-3">
            <dt className="text-sm font-medium text-gray-500">Onboarded</dt>
            <dd>
              <Badge variant={user.isOnboarded ? "success" : "warning"}>
                {user.isOnboarded ? "Yes" : "Pending"}
              </Badge>
            </dd>
          </div>
        </dl>
      </div>
    </div>
  );
}
