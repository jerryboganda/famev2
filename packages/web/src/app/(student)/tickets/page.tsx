"use client";

import Link from "next/link";
import { useMyTickets } from "@/hooks/use-tickets";
import { PageHeader } from "@/components/ui/page-header";

const statusColors: Record<string, string> = {
  Open: "bg-blue-100 text-blue-700",
  InProgress: "bg-yellow-100 text-yellow-700",
  WaitingOnStudent: "bg-orange-100 text-orange-700",
  Resolved: "bg-green-100 text-green-700",
  Closed: "bg-gray-100 text-gray-600",
};

const priorityColors: Record<string, string> = {
  Low: "text-gray-500",
  Normal: "text-blue-600",
  High: "text-orange-600",
  Urgent: "text-red-600 font-semibold",
};

function formatTime(iso: string): string {
  const d = new Date(iso);
  const now = Date.now();
  const diff = now - d.getTime();
  if (diff < 3600000) return `${Math.floor(diff / 60000)}m ago`;
  if (diff < 86400000) return `${Math.floor(diff / 3600000)}h ago`;
  if (diff < 604800000) return `${Math.floor(diff / 86400000)}d ago`;
  return d.toLocaleDateString();
}

export default function TicketsPage() {
  const { data: tickets, isLoading } = useMyTickets();

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <PageHeader title="Support Tickets" description="Get help with your account or courses" />
        <Link
          href="/tickets/new"
          className="rounded-lg bg-teal-600 px-4 py-2 text-sm font-medium text-white transition-colors hover:bg-teal-700"
        >
          New Ticket
        </Link>
      </div>

      {isLoading ? (
        <div className="space-y-3">
          {[...Array(4)].map((_, i) => (
            <div key={i} className="h-20 animate-pulse rounded-xl bg-gray-100" />
          ))}
        </div>
      ) : !tickets?.length ? (
        <div className="flex flex-col items-center justify-center rounded-xl border border-gray-200 bg-white py-16 text-center">
          <svg className="mb-3 h-12 w-12 text-gray-300" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={1.5}>
            <path strokeLinecap="round" strokeLinejoin="round" d="M20.25 8.511c.884.284 1.5 1.128 1.5 2.097v4.286c0 1.136-.847 2.1-1.98 2.193-.34.027-.68.052-1.02.072v3.091l-3-3c-1.354 0-2.694-.055-4.02-.163a2.115 2.115 0 01-.825-.242m9.345-8.334a2.126 2.126 0 00-.476-.095 48.64 48.64 0 00-8.048 0c-1.131.094-1.976 1.057-1.976 2.192v4.286c0 .837.46 1.58 1.155 1.951m9.345-8.334V6.637c0-1.621-1.152-3.026-2.76-3.235A48.455 48.455 0 0011.25 3c-2.115 0-4.198.137-6.24.402-1.608.209-2.76 1.614-2.76 3.235v6.226c0 1.621 1.152 3.026 2.76 3.235.577.075 1.157.14 1.74.194V21l4.155-4.155" />
          </svg>
          <p className="text-sm font-medium text-gray-900">No tickets yet</p>
          <p className="mt-1 text-sm text-gray-500">Create a ticket to get support</p>
        </div>
      ) : (
        <div className="space-y-3">
          {tickets.map((ticket) => (
            <Link
              key={ticket.id}
              href={`/tickets/${ticket.id}`}
              className="block rounded-xl border border-gray-200 bg-white p-4 transition-colors hover:border-teal-200 hover:bg-teal-50/30"
            >
              <div className="flex items-start justify-between gap-4">
                <div className="min-w-0 flex-1">
                  <div className="flex items-center gap-2">
                    <h3 className="truncate text-sm font-semibold text-gray-900">
                      {ticket.subject}
                    </h3>
                    <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${statusColors[ticket.status] ?? "bg-gray-100 text-gray-600"}`}>
                      {ticket.status.replace(/([A-Z])/g, " $1").trim()}
                    </span>
                  </div>
                  <div className="mt-1 flex items-center gap-3 text-xs text-gray-500">
                    <span className="rounded bg-gray-100 px-1.5 py-0.5">{ticket.category}</span>
                    <span className={priorityColors[ticket.priority] ?? "text-gray-500"}>{ticket.priority}</span>
                    <span>{ticket.messageCount} message{ticket.messageCount !== 1 ? "s" : ""}</span>
                  </div>
                </div>
                <span className="shrink-0 text-xs text-gray-400">{formatTime(ticket.createdAt)}</span>
              </div>
            </Link>
          ))}
        </div>
      )}
    </div>
  );
}
