"use client";

import { Suspense } from "react";
import { useSearchParams } from "next/navigation";
import Link from "next/link";
import { useOrder } from "@/hooks/use-payment";

export default function CheckoutSuccessPage() {
  return (
    <Suspense
      fallback={
        <div className="flex min-h-[60vh] items-center justify-center">
          <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
        </div>
      }
    >
      <CheckoutSuccessContent />
    </Suspense>
  );
}

function CheckoutSuccessContent() {
  const searchParams = useSearchParams();
  const orderId = searchParams.get("orderId") ?? "";
  const { data: order, isLoading } = useOrder(orderId);

  if (isLoading) {
    return (
      <div className="flex min-h-[60vh] items-center justify-center">
        <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
      </div>
    );
  }

  const isPaid = order?.status === "Paid";
  const isPending = order?.status === "Pending" || order?.status === "Processing";

  return (
    <div className="mx-auto max-w-lg px-4 py-20 text-center">
      {isPaid ? (
        <>
          <div className="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-green-100">
            <svg className="h-8 w-8 text-green-600" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" d="m4.5 12.75 6 6 9-13.5" />
            </svg>
          </div>
          <h1 className="mt-4 text-2xl font-bold text-gray-900">Payment Successful!</h1>
          <p className="mt-2 text-gray-500">
            Your enrollment is now active. You can start studying immediately.
          </p>
          {order && (
            <div className="mt-6 rounded-lg bg-gray-50 p-4 text-sm text-gray-600">
              <p>Order #{order.orderNumber}</p>
              <p className="mt-1">
                Amount: {order.currency === "PKR" ? "Rs." : "$"}
                {order.finalAmount.toLocaleString()}
              </p>
            </div>
          )}
        </>
      ) : isPending ? (
        <>
          <div className="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-yellow-100">
            <svg className="h-8 w-8 text-yellow-600" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" d="M12 6v6h4.5m4.5 0a9 9 0 1 1-18 0 9 9 0 0 1 18 0Z" />
            </svg>
          </div>
          <h1 className="mt-4 text-2xl font-bold text-gray-900">Payment Pending</h1>
          <p className="mt-2 text-gray-500">
            Your payment is being processed. We&apos;ll notify you once it&apos;s confirmed.
          </p>
        </>
      ) : (
        <>
          <div className="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-red-100">
            <svg className="h-8 w-8 text-red-600" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" d="M6 18 18 6M6 6l12 12" />
            </svg>
          </div>
          <h1 className="mt-4 text-2xl font-bold text-gray-900">Payment Issue</h1>
          <p className="mt-2 text-gray-500">
            {order?.failureReason ?? "There was an issue with your payment. Please try again."}
          </p>
        </>
      )}

      <div className="mt-8 flex justify-center gap-4">
        <Link
          href="/dashboard"
          className="rounded-lg bg-teal-700 px-6 py-2.5 text-sm font-semibold text-white hover:bg-teal-800"
        >
          Go to Dashboard
        </Link>
        <Link
          href="/dashboard/my-courses"
          className="rounded-lg border border-gray-200 px-6 py-2.5 text-sm font-medium text-gray-700 hover:bg-gray-50"
        >
          My Courses
        </Link>
      </div>
    </div>
  );
}
