"use client";

import { useState } from "react";
import { useAuthStore } from "@/lib/auth-store";
import { PageHeader } from "@/components/ui/page-header";
import { Badge } from "@/components/ui/badge";
import {
  useZodForm,
  FormInput,
  SubmitButton,
} from "@/components/ui/form-fields";
import {
  profileSchema,
  type ProfileFormValues,
} from "@/lib/validations";

export default function ProfilePage() {
  const user = useAuthStore((s) => s.user);
  const [isEditing, setIsEditing] = useState(false);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const form = useZodForm(profileSchema, {
    firstName: user?.firstName ?? "",
    lastName: user?.lastName ?? "",
    phone: "",
  });

  if (!user) {
    return (
      <div className="flex items-center justify-center py-20">
        <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
      </div>
    );
  }

  const onSubmit = async (data: ProfileFormValues) => {
    // TODO: Wire to identity API when endpoint available
    console.log("Profile update:", data);
    setSuccessMsg("Profile updated successfully!");
    setIsEditing(false);
    setTimeout(() => setSuccessMsg(null), 3000);
  };

  return (
    <div className="space-y-6">
      <PageHeader title="Profile" description="Your account information" />

      {successMsg && (
        <div className="rounded-lg border border-green-200 bg-green-50 px-4 py-3 text-sm text-green-700">
          {successMsg}
        </div>
      )}

      <div className="mx-auto max-w-2xl rounded-xl border border-gray-200 bg-white shadow-sm">
        {/* Avatar + name */}
        <div className="flex items-center justify-between border-b border-gray-100 p-6">
          <div className="flex items-center gap-4">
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
          <button
            onClick={() => setIsEditing(!isEditing)}
            className="rounded-lg border border-gray-300 px-3 py-1.5 text-sm font-medium text-gray-700 hover:bg-gray-50"
          >
            {isEditing ? "Cancel" : "Edit"}
          </button>
        </div>

        {isEditing ? (
          <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-4 p-6">
            <FormInput form={form} name="firstName" label="First Name" placeholder="Enter your first name" />
            <FormInput form={form} name="lastName" label="Last Name" placeholder="Enter your last name" />
            <FormInput form={form} name="phone" label="Phone" type="tel" placeholder="+92 300 1234567" description="Optional — used for account recovery" />
            <div className="flex justify-end pt-2">
              <SubmitButton isSubmitting={form.formState.isSubmitting} label="Update Profile" loadingLabel="Updating..." />
            </div>
          </form>
        ) : (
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
        )}
      </div>
    </div>
  );
}
