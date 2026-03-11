import type { Metadata } from "next";
import Link from "next/link";

export const metadata: Metadata = {
  title: "Contact Us",
  description:
    "Get in touch with the FAME team. We're here to help with questions about subscriptions, exams, or technical support.",
};

export default function ContactPage() {
  return (
    <div className="mx-auto max-w-3xl px-4 py-16 sm:px-6 lg:px-8">
      <h1 className="text-3xl font-bold text-gray-900">Contact Us</h1>
      <p className="mt-4 text-gray-600">
        Have a question or need help? Reach out to us using any of the methods
        below.
      </p>

      <div className="mt-10 grid gap-8 sm:grid-cols-2">
        {/* Email */}
        <div className="rounded-xl border border-gray-200 bg-white p-6">
          <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-teal-50">
            <svg className="h-5 w-5 text-teal-700" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={1.5}>
              <path strokeLinecap="round" strokeLinejoin="round" d="M21.75 6.75v10.5a2.25 2.25 0 01-2.25 2.25h-15a2.25 2.25 0 01-2.25-2.25V6.75m19.5 0A2.25 2.25 0 0019.5 4.5h-15a2.25 2.25 0 00-2.25 2.25m19.5 0v.243a2.25 2.25 0 01-1.07 1.916l-7.5 4.615a2.25 2.25 0 01-2.36 0L3.32 8.91a2.25 2.25 0 01-1.07-1.916V6.75" />
            </svg>
          </div>
          <h3 className="mt-4 text-sm font-semibold text-gray-900">Email</h3>
          <p className="mt-1 text-sm text-gray-500">
            For general inquiries and support
          </p>
          <a
            href="mailto:info@firstaidmadeeasy.com.pk"
            className="mt-3 inline-block text-sm font-medium text-teal-700 hover:underline"
          >
            info@firstaidmadeeasy.com.pk
          </a>
        </div>

        {/* WhatsApp */}
        <div className="rounded-xl border border-gray-200 bg-white p-6">
          <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-teal-50">
            <svg className="h-5 w-5 text-teal-700" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={1.5}>
              <path strokeLinecap="round" strokeLinejoin="round" d="M2.25 6.75c0 8.284 6.716 15 15 15h2.25a2.25 2.25 0 002.25-2.25v-1.372c0-.516-.351-.966-.852-1.091l-4.423-1.106c-.44-.11-.902.055-1.173.417l-.97 1.293c-.282.376-.769.542-1.21.38a12.035 12.035 0 01-7.143-7.143c-.162-.441.004-.928.38-1.21l1.293-.97c.363-.271.527-.734.417-1.173L6.963 3.102a1.125 1.125 0 00-1.091-.852H4.5A2.25 2.25 0 002.25 4.5v2.25z" />
            </svg>
          </div>
          <h3 className="mt-4 text-sm font-semibold text-gray-900">
            WhatsApp
          </h3>
          <p className="mt-1 text-sm text-gray-500">
            Quick responses during business hours
          </p>
          <a
            href="https://wa.me/923001234567"
            target="_blank"
            rel="noopener noreferrer"
            className="mt-3 inline-block text-sm font-medium text-teal-700 hover:underline"
          >
            +92 300 123 4567
          </a>
        </div>

        {/* Support Tickets */}
        <div className="rounded-xl border border-gray-200 bg-white p-6">
          <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-teal-50">
            <svg className="h-5 w-5 text-teal-700" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={1.5}>
              <path strokeLinecap="round" strokeLinejoin="round" d="M16.5 6v.75m0 3v.75m0 3v.75m0 3V18m-9-5.25h5.25M7.5 15h3M3.375 5.25c-.621 0-1.125.504-1.125 1.125v3.026a2.999 2.999 0 010 5.198v3.026c0 .621.504 1.125 1.125 1.125h17.25c.621 0 1.125-.504 1.125-1.125v-3.026a2.999 2.999 0 010-5.198V6.375c0-.621-.504-1.125-1.125-1.125H3.375z" />
            </svg>
          </div>
          <h3 className="mt-4 text-sm font-semibold text-gray-900">
            Support Tickets
          </h3>
          <p className="mt-1 text-sm text-gray-500">
            For detailed technical or account issues
          </p>
          <Link
            href="/tickets/new"
            className="mt-3 inline-block text-sm font-medium text-teal-700 hover:underline"
          >
            Submit a ticket →
          </Link>
        </div>

        {/* Office */}
        <div className="rounded-xl border border-gray-200 bg-white p-6">
          <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-teal-50">
            <svg className="h-5 w-5 text-teal-700" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={1.5}>
              <path strokeLinecap="round" strokeLinejoin="round" d="M15 10.5a3 3 0 11-6 0 3 3 0 016 0z" />
              <path strokeLinecap="round" strokeLinejoin="round" d="M19.5 10.5c0 7.142-7.5 11.25-7.5 11.25S4.5 17.642 4.5 10.5a7.5 7.5 0 1115 0z" />
            </svg>
          </div>
          <h3 className="mt-4 text-sm font-semibold text-gray-900">Office</h3>
          <p className="mt-1 text-sm text-gray-500">Lahore, Pakistan</p>
          <p className="mt-1 text-sm text-gray-500">
            Available Mon–Fri, 9 AM – 6 PM PKT
          </p>
        </div>
      </div>
    </div>
  );
}
