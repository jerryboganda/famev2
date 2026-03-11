"use client";

import { useState, useEffect, Suspense } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import { useQuery } from "@tanstack/react-query";
import { enrollmentApi, type SubscriptionPlan } from "@/lib/enrollment-api";
import { useCreateOrder, useInitiatePayment, useValidateCoupon } from "@/hooks/use-payment";
import type { PaymentGateway } from "@/lib/payment-api";

const gateways: { id: PaymentGateway; name: string; description: string; icon: string }[] = [
  { id: "Stripe", name: "Credit / Debit Card", description: "Visa, Mastercard, etc.", icon: "💳" },
  { id: "JazzCash", name: "JazzCash", description: "Mobile wallet or MPIN", icon: "📱" },
  { id: "Easypaisa", name: "Easypaisa", description: "Mobile wallet payment", icon: "📱" },
  { id: "BankTransfer", name: "Bank Transfer", description: "Manual bank deposit", icon: "🏦" },
];

export default function CheckoutPage() {
  return (
    <Suspense
      fallback={
        <div className="flex min-h-[60vh] items-center justify-center">
          <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
        </div>
      }
    >
      <CheckoutContent />
    </Suspense>
  );
}

function CheckoutContent() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const planId = searchParams.get("planId") ?? "";
  const currencyParam = searchParams.get("currency") ?? "PKR";

  const [selectedGateway, setSelectedGateway] = useState<PaymentGateway>("Stripe");
  const [couponCode, setCouponCode] = useState("");
  const [appliedCoupon, setAppliedCoupon] = useState<{ code: string; discountAmount: number; finalAmount: number } | null>(null);

  const { data: plan, isLoading: planLoading } = useQuery<SubscriptionPlan>({
    queryKey: ["plan", planId],
    queryFn: () => enrollmentApi.getPlan(planId),
    enabled: !!planId,
  });

  const createOrder = useCreateOrder();
  const initiatePayment = useInitiatePayment();
  const validateCoupon = useValidateCoupon();

  // Redirect if no planId
  useEffect(() => {
    if (!planId) router.replace("/pricing");
  }, [planId, router]);

  const handleApplyCoupon = () => {
    if (!couponCode.trim() || !plan) return;
    const amount = currencyParam === "USD" ? (plan.priceUsd ?? plan.pricePkr) : plan.pricePkr;
    validateCoupon.mutate(
      { code: couponCode.trim(), originalAmount: amount },
      {
        onSuccess: (result) => {
          if (result.isValid) {
            setAppliedCoupon({
              code: result.code ?? couponCode,
              discountAmount: result.discountAmount,
              finalAmount: result.finalAmount,
            });
          }
        },
      }
    );
  };

  const handleCheckout = async () => {
    if (!plan) return;

    // Step 1: Create order
    const order = await createOrder.mutateAsync({
      planId: plan.id,
      gateway: selectedGateway,
      currency: currencyParam,
      couponCode: appliedCoupon?.code,
    });

    // Step 2: Initiate payment
    const payment = await initiatePayment.mutateAsync({
      orderId: order.id,
      returnUrl: `${window.location.origin}/checkout/success?orderId=${order.id}`,
    });

    // Step 3: Redirect to gateway or show instructions
    if (payment.redirectUrl) {
      window.location.href = payment.redirectUrl;
    } else {
      // For bank transfer or successful direct payment
      router.push(`/checkout/success?orderId=${order.id}`);
    }
  };

  if (planLoading || !plan) {
    return (
      <div className="flex min-h-[60vh] items-center justify-center">
        <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
      </div>
    );
  }

  const basePrice = currencyParam === "USD" ? (plan.priceUsd ?? plan.pricePkr) : plan.pricePkr;
  const symbol = currencyParam === "PKR" ? "Rs." : "$";
  const finalPrice = appliedCoupon ? appliedCoupon.finalAmount : basePrice;
  const isProcessing = createOrder.isPending || initiatePayment.isPending;

  return (
    <div className="mx-auto max-w-3xl px-4 py-12">
      <h1 className="text-2xl font-bold text-gray-900">Checkout</h1>
      <p className="mt-1 text-gray-500">Complete your enrollment</p>

      <div className="mt-8 grid gap-8 lg:grid-cols-5">
        {/* Left: form */}
        <div className="lg:col-span-3 space-y-6">
          {/* Plan summary */}
          <div className="rounded-xl border border-gray-200 bg-white p-5">
            <h2 className="font-semibold text-gray-900">{plan.name}</h2>
            {plan.description && (
              <p className="mt-1 text-sm text-gray-500">{plan.description}</p>
            )}
            <p className="mt-2 text-sm text-gray-400">
              {plan.durationDays} days · {plan.isAllAccess ? "All-access" : "Single track"}
            </p>
          </div>

          {/* Payment gateway */}
          <div>
            <h3 className="mb-3 text-sm font-semibold text-gray-700">Payment Method</h3>
            <div className="grid gap-3 sm:grid-cols-2">
              {gateways.map((gw) => (
                <button
                  key={gw.id}
                  type="button"
                  onClick={() => setSelectedGateway(gw.id)}
                  className={`flex items-center gap-3 rounded-lg border p-3 text-left transition ${
                    selectedGateway === gw.id
                      ? "border-teal-300 bg-teal-50 ring-2 ring-teal-200"
                      : "border-gray-200 bg-white hover:border-gray-300"
                  }`}
                >
                  <span className="text-2xl">{gw.icon}</span>
                  <div>
                    <div className="text-sm font-medium text-gray-900">{gw.name}</div>
                    <div className="text-xs text-gray-400">{gw.description}</div>
                  </div>
                </button>
              ))}
            </div>
          </div>

          {/* Coupon */}
          <div>
            <h3 className="mb-3 text-sm font-semibold text-gray-700">Coupon Code</h3>
            <div className="flex gap-2">
              <input
                type="text"
                value={couponCode}
                onChange={(e) => setCouponCode(e.target.value.toUpperCase())}
                placeholder="Enter coupon code"
                className="flex-1 rounded-lg border border-gray-200 px-3 py-2 text-sm focus:border-teal-500 focus:outline-none focus:ring-1 focus:ring-teal-500"
              />
              <button
                type="button"
                onClick={handleApplyCoupon}
                disabled={validateCoupon.isPending || !couponCode.trim()}
                className="rounded-lg bg-gray-100 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-200 disabled:opacity-50"
              >
                {validateCoupon.isPending ? "Checking..." : "Apply"}
              </button>
            </div>
            {validateCoupon.isSuccess && !validateCoupon.data.isValid && (
              <p className="mt-1 text-xs text-red-500">{validateCoupon.data.message ?? "Invalid coupon"}</p>
            )}
            {appliedCoupon && (
              <div className="mt-2 flex items-center gap-2 rounded-lg bg-green-50 px-3 py-2 text-sm text-green-700">
                <span>✓ Coupon &ldquo;{appliedCoupon.code}&rdquo; applied!</span>
                <button
                  type="button"
                  onClick={() => {
                    setAppliedCoupon(null);
                    setCouponCode("");
                  }}
                  className="ml-auto text-xs text-green-600 hover:underline"
                >
                  Remove
                </button>
              </div>
            )}
          </div>
        </div>

        {/* Right: order summary */}
        <div className="lg:col-span-2">
          <div className="sticky top-8 rounded-xl border border-gray-200 bg-white p-5">
            <h3 className="font-semibold text-gray-900">Order Summary</h3>
            <div className="mt-4 space-y-2 text-sm">
              <div className="flex justify-between">
                <span className="text-gray-500">Subtotal</span>
                <span className="text-gray-900">
                  {symbol}
                  {basePrice.toLocaleString()}
                </span>
              </div>
              {appliedCoupon && (
                <div className="flex justify-between text-green-600">
                  <span>Discount</span>
                  <span>
                    -{symbol}
                    {appliedCoupon.discountAmount.toLocaleString()}
                  </span>
                </div>
              )}
              <div className="border-t border-gray-100 pt-2">
                <div className="flex justify-between text-base font-semibold">
                  <span className="text-gray-900">Total</span>
                  <span className="text-gray-900">
                    {symbol}
                    {finalPrice.toLocaleString()}
                  </span>
                </div>
              </div>
            </div>

            <button
              type="button"
              onClick={handleCheckout}
              disabled={isProcessing}
              className="mt-6 w-full rounded-lg bg-teal-700 px-4 py-3 text-sm font-semibold text-white hover:bg-teal-800 disabled:cursor-not-allowed disabled:opacity-50"
            >
              {isProcessing ? (
                <span className="flex items-center justify-center gap-2">
                  <span className="h-4 w-4 animate-spin rounded-full border-2 border-white/30 border-t-white" />
                  Processing...
                </span>
              ) : (
                `Pay ${symbol}${finalPrice.toLocaleString()}`
              )}
            </button>

            {(createOrder.error || initiatePayment.error) && (
              <p className="mt-3 text-xs text-red-500">
                {createOrder.error?.message || initiatePayment.error?.message}
              </p>
            )}

            <p className="mt-4 text-center text-xs text-gray-400">
              Secure payment. Your data is encrypted.
            </p>
          </div>
        </div>
      </div>
    </div>
  );
}
