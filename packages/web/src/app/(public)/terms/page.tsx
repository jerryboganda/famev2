import type { Metadata } from "next";

export const metadata: Metadata = {
  title: "Terms of Service",
  description:
    "Read the terms and conditions governing your use of the First Aid Made Easy learning platform.",
};

export default function TermsOfServicePage() {
  return (
    <div className="mx-auto max-w-3xl px-4 py-16 sm:px-6 lg:px-8">
      <h1 className="text-3xl font-bold text-gray-900">Terms of Service</h1>
      <p className="mt-2 text-sm text-gray-500">
        Last updated: February 2026
      </p>

      <div className="mt-10 space-y-8 text-sm leading-relaxed text-gray-700">
        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            1. Acceptance of Terms
          </h2>
          <p className="mt-2">
            By creating an account or using the First&nbsp;Aid Made&nbsp;Easy
            (&quot;FAME&quot;) platform you agree to be bound by these Terms of
            Service and our{" "}
            <a href="/privacy" className="text-teal-700 underline">
              Privacy Policy
            </a>
            . If you do not agree, please do not use the platform.
          </p>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            2. Eligibility
          </h2>
          <p className="mt-2">
            You must be at least 16 years of age to register. By using the
            platform you represent that you meet this requirement and that the
            information you provide is accurate and complete.
          </p>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            3. Accounts
          </h2>
          <ul className="mt-2 list-disc space-y-1 pl-5">
            <li>
              You are responsible for maintaining the confidentiality of your
              login credentials.
            </li>
            <li>
              You agree to notify us immediately of any unauthorised use of your
              account.
            </li>
            <li>
              We reserve the right to suspend or terminate accounts that violate
              these terms.
            </li>
          </ul>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            4. Subscriptions &amp; Payments
          </h2>
          <ul className="mt-2 list-disc space-y-1 pl-5">
            <li>
              Access to premium courses and exams requires an active paid
              subscription.
            </li>
            <li>
              Subscriptions renew automatically unless cancelled before the
              renewal date.
            </li>
            <li>
              Refunds are available within 7&nbsp;days of purchase if you have
              not completed more than&nbsp;20% of any enrolled course.
            </li>
            <li>
              Prices may change with 30&nbsp;days&apos; notice; existing
              subscriptions are honoured until the end of the current billing
              cycle.
            </li>
          </ul>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            5. Intellectual Property
          </h2>
          <p className="mt-2">
            All course content, exam questions, videos, images, and software on
            the platform are the intellectual property of FAME or its licensors.
            You are granted a personal, non-transferable licence to access this
            content for your own learning purposes.
          </p>
          <p className="mt-2">
            You may <strong>not</strong> reproduce, redistribute, publicly
            display, or create derivative works from any platform content
            without written permission.
          </p>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            6. Acceptable Use
          </h2>
          <p className="mt-2">You agree not to:</p>
          <ul className="mt-2 list-disc space-y-1 pl-5">
            <li>
              Share, screenshot, or distribute exam questions or answers.
            </li>
            <li>
              Use automated tools, bots, or scrapers to access platform content.
            </li>
            <li>
              Attempt to gain unauthorised access to other accounts or platform
              systems.
            </li>
            <li>
              Upload or transmit malicious code, spam, or offensive material.
            </li>
            <li>Impersonate another person or misrepresent your identity.</li>
          </ul>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            7. Certificates
          </h2>
          <p className="mt-2">
            Certificates are issued upon successful completion of qualifying
            exams or courses. Certificates are verifiable through the platform
            and represent completion of the stated curriculum — they are not
            accredited medical qualifications unless explicitly stated.
          </p>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            8. Limitation of Liability
          </h2>
          <p className="mt-2">
            The platform and its content are provided &quot;as&nbsp;is&quot;
            without warranty of any kind. FAME shall not be liable for any
            indirect, incidental, or consequential damages arising from your use
            of the platform. Our total liability shall not exceed the amount you
            have paid us in the 12&nbsp;months preceding the claim.
          </p>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            9. Termination
          </h2>
          <p className="mt-2">
            We may suspend or terminate your access at any time for violation of
            these terms. Upon termination, your right to access paid content
            ceases immediately. You may request a data export before account
            deletion.
          </p>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            10. Governing Law
          </h2>
          <p className="mt-2">
            These terms are governed by the laws of Pakistan. Any disputes shall
            be resolved in the courts of Lahore, Pakistan.
          </p>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            11. Changes to These Terms
          </h2>
          <p className="mt-2">
            We may modify these terms at any time. Material changes will be
            communicated via email or an in-app notice at least 30&nbsp;days
            before they take effect.
          </p>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">12. Contact</h2>
          <p className="mt-2">
            Questions about these terms? Email{" "}
            <a
              href="mailto:info@firstaidmadeeasy.com.pk"
              className="text-teal-700 underline"
            >
              info@firstaidmadeeasy.com.pk
            </a>{" "}
            or visit our{" "}
            <a href="/contact" className="text-teal-700 underline">
              Contact
            </a>{" "}
            page.
          </p>
        </section>
      </div>
    </div>
  );
}
