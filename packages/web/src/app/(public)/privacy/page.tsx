import type { Metadata } from "next";

export const metadata: Metadata = {
  title: "Privacy Policy",
  description:
    "Learn how First Aid Made Easy collects, uses, and protects your personal information.",
};

export default function PrivacyPolicyPage() {
  return (
    <div className="mx-auto max-w-3xl px-4 py-16 sm:px-6 lg:px-8">
      <h1 className="text-3xl font-bold text-gray-900">Privacy Policy</h1>
      <p className="mt-2 text-sm text-gray-500">
        Last updated: February 2026
      </p>

      <div className="mt-10 space-y-8 text-sm leading-relaxed text-gray-700">
        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            1. Information We Collect
          </h2>
          <p className="mt-2">
            When you register for an account, enrol in courses, or interact with
            our platform we may collect:
          </p>
          <ul className="mt-2 list-disc space-y-1 pl-5">
            <li>
              <strong>Account information</strong> — name, email address,
              phone&nbsp;number, and password (stored as a salted hash).
            </li>
            <li>
              <strong>Profile information</strong> — profile photo, city,
              institution, and study preferences.
            </li>
            <li>
              <strong>Learning data</strong> — course progress, exam attempts,
              scores, certificates earned, and study-time analytics.
            </li>
            <li>
              <strong>Payment information</strong> — transaction IDs, plan
              selections, and billing history. We do not store credit-card
              numbers directly; payments are processed by our third-party
              payment processors.
            </li>
            <li>
              <strong>Technical data</strong> — IP address, browser type, device
              type, operating system, and referral URLs collected through server
              logs and cookies.
            </li>
          </ul>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            2. How We Use Your Information
          </h2>
          <ul className="mt-2 list-disc space-y-1 pl-5">
            <li>Providing, maintaining, and improving the platform.</li>
            <li>
              Personalising your learning experience and recommending content.
            </li>
            <li>Processing payments and managing subscriptions.</li>
            <li>
              Communicating account activity, promotional offers (opt-in only),
              and important service updates.
            </li>
            <li>Generating aggregated, anonymised analytics.</li>
            <li>Detecting and preventing fraud or abuse.</li>
          </ul>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            3. Cookies &amp; Tracking
          </h2>
          <p className="mt-2">
            We use essential cookies to keep you signed in and store your
            preferences. Analytics cookies (e.g.&nbsp;Google&nbsp;Analytics) are
            used only with your consent. You may disable non-essential cookies
            through your browser settings at any time.
          </p>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            4. Data Sharing
          </h2>
          <p className="mt-2">
            We do <strong>not</strong> sell your personal data. We may share
            information with:
          </p>
          <ul className="mt-2 list-disc space-y-1 pl-5">
            <li>
              <strong>Service providers</strong> — hosting, email delivery,
              payment processing, and analytics partners, under strict
              data-processing agreements.
            </li>
            <li>
              <strong>Institutional partners</strong> — if your account is
              sponsored by a university or organisation, limited progress data
              may be shared with them.
            </li>
            <li>
              <strong>Legal authorities</strong> — when required by law or to
              protect the rights, safety, or property of FAME or others.
            </li>
          </ul>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            5. Data Retention
          </h2>
          <p className="mt-2">
            We retain your account data for as long as your account is active.
            If you delete your account, personal data is purged within 30 days
            except where legal retention obligations apply.
          </p>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            6. Security
          </h2>
          <p className="mt-2">
            We implement industry-standard measures including HTTPS encryption,
            salted password hashing, role-based access control, and regular
            security audits. No system is 100% secure; we encourage you to use
            strong, unique passwords.
          </p>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            7. Your Rights
          </h2>
          <p className="mt-2">You may at any time:</p>
          <ul className="mt-2 list-disc space-y-1 pl-5">
            <li>Access or download your personal data.</li>
            <li>Correct inaccurate information via your profile settings.</li>
            <li>
              Request deletion of your account by contacting{" "}
              <a
                href="mailto:info@firstaidmadeeasy.com.pk"
                className="text-teal-700 underline"
              >
                info@firstaidmadeeasy.com.pk
              </a>
              .
            </li>
            <li>Withdraw consent for non-essential data processing.</li>
          </ul>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            8. Children&apos;s Privacy
          </h2>
          <p className="mt-2">
            Our platform is intended for users aged 16 and above. We do not
            knowingly collect data from children under 16. If we learn that we
            have inadvertently collected such data, we will delete it promptly.
          </p>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">
            9. Changes to This Policy
          </h2>
          <p className="mt-2">
            We may update this policy from time to time. Material changes will
            be communicated via email or an in-app notification. Continued use
            of the platform after changes constitutes acceptance.
          </p>
        </section>

        <section>
          <h2 className="text-lg font-semibold text-gray-900">10. Contact</h2>
          <p className="mt-2">
            For privacy-related queries, email{" "}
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
