import type { Metadata } from "next";

export const metadata: Metadata = {
  title: "About",
  description:
    "Learn about First Aid Made Easy (FAME) — Pakistan's leading medical exam preparation platform helping doctors pass FCPS, USMLE, AMC, PLAB, and 13+ exam tracks.",
};

export default function AboutPage() {
  return (
    <div className="mx-auto max-w-3xl px-4 py-16 sm:px-6 lg:px-8">
      <h1 className="text-3xl font-bold text-gray-900">About FAME</h1>
      <div className="mt-8 space-y-6 text-gray-600 leading-relaxed">
        <p>
          <strong className="text-gray-900">First Aid Made Easy (FAME)</strong>{" "}
          is Pakistan&apos;s leading medical exam preparation platform, trusted
          by over 20,000 medical professionals across the country and beyond.
        </p>

        <h2 className="text-xl font-semibold text-gray-900 pt-4">
          Our Mission
        </h2>
        <p>
          We believe every medical professional deserves access to world-class
          exam preparation. Our mission is to make high-quality medical education
          accessible, affordable, and effective — helping doctors achieve their
          career goals and ultimately improve patient care.
        </p>

        <h2 className="text-xl font-semibold text-gray-900 pt-4">
          What We Offer
        </h2>
        <ul className="list-disc pl-6 space-y-3">
          <li>
            <strong>77,000+ MCQs</strong> covering 13+ exam tracks including
            FCPS, USMLE, AMC, PLAB, MRCP, Saudi License, and more
          </li>
          <li>
            <strong>Video Lectures</strong> by experienced faculty covering
            high-yield topics with clinical correlations
          </li>
          <li>
            <strong>Mock Exams</strong> simulating real exam conditions with
            timed sessions and detailed performance analytics
          </li>
          <li>
            <strong>Progress Tracking</strong> with subject-wise breakdowns and
            personalized study recommendations
          </li>
          <li>
            <strong>Mobile Access</strong> — study anytime, anywhere on any
            device
          </li>
        </ul>

        <h2 className="text-xl font-semibold text-gray-900 pt-4">Our Team</h2>
        <p>
          FAME is built by a team of medical professionals and technologists who
          understand the challenges of exam preparation. Our content is curated
          and reviewed by practicing physicians and subject matter experts to
          ensure accuracy and relevance.
        </p>

        <h2 className="text-xl font-semibold text-gray-900 pt-4">
          Contact Us
        </h2>
        <p>
          Have questions or feedback? We&apos;d love to hear from you. Reach us
          at{" "}
          <a
            href="mailto:info@firstaidmadeeasy.com.pk"
            className="text-teal-700 hover:underline"
          >
            info@firstaidmadeeasy.com.pk
          </a>{" "}
          or visit our <a href="/contact" className="text-teal-700 hover:underline">contact page</a>.
        </p>
      </div>
    </div>
  );
}
