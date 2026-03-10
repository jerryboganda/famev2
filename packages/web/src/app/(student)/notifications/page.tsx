"use client";

import { useState } from "react";
import {
  useNotifications,
  useMarkRead,
  useMarkAllRead,
  useDeleteNotification,
} from "@/hooks/use-notifications";
import type { NotificationDto } from "@/lib/notification-api";

const typeColors: Record<string, string> = {
  Info: "bg-blue-100 text-blue-700",
  Success: "bg-green-100 text-green-700",
  Warning: "bg-amber-100 text-amber-700",
  Alert: "bg-red-100 text-red-700",
  Enrollment: "bg-purple-100 text-purple-700",
  Payment: "bg-emerald-100 text-emerald-700",
  ExamResult: "bg-indigo-100 text-indigo-700",
  Announcement: "bg-teal-100 text-teal-700",
};

function timeAgo(dateStr: string): string {
  const now = Date.now();
  const then = new Date(dateStr).getTime();
  const diffSec = Math.round((now - then) / 1000);
  if (diffSec < 60) return "just now";
  if (diffSec < 3600) return `${Math.floor(diffSec / 60)}m ago`;
  if (diffSec < 86400) return `${Math.floor(diffSec / 3600)}h ago`;
  const days = Math.floor(diffSec / 86400);
  if (days < 30) return `${days}d ago`;
  return new Date(dateStr).toLocaleDateString();
}

export default function NotificationsPage() {
  const [filter, setFilter] = useState<"all" | "unread">("all");
  const { data: notifications = [], isLoading } = useNotifications(
    filter === "unread"
  );
  const markRead = useMarkRead();
  const markAllRead = useMarkAllRead();
  const deleteNotification = useDeleteNotification();

  const handleClick = (n: NotificationDto) => {
    if (!n.isRead) markRead.mutate(n.id);
    if (n.actionUrl) window.location.href = n.actionUrl;
  };

  const unreadCount = notifications.filter((n) => !n.isRead).length;

  return (
    <div className="mx-auto max-w-3xl space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Notifications</h1>
          <p className="text-sm text-gray-500">
            {unreadCount > 0
              ? `${unreadCount} unread notification${unreadCount > 1 ? "s" : ""}`
              : "All caught up!"}
          </p>
        </div>
        <div className="flex items-center gap-3">
          {unreadCount > 0 && (
            <button
              onClick={() => markAllRead.mutate()}
              className="rounded-lg border border-gray-200 px-3 py-1.5 text-sm font-medium text-gray-700 hover:bg-gray-50 transition-colors"
            >
              Mark all read
            </button>
          )}
        </div>
      </div>

      {/* Filter tabs */}
      <div className="flex gap-1 rounded-lg bg-gray-100 p-1">
        {(["all", "unread"] as const).map((f) => (
          <button
            key={f}
            onClick={() => setFilter(f)}
            className={`flex-1 rounded-md px-3 py-1.5 text-sm font-medium transition-colors ${
              filter === f
                ? "bg-white text-gray-900 shadow-sm"
                : "text-gray-500 hover:text-gray-700"
            }`}
          >
            {f === "all" ? "All" : "Unread"}
          </button>
        ))}
      </div>

      {/* Notification list */}
      {isLoading ? (
        <div className="space-y-3">
          {[1, 2, 3].map((i) => (
            <div
              key={i}
              className="h-20 animate-pulse rounded-xl bg-gray-100"
            />
          ))}
        </div>
      ) : notifications.length === 0 ? (
        <div className="py-16 text-center">
          <div className="mx-auto mb-4 flex h-12 w-12 items-center justify-center rounded-full bg-gray-100">
            <BellOffIcon className="h-6 w-6 text-gray-400" />
          </div>
          <p className="text-sm text-gray-500">
            {filter === "unread"
              ? "No unread notifications"
              : "No notifications yet"}
          </p>
        </div>
      ) : (
        <div className="space-y-2">
          {notifications.map((n) => (
            <div
              key={n.id}
              className={`group relative rounded-xl border transition-colors ${
                !n.isRead
                  ? "border-teal-200 bg-teal-50/50"
                  : "border-gray-200 bg-white hover:bg-gray-50"
              }`}
            >
              <button
                onClick={() => handleClick(n)}
                className="flex w-full items-start gap-4 p-4 text-left"
              >
                {/* Unread indicator */}
                <div className="mt-1 shrink-0">
                  {!n.isRead ? (
                    <div className="h-2.5 w-2.5 rounded-full bg-teal-500" />
                  ) : (
                    <div className="h-2.5 w-2.5 rounded-full bg-gray-200" />
                  )}
                </div>

                <div className="flex-1 min-w-0">
                  <div className="flex items-center gap-2 mb-1">
                    <span
                      className={`inline-flex rounded-md px-2 py-0.5 text-xs font-medium ${
                        typeColors[n.type] ?? "bg-gray-100 text-gray-600"
                      }`}
                    >
                      {n.type}
                    </span>
                    <span className="text-xs text-gray-400">
                      {timeAgo(n.createdAt)}
                    </span>
                  </div>
                  <h3 className="text-sm font-semibold text-gray-900">
                    {n.title}
                  </h3>
                  <p className="mt-0.5 text-sm text-gray-600 line-clamp-2">
                    {n.message}
                  </p>
                </div>
              </button>

              {/* Delete button */}
              <button
                onClick={() => deleteNotification.mutate(n.id)}
                className="absolute right-3 top-3 rounded-lg p-1 text-gray-300 opacity-0 transition-opacity hover:bg-gray-100 hover:text-gray-500 group-hover:opacity-100"
                title="Delete notification"
              >
                <XIcon className="h-4 w-4" />
              </button>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

function BellOffIcon({ className }: { className?: string }) {
  return (
    <svg className={className} fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={1.5}>
      <path strokeLinecap="round" strokeLinejoin="round" d="M9.143 17.082a24.248 24.248 0 003.714 0m5.143 0a23.848 23.848 0 005.454-1.31A8.967 8.967 0 0118 9.75v-.7V9A6 6 0 006 9v.75a8.967 8.967 0 01-2.312 6.022c1.733.64 3.56 1.085 5.455 1.31" />
    </svg>
  );
}

function XIcon({ className }: { className?: string }) {
  return (
    <svg className={className} fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={1.5}>
      <path strokeLinecap="round" strokeLinejoin="round" d="M6 18L18 6M6 6l12 12" />
    </svg>
  );
}
