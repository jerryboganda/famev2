"use client";

import { useState } from "react";
import { useParams } from "next/navigation";
import Link from "next/link";
import { useTicketDetail, useReplyTicket, useReopenTicket } from "@/hooks/use-tickets";
import { useAuthStore } from "@/lib/auth-store";
import { PageHeader } from "@/components/ui/page-header";

const statusColors: Record<string, string> = {
  Open: "bg-blue-100 text-blue-700",
  InProgress: "bg-yellow-100 text-yellow-700",
  WaitingOnStudent: "bg-orange-100 text-orange-700",
  Resolved: "bg-green-100 text-green-700",
  Closed: "bg-gray-100 text-gray-600",
};

function formatDate(iso: string): string {
  return new Date(iso).toLocaleString(undefined, {
    month: "short",
    day: "numeric",
    hour: "2-digit",
    minute: "2-digit",
  });
}

export default function TicketDetailPage() {
  const { id } = useParams<{ id: string }>();
  const user = useAuthStore((s) => s.user);
  const { data: ticket, isLoading } = useTicketDetail(id);
  const replyMutation = useReplyTicket();
  const reopenMutation = useReopenTicket();
  const [replyText, setReplyText] = useState("");

  const handleReply = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!replyText.trim()) return;
    await replyMutation.mutateAsync({ id, body: replyText.trim() });
    setReplyText("");
  };

  if (isLoading) {
    return (
      <div className="space-y-4">
        <div className="h-8 w-48 animate-pulse rounded bg-gray-100" />
        <div className="h-64 animate-pulse rounded-xl bg-gray-100" />
      </div>
    );
  }

  if (!ticket) {
    return (
      <div className="flex flex-col items-center justify-center py-20">
        <p className="text-gray-500">Ticket not found</p>
        <Link href="/tickets" className="mt-2 text-sm text-teal-600 hover:underline">
          Back to tickets
        </Link>
      </div>
    );
  }

  const isClosed = ticket.status === "Closed" || ticket.status === "Resolved";

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-start justify-between gap-4">
        <div>
          <Link href="/tickets" className="mb-2 inline-flex items-center gap-1 text-sm text-gray-500 hover:text-gray-700">
            <svg className="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={2}>
              <path strokeLinecap="round" strokeLinejoin="round" d="M15 19l-7-7 7-7" />
            </svg>
            Back
          </Link>
          <PageHeader title={ticket.subject} description={`#${ticket.id.slice(0, 8)} · ${ticket.category}`} />
        </div>
        <div className="flex items-center gap-2">
          <span className={`inline-flex items-center rounded-full px-2.5 py-1 text-xs font-medium ${statusColors[ticket.status] ?? "bg-gray-100"}`}>
            {ticket.status.replace(/([A-Z])/g, " $1").trim()}
          </span>
          <span className="rounded bg-gray-100 px-2 py-1 text-xs text-gray-600">{ticket.priority}</span>
        </div>
      </div>

      {/* Conversation */}
      <div className="rounded-xl border border-gray-200 bg-white shadow-sm">
        <div className="divide-y divide-gray-100">
          {ticket.messages.map((msg) => {
            const isOwn = msg.senderId === user?.id;
            return (
              <div key={msg.id} className={`p-4 ${msg.isStaff ? "bg-blue-50/50" : ""}`}>
                <div className="mb-2 flex items-center gap-2">
                  <div className={`flex h-7 w-7 items-center justify-center rounded-full text-xs font-semibold ${
                    msg.isStaff ? "bg-blue-100 text-blue-700" : "bg-teal-100 text-teal-700"
                  }`}>
                    {msg.isStaff ? "S" : (isOwn ? (user?.firstName?.[0] ?? "Y") : "?")}
                  </div>
                  <span className="text-sm font-medium text-gray-900">
                    {msg.isStaff ? "Support Team" : (isOwn ? "You" : "Student")}
                  </span>
                  <span className="text-xs text-gray-400">{formatDate(msg.sentAt)}</span>
                </div>
                <p className="whitespace-pre-wrap text-sm leading-relaxed text-gray-700 pl-9">
                  {msg.body}
                </p>
                {msg.attachmentUrl && (
                  <a
                    href={msg.attachmentUrl}
                    target="_blank"
                    rel="noopener noreferrer"
                    className="mt-2 ml-9 inline-flex items-center gap-1 text-xs text-teal-600 hover:underline"
                  >
                    <svg className="h-3.5 w-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={2}>
                      <path strokeLinecap="round" strokeLinejoin="round" d="M18.375 12.739l-7.693 7.693a4.5 4.5 0 01-6.364-6.364l10.94-10.94A3 3 0 1119.5 7.372L8.552 18.32m.009-.01l-.01.01m5.699-9.941l-7.81 7.81a1.5 1.5 0 002.112 2.13" />
                    </svg>
                    Attachment
                  </a>
                )}
              </div>
            );
          })}
        </div>

        {/* Reply form */}
        {!isClosed ? (
          <form onSubmit={handleReply} className="border-t border-gray-100 p-4">
            <textarea
              value={replyText}
              onChange={(e) => setReplyText(e.target.value)}
              placeholder="Type your reply..."
              rows={3}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm outline-none transition-colors focus:border-teal-500 focus:ring-2 focus:ring-teal-500/20"
            />
            <div className="mt-2 flex justify-end">
              <button
                type="submit"
                disabled={replyMutation.isPending || !replyText.trim()}
                className="rounded-lg bg-teal-600 px-4 py-2 text-sm font-medium text-white transition-colors hover:bg-teal-700 disabled:opacity-50"
              >
                {replyMutation.isPending ? "Sending..." : "Send Reply"}
              </button>
            </div>
          </form>
        ) : (
          <div className="border-t border-gray-100 p-4 text-center">
            <p className="mb-2 text-sm text-gray-500">This ticket is {ticket.status.toLowerCase()}</p>
            {ticket.status === "Resolved" && (
              <button
                onClick={() => reopenMutation.mutate(id)}
                disabled={reopenMutation.isPending}
                className="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 transition-colors hover:bg-gray-50 disabled:opacity-50"
              >
                {reopenMutation.isPending ? "Reopening..." : "Reopen Ticket"}
              </button>
            )}
          </div>
        )}
      </div>
    </div>
  );
}
