"use client";

import { useEffect, useState } from "react";
import {
  ambassadorApi,
  type ReferralCode,
  type Commission,
} from "@/lib/ambassador-api";
import { PageHeader } from "@/components/ui/page-header";
import { StatCard } from "@/components/ui/stat-card";
import { DataTable } from "@/components/ui/data-table";
import { Badge } from "@/components/ui/badge";
import { EmptyState } from "@/components/ui/empty-state";

export default function AmbassadorDashboardPage() {
  const [codes, setCodes] = useState<ReferralCode[]>([]);
  const [commissions, setCommissions] = useState<Commission[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    Promise.allSettled([
      ambassadorApi.listMyCodes(),
      ambassadorApi.listMyCommissions(),
    ]).then(([codesResult, commissionsResult]) => {
      if (codesResult.status === "fulfilled") setCodes(codesResult.value);
      if (commissionsResult.status === "fulfilled")
        setCommissions(commissionsResult.value);
      setIsLoading(false);
    });
  }, []);

  if (isLoading) {
    return (
      <div className="flex items-center justify-center py-20">
        <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
      </div>
    );
  }

  const totalClicks = codes.reduce((sum, c) => sum + c.totalClicks, 0);
  const totalConversions = codes.reduce(
    (sum, c) => sum + c.totalConversions,
    0
  );
  const totalEarnings = commissions
    .filter((c) => c.status === "Paid")
    .reduce((sum, c) => sum + c.amount, 0);
  const pendingEarnings = commissions
    .filter((c) => c.status === "Pending" || c.status === "Approved")
    .reduce((sum, c) => sum + c.amount, 0);

  return (
    <div className="space-y-6">
      <PageHeader
        title="Ambassador Dashboard"
        description="Track your referral performance and earnings"
      />

      {/* Stats */}
      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <StatCard label="Referral Codes" value={codes.length} />
        <StatCard label="Total Clicks" value={totalClicks} />
        <StatCard label="Conversions" value={totalConversions} />
        <StatCard
          label="Total Earned"
          value={`$${totalEarnings.toFixed(2)}`}
        />
      </div>

      {pendingEarnings > 0 && (
        <div className="rounded-lg border border-amber-200 bg-amber-50 p-4 text-sm text-amber-700">
          You have <strong>${pendingEarnings.toFixed(2)}</strong> in pending
          commissions.
        </div>
      )}

      {/* Referral Codes Table */}
      <div>
        <h2 className="mb-3 text-lg font-semibold text-gray-900">
          My Referral Codes
        </h2>
        {codes.length === 0 ? (
          <EmptyState
            title="No referral codes yet"
            description="Contact admin to get your ambassador referral code."
          />
        ) : (
          <DataTable
            columns={[
              {
                key: "code",
                header: "Code",
                render: (c) => (
                  <span className="font-mono font-semibold text-teal-700">
                    {c.code}
                  </span>
                ),
              },
              {
                key: "status",
                header: "Status",
                render: (c) => (
                  <Badge
                    variant={
                      c.status === "Active"
                        ? "success"
                        : c.status === "Disabled"
                          ? "danger"
                          : "warning"
                    }
                  >
                    {c.status}
                  </Badge>
                ),
              },
              {
                key: "commissionPercentage",
                header: "Commission",
                render: (c) => `${c.commissionPercentage}%`,
              },
              {
                key: "discountPercentage",
                header: "Discount",
                render: (c) => `${c.discountPercentage}%`,
              },
              {
                key: "totalClicks",
                header: "Clicks",
              },
              {
                key: "totalConversions",
                header: "Conversions",
              },
            ]}
            data={codes}
            keyExtractor={(c) => c.id}
          />
        )}
      </div>

      {/* Recent Commissions */}
      <div>
        <h2 className="mb-3 text-lg font-semibold text-gray-900">
          Recent Commissions
        </h2>
        {commissions.length === 0 ? (
          <EmptyState
            title="No commissions yet"
            description="Commissions will appear here when your referrals convert."
          />
        ) : (
          <DataTable
            columns={[
              {
                key: "amount",
                header: "Amount",
                render: (c) => (
                  <span className="font-semibold">
                    ${c.amount.toFixed(2)} {c.currency}
                  </span>
                ),
              },
              {
                key: "status",
                header: "Status",
                render: (c) => (
                  <Badge
                    variant={
                      c.status === "Paid"
                        ? "success"
                        : c.status === "Approved"
                          ? "default"
                          : c.status === "Cancelled"
                            ? "danger"
                            : "warning"
                    }
                  >
                    {c.status}
                  </Badge>
                ),
              },
              {
                key: "paidAt",
                header: "Paid At",
                render: (c) =>
                  c.paidAt
                    ? new Date(c.paidAt).toLocaleDateString()
                    : "—",
              },
              {
                key: "createdAt",
                header: "Created",
                render: (c) =>
                  new Date(c.createdAt).toLocaleDateString(),
              },
            ]}
            data={commissions}
            keyExtractor={(c) => c.id}
          />
        )}
      </div>
    </div>
  );
}
