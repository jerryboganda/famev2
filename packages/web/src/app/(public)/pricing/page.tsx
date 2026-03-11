"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { usePlans } from "@/hooks/use-enrollment";
import type { SubscriptionPlan, PlanFeatures } from "@/lib/enrollment-api";

// ——— Pricing Page ——————————————————————————————————————

export default function PricingPage() {
  const router = useRouter();
  const { data: plans = [], isLoading } = usePlans();
  const [billingCurrency, setBillingCurrency] = useState<"PKR" | "USD">("PKR");

  const activePlans = plans
    .filter((p) => p.isActive)
    .sort((a, b) => a.sortOrder - b.sortOrder);

  const handleSelectPlan = (plan: SubscriptionPlan) => {
    router.push(`/checkout?planId=${plan.id}&currency=${billingCurrency}`);
  };

  if (isLoading) {
    return (
      <div className="flex min-h-[60vh] items-center justify-center">
        <div className="h-8 w-8 animate-spin rounded-full border-4 border-teal-200 border-t-teal-700" />
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-5xl px-4 py-12">
      {/* Header */}
      <div className="text-center">
        <h1 className="text-3xl font-bold text-gray-900 sm:text-4xl">
          Choose Your Study Plan
        </h1>
        <p className="mt-3 text-lg text-gray-600">
          Get unlimited access to courses, practice exams, and study materials
        </p>

        {/* Currency toggle */}
        <div className="mt-6 inline-flex items-center rounded-lg border border-gray-200 bg-gray-50 p-1">
          <button
            type="button"
            onClick={() => setBillingCurrency("PKR")}
            className={`rounded-md px-4 py-2 text-sm font-medium transition ${
              billingCurrency === "PKR"
                ? "bg-white text-gray-900 shadow-sm"
                : "text-gray-500 hover:text-gray-700"
            }`}
          >
            PKR 🇵🇰
          </button>
          <button
            type="button"
            onClick={() => setBillingCurrency("USD")}
            className={`rounded-md px-4 py-2 text-sm font-medium transition ${
              billingCurrency === "USD"
                ? "bg-white text-gray-900 shadow-sm"
                : "text-gray-500 hover:text-gray-700"
            }`}
          >
            USD 🌍
          </button>
        </div>
      </div>

      {/* Plans grid */}
      <div className="mt-10 grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
        {activePlans.map((plan) => (
          <PlanCard
            key={plan.id}
            plan={plan}
            currency={billingCurrency}
            onSelect={() => handleSelectPlan(plan)}
          />
        ))}
      </div>

      {activePlans.length === 0 && (
        <div className="mt-16 text-center text-gray-500">
          <p>No plans available at the moment. Please check back later.</p>
        </div>
      )}

      {/* FAQ section */}
      <div className="mt-16">
        <h2 className="text-center text-xl font-semibold text-gray-900">
          Frequently Asked Questions
        </h2>
        <div className="mt-8 grid gap-4 sm:grid-cols-2">
          <FaqItem
            question="Can I switch plans later?"
            answer="Yes, you can upgrade or downgrade your plan at any time. The price difference will be prorated."
          />
          <FaqItem
            question="What payment methods do you accept?"
            answer="We accept Stripe (credit/debit cards), JazzCash, Easypaisa, and bank transfers."
          />
          <FaqItem
            question="Is there a free trial?"
            answer="We offer free preview lectures in many courses so you can try before you buy."
          />
          <FaqItem
            question="Can I get a refund?"
            answer="We offer a 7-day money-back guarantee if you're not satisfied with the content."
          />
        </div>
      </div>
    </div>
  );
}

// ——— Plan Card ————————————————————————————————————————

function PlanCard({
  plan,
  currency,
  onSelect,
}: {
  plan: SubscriptionPlan;
  currency: "PKR" | "USD";
  onSelect: () => void;
}) {
  const price = currency === "PKR" ? plan.pricePkr : (plan.priceUsd ?? plan.pricePkr);
  const symbol = currency === "PKR" ? "Rs." : "$";

  let features: string[] = [];
  try {
    if (plan.featuresJson) {
      const parsed = JSON.parse(plan.featuresJson) as PlanFeatures;
      features = parsed.features ?? [];
    }
  } catch {
    // ignore invalid JSON
  }

  const intervalLabel = plan.interval === "OneTime"
    ? ""
    : plan.interval === "Monthly"
      ? "/month"
      : plan.interval === "Quarterly"
        ? "/quarter"
        : "/year";

  return (
    <div
      className={`relative flex flex-col rounded-2xl border p-6 ${
        plan.isFeatured
          ? "border-teal-300 bg-teal-50/50 shadow-lg ring-2 ring-teal-200"
          : "border-gray-200 bg-white shadow-sm"
      }`}
    >
      {plan.isFeatured && (
        <div className="absolute -top-3 left-1/2 -translate-x-1/2">
          <span className="rounded-full bg-teal-700 px-3 py-1 text-xs font-semibold text-white">
            Most Popular
          </span>
        </div>
      )}

      <div className="text-center">
        <h3 className="text-lg font-semibold text-gray-900">{plan.name}</h3>
        {plan.description && (
          <p className="mt-1 text-sm text-gray-500">{plan.description}</p>
        )}
      </div>

      <div className="mt-6 text-center">
        <span className="text-4xl font-bold text-gray-900">
          {symbol}
          {price.toLocaleString()}
        </span>
        <span className="text-gray-500">{intervalLabel}</span>
        <p className="mt-1 text-xs text-gray-400">
          {plan.durationDays} days access
          {plan.isAllAccess && " · All courses included"}
        </p>
      </div>

      {/* Features list */}
      {features.length > 0 && (
        <ul className="mt-6 flex-1 space-y-3">
          {features.map((feature, idx) => (
            <li key={idx} className="flex items-start gap-2 text-sm text-gray-600">
              <CheckIcon className="mt-0.5 h-4 w-4 flex-shrink-0 text-teal-600" />
              {feature}
            </li>
          ))}
        </ul>
      )}

      <button
        type="button"
        onClick={onSelect}
        className={`mt-6 w-full rounded-lg px-4 py-2.5 text-sm font-semibold transition ${
          plan.isFeatured
            ? "bg-teal-700 text-white hover:bg-teal-800"
            : "border border-teal-700 text-teal-700 hover:bg-teal-50"
        }`}
      >
        Get Started
      </button>
    </div>
  );
}

// ——— FAQ Item ————————————————————————————————————————

function FaqItem({ question, answer }: { question: string; answer: string }) {
  const [open, setOpen] = useState(false);

  return (
    <div className="rounded-lg border border-gray-200 bg-white">
      <button
        type="button"
        onClick={() => setOpen(!open)}
        className="flex w-full items-center justify-between px-4 py-3 text-left text-sm font-medium text-gray-900"
      >
        {question}
        <span className={`transform transition ${open ? "rotate-180" : ""}`}>▾</span>
      </button>
      {open && (
        <div className="border-t border-gray-100 px-4 py-3 text-sm text-gray-600">
          {answer}
        </div>
      )}
    </div>
  );
}

// ——— Icons ———————————————————————————————————————————

function CheckIcon({ className }: { className?: string }) {
  return (
    <svg className={className} fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
      <path strokeLinecap="round" strokeLinejoin="round" d="m4.5 12.75 6 6 9-13.5" />
    </svg>
  );
}
