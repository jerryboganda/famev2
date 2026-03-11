"use client";

import Image from "next/image";
import { useState } from "react";
import { useAuthStore } from "@/lib/auth-store";
import { useUpdateProfile, useChangePassword, useUploadAvatar } from "@/hooks/use-profile";
import { PageHeader } from "@/components/ui/page-header";
import { Badge } from "@/components/ui/badge";
import { FileUploadDropzone } from "@/components/ui/file-upload-dropzone";
import {
  useZodForm,
  FormInput,
  SubmitButton,
} from "@/components/ui/form-fields";
import { z } from "zod";

const profileSchema = z.object({
  firstName: z.string().min(1, "Required").max(100),
  lastName: z.string().min(1, "Required").max(100),
  phoneNumber: z.string().max(20).optional().or(z.literal("")),
  city: z.string().max(100).optional().or(z.literal("")),
  country: z.string().max(100).optional().or(z.literal("")),
  institution: z.string().max(200).optional().or(z.literal("")),
  examTrackPreference: z.string().max(100).optional().or(z.literal("")),
});

const passwordSchema = z
  .object({
    currentPassword: z.string().min(1, "Required"),
    newPassword: z
      .string()
      .min(8, "Minimum 8 characters")
      .regex(/[A-Z]/, "Need an uppercase letter")
      .regex(/[a-z]/, "Need a lowercase letter")
      .regex(/[0-9]/, "Need a digit")
      .regex(/[^a-zA-Z0-9]/, "Need a special character"),
    confirmPassword: z.string().min(1, "Required"),
  })
  .refine((d) => d.newPassword === d.confirmPassword, {
    message: "Passwords do not match",
    path: ["confirmPassword"],
  });

type ProfileFormValues = z.infer<typeof profileSchema>;
type PasswordFormValues = z.infer<typeof passwordSchema>;

export default function ProfilePage() {
  const user = useAuthStore((s) => s.user);
  const [activeTab, setActiveTab] = useState<"profile" | "password" | "account">("profile");
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const updateProfile = useUpdateProfile();
  const changePassword = useChangePassword();
  const uploadAvatar = useUploadAvatar();

  const profileForm = useZodForm(profileSchema, {
    firstName: user?.firstName ?? "",
    lastName: user?.lastName ?? "",
    phoneNumber: "",
    city: "",
    country: "",
    institution: "",
    examTrackPreference: "",
  });

  const passwordForm = useZodForm(passwordSchema, {
    currentPassword: "",
    newPassword: "",
    confirmPassword: "",
  });

  if (!user) {
    return (
      <div className="flex items-center justify-center py-20">
        <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
      </div>
    );
  }

  const showSuccess = (msg: string) => {
    setSuccessMsg(msg);
    setTimeout(() => setSuccessMsg(null), 4000);
  };

  const onProfileSubmit = async (data: ProfileFormValues) => {
    try {
      await updateProfile.mutateAsync({
        firstName: data.firstName,
        lastName: data.lastName,
        phoneNumber: data.phoneNumber || null,
        city: data.city || null,
        country: data.country || null,
        institution: data.institution || null,
        examTrackPreference: data.examTrackPreference || null,
      });
      showSuccess("Profile updated successfully!");
    } catch { /* mutation handles error */ }
  };

  const onPasswordSubmit = async (data: PasswordFormValues) => {
    try {
      await changePassword.mutateAsync({
        currentPassword: data.currentPassword,
        newPassword: data.newPassword,
      });
      passwordForm.reset();
      showSuccess("Password changed successfully!");
    } catch { /* mutation handles error */ }
  };

  const onAvatarSelect = async (file: File) => {
    try {
      await uploadAvatar.mutateAsync(file);
      showSuccess("Avatar updated!");
    } catch { /* mutation handles error */ }
  };

  const tabs = [
    { key: "profile" as const, label: "Profile" },
    { key: "password" as const, label: "Password" },
    { key: "account" as const, label: "Account" },
  ];

  return (
    <div className="space-y-6">
      <PageHeader title="Profile" description="Manage your account settings" />
      {successMsg && (
        <div className="rounded-lg border border-green-200 bg-green-50 px-4 py-3 text-sm text-green-700">
          {successMsg}
        </div>
      )}
      <div className="flex gap-1 rounded-lg bg-gray-100 p-1">
        {tabs.map((tab) => (
          <button
            key={tab.key}
            onClick={() => setActiveTab(tab.key)}
            className={`flex-1 rounded-md px-4 py-2 text-sm font-medium transition-colors ${
              activeTab === tab.key
                ? "bg-white text-gray-900 shadow-sm"
                : "text-gray-600 hover:text-gray-900"
            }`}
          >
            {tab.label}
          </button>
        ))}
      </div>

      {activeTab === "profile" && (
        <div className="mx-auto max-w-2xl space-y-6">
          <div className="rounded-xl border border-gray-200 bg-white p-6 shadow-sm">
            <h3 className="mb-4 text-lg font-semibold text-gray-900">Profile Photo</h3>
            <div className="flex items-start gap-6">
              <div className="relative flex h-20 w-20 shrink-0 items-center justify-center rounded-full bg-teal-100 text-2xl font-bold text-teal-700 overflow-hidden">
                {user.avatarUrl ? (
                  <Image src={user.avatarUrl} alt="Avatar" fill className="object-cover" unoptimized />
                ) : (
                  <>{user.firstName?.[0]}{user.lastName?.[0]}</>
                )}
              </div>
              <FileUploadDropzone
                onFileSelect={onAvatarSelect}
                accept="image/jpeg,image/png,image/webp"
                maxSizeMB={5}
                label=""
                hint="JPEG, PNG, or WebP. Max 5 MB."
                currentPreview={user.avatarUrl}
                disabled={uploadAvatar.isPending}
                className="flex-1"
              />
            </div>
          </div>
          <div className="rounded-xl border border-gray-200 bg-white p-6 shadow-sm">
            <h3 className="mb-4 text-lg font-semibold text-gray-900">Personal Information</h3>
            <form onSubmit={profileForm.handleSubmit(onProfileSubmit)} className="space-y-4">
              <div className="grid gap-4 sm:grid-cols-2">
                <FormInput form={profileForm} name="firstName" label="First Name" />
                <FormInput form={profileForm} name="lastName" label="Last Name" />
              </div>
              <FormInput form={profileForm} name="phoneNumber" label="Phone Number" />
              <div className="grid gap-4 sm:grid-cols-2">
                <FormInput form={profileForm} name="city" label="City" />
                <FormInput form={profileForm} name="country" label="Country" />
              </div>
              <FormInput form={profileForm} name="institution" label="Institution" />
              <FormInput form={profileForm} name="examTrackPreference" label="Exam Track Preference" />
              <div className="flex justify-end pt-2">
                <SubmitButton isSubmitting={updateProfile.isPending} label="Save Changes" loadingLabel="Saving..." />
              </div>
              {updateProfile.error && <p className="text-sm text-red-600">{updateProfile.error.message}</p>}
            </form>
          </div>
          <div className="rounded-xl border border-gray-200 bg-white p-6 shadow-sm">
            <h3 className="mb-4 text-lg font-semibold text-gray-900">Account Details</h3>
            <div className="space-y-3">
              <div className="flex items-center justify-between">
                <span className="text-sm text-gray-500">Email</span>
                <span className="text-sm font-medium">{user.email}</span>
              </div>
              <div className="flex items-center justify-between">
                <span className="text-sm text-gray-500">Roles</span>
                <div className="flex gap-1">{user.roles?.map((r: string) => <Badge key={r} variant="secondary">{r}</Badge>)}</div>
              </div>
            </div>
          </div>
        </div>
      )}

      {activeTab === "password" && (
        <div className="mx-auto max-w-2xl rounded-xl border border-gray-200 bg-white p-6 shadow-sm">
          <h3 className="mb-4 text-lg font-semibold text-gray-900">Change Password</h3>
          <form onSubmit={passwordForm.handleSubmit(onPasswordSubmit)} className="space-y-4">
            <FormInput form={passwordForm} name="currentPassword" label="Current Password" type="password" />
            <FormInput form={passwordForm} name="newPassword" label="New Password" type="password" />
            <FormInput form={passwordForm} name="confirmPassword" label="Confirm New Password" type="password" />
            <div className="rounded-lg bg-gray-50 p-3">
              <p className="text-xs font-medium text-gray-500">Password requirements:</p>
              <ul className="mt-1 space-y-0.5 text-xs text-gray-400">
                <li>At least 8 characters</li>
                <li>One uppercase &amp; one lowercase letter</li>
                <li>One digit and one special character</li>
              </ul>
            </div>
            <div className="flex justify-end pt-2">
              <SubmitButton isSubmitting={changePassword.isPending} label="Change Password" loadingLabel="Changing..." />
            </div>
            {changePassword.error && <p className="text-sm text-red-600">{changePassword.error.message}</p>}
          </form>
        </div>
      )}

      {activeTab === "account" && (
        <div className="mx-auto max-w-2xl space-y-6">
          <div className="rounded-xl border border-gray-200 bg-white p-6 shadow-sm">
            <h3 className="mb-2 text-lg font-semibold text-gray-900">Export Data</h3>
            <p className="mb-4 text-sm text-gray-500">Download a copy of your data including profile and exam history.</p>
            <button className="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50">Request Data Export</button>
          </div>
          <div className="rounded-xl border border-red-200 bg-red-50/50 p-6 shadow-sm">
            <h3 className="mb-2 text-lg font-semibold text-red-900">Danger Zone</h3>
            <p className="mb-4 text-sm text-red-700/70">Deactivating your account will disable login. Contact support to reactivate.</p>
            <button className="rounded-lg border border-red-300 bg-white px-4 py-2 text-sm font-medium text-red-600 hover:bg-red-50">Deactivate Account</button>
          </div>
        </div>
      )}
    </div>
  );
}