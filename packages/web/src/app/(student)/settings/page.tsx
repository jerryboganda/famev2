"use client";

import { useState } from "react";
import { useMutation } from "@tanstack/react-query";
import { profileApi } from "@/lib/profile-api";
import { useAuthStore } from "@/lib/auth-store";

type Tab = "notifications" | "preferences" | "data";

export default function SettingsPage() {
  const user = useAuthStore((s) => s.user);
  const [tab, setTab] = useState<Tab>("notifications");

  // ── Notification prefs (local state, no backend yet) ──
  const [emailDigest, setEmailDigest] = useState(true);
  const [pushEnabled, setPushEnabled] = useState(true);
  const [enrollmentAlerts, setEnrollmentAlerts] = useState(true);
  const [examReminders, setExamReminders] = useState(true);

  // ── Display prefs ──
  const [theme, setTheme] = useState<"light" | "dark" | "system">("light");
  const [compactMode, setCompactMode] = useState(false);

  const saveNotifications = useMutation({
    mutationFn: async () => {
      // Notification preferences endpoint not yet built — persist locally
      localStorage.setItem(
        "fame_notification_prefs",
        JSON.stringify({ emailDigest, pushEnabled, enrollmentAlerts, examReminders })
      );
    },
  });

  const savePreferences = useMutation({
    mutationFn: async () => {
      localStorage.setItem(
        "fame_display_prefs",
        JSON.stringify({ theme, compactMode })
      );
    },
  });

  const exportData = useMutation({
    mutationFn: async () => {
      // Placeholder — would call an export endpoint
      const blob = new Blob(
        [JSON.stringify({ email: user?.email, exportedAt: new Date().toISOString() }, null, 2)],
        { type: "application/json" }
      );
      const url = URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "fame-data-export.json";
      a.click();
      URL.revokeObjectURL(url);
    },
  });

  const tabs: { id: Tab; label: string }[] = [
    { id: "notifications", label: "Notifications" },
    { id: "preferences", label: "Preferences" },
    { id: "data", label: "Data & Privacy" },
  ];

  return (
    <div className="mx-auto max-w-3xl space-y-6 px-4 py-8">
      <div>
        <h1 className="text-2xl font-bold text-gray-900">Settings</h1>
        <p className="mt-1 text-sm text-gray-500">
          Manage your notification preferences, display settings, and data.
        </p>
      </div>

      {/* Tabs */}
      <div className="flex gap-1 rounded-lg bg-gray-100 p-1">
        {tabs.map((t) => (
          <button
            key={t.id}
            type="button"
            onClick={() => setTab(t.id)}
            className={`flex-1 rounded-md px-4 py-2 text-sm font-medium transition ${
              tab === t.id
                ? "bg-white text-gray-900 shadow-sm"
                : "text-gray-500 hover:text-gray-700"
            }`}
          >
            {t.label}
          </button>
        ))}
      </div>

      {/* ─── Notifications ─── */}
      {tab === "notifications" && (
        <div className="rounded-xl border border-gray-200 bg-white p-6">
          <h2 className="text-lg font-semibold text-gray-900">Notification Settings</h2>
          <p className="mt-1 text-sm text-gray-500">Choose what you want to be notified about.</p>

          <div className="mt-6 space-y-4">
            <Toggle
              label="Email Digest"
              description="Receive a weekly summary of your learning progress"
              checked={emailDigest}
              onChange={setEmailDigest}
            />
            <Toggle
              label="Push Notifications"
              description="Get browser push notifications for important updates"
              checked={pushEnabled}
              onChange={setPushEnabled}
            />
            <Toggle
              label="Enrollment Alerts"
              description="Notify when subscription is about to expire"
              checked={enrollmentAlerts}
              onChange={setEnrollmentAlerts}
            />
            <Toggle
              label="Exam Reminders"
              description="Remind you about upcoming mock tests and deadlines"
              checked={examReminders}
              onChange={setExamReminders}
            />
          </div>

          <div className="mt-6 flex justify-end">
            <button
              type="button"
              onClick={() => saveNotifications.mutate()}
              disabled={saveNotifications.isPending}
              className="rounded-lg bg-teal-700 px-5 py-2 text-sm font-semibold text-white hover:bg-teal-800 disabled:opacity-50"
            >
              {saveNotifications.isPending ? "Saving..." : "Save Preferences"}
            </button>
          </div>
          {saveNotifications.isSuccess && (
            <p className="mt-2 text-right text-xs text-green-600">Preferences saved!</p>
          )}
        </div>
      )}

      {/* ─── Preferences ─── */}
      {tab === "preferences" && (
        <div className="rounded-xl border border-gray-200 bg-white p-6">
          <h2 className="text-lg font-semibold text-gray-900">Display Preferences</h2>

          <div className="mt-6 space-y-5">
            <div>
              <label className="block text-sm font-medium text-gray-700">Theme</label>
              <div className="mt-2 flex gap-3">
                {(["light", "dark", "system"] as const).map((opt) => (
                  <button
                    key={opt}
                    type="button"
                    onClick={() => setTheme(opt)}
                    className={`rounded-lg border px-4 py-2 text-sm capitalize ${
                      theme === opt
                        ? "border-teal-300 bg-teal-50 text-teal-700"
                        : "border-gray-200 text-gray-600 hover:bg-gray-50"
                    }`}
                  >
                    {opt}
                  </button>
                ))}
              </div>
            </div>

            <Toggle
              label="Compact Mode"
              description="Reduce spacing and show more content on screen"
              checked={compactMode}
              onChange={setCompactMode}
            />
          </div>

          <div className="mt-6 flex justify-end">
            <button
              type="button"
              onClick={() => savePreferences.mutate()}
              disabled={savePreferences.isPending}
              className="rounded-lg bg-teal-700 px-5 py-2 text-sm font-semibold text-white hover:bg-teal-800 disabled:opacity-50"
            >
              {savePreferences.isPending ? "Saving..." : "Save Preferences"}
            </button>
          </div>
          {savePreferences.isSuccess && (
            <p className="mt-2 text-right text-xs text-green-600">Preferences saved!</p>
          )}
        </div>
      )}

      {/* ─── Data & Privacy ─── */}
      {tab === "data" && (
        <div className="space-y-4">
          <div className="rounded-xl border border-gray-200 bg-white p-6">
            <h2 className="text-lg font-semibold text-gray-900">Export Your Data</h2>
            <p className="mt-1 text-sm text-gray-500">
              Download a copy of your account data including progress, enrollments, and profile info.
            </p>
            <button
              type="button"
              onClick={() => exportData.mutate()}
              disabled={exportData.isPending}
              className="mt-4 rounded-lg border border-gray-300 px-5 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50 disabled:opacity-50"
            >
              {exportData.isPending ? "Preparing..." : "Export Data"}
            </button>
          </div>

          <div className="rounded-xl border border-red-100 bg-white p-6">
            <h2 className="text-lg font-semibold text-red-700">Danger Zone</h2>
            <p className="mt-1 text-sm text-gray-500">
              Deactivating your account will revoke access to all courses and subscriptions. This action can be reversed by contacting support.
            </p>
            <button
              type="button"
              onClick={() => {
                if (
                  window.confirm(
                    "Are you sure you want to deactivate your account? You will lose access immediately."
                  )
                ) {
                  profileApi.deactivateAccount();
                }
              }}
              className="mt-4 rounded-lg border border-red-200 px-5 py-2 text-sm font-medium text-red-600 hover:bg-red-50"
            >
              Deactivate Account
            </button>
          </div>
        </div>
      )}
    </div>
  );
}

// ─── Toggle Switch Component ─────────────────────────────

function Toggle({
  label,
  description,
  checked,
  onChange,
}: {
  label: string;
  description: string;
  checked: boolean;
  onChange: (v: boolean) => void;
}) {
  return (
    <div className="flex items-center justify-between">
      <div>
        <div className="text-sm font-medium text-gray-900">{label}</div>
        <div className="text-xs text-gray-500">{description}</div>
      </div>
      <button
        type="button"
        role="switch"
        aria-checked={checked}
        onClick={() => onChange(!checked)}
        className={`relative inline-flex h-6 w-11 items-center rounded-full transition ${
          checked ? "bg-teal-600" : "bg-gray-300"
        }`}
      >
        <span
          className={`inline-block h-4 w-4 rounded-full bg-white transition ${
            checked ? "translate-x-6" : "translate-x-1"
          }`}
        />
      </button>
    </div>
  );
}
