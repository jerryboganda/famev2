import type { Metadata } from "next";
import "@/styles/globals.css";
import { AuthProvider } from "@/components/providers/auth-provider";
import { QueryProvider } from "@/components/providers/query-provider";
import { ErrorBoundary } from "@/components/ui/error-boundary";

export const metadata: Metadata = {
  title: {
    default: "FAME — First Aid Made Easy",
    template: "%s | FAME",
  },
  description:
    "Pakistan's leading medical exam preparation platform. Master FCPS, USMLE, AMC, PLAB, and 13+ exam tracks with 77,000+ MCQs, video lectures, and expert guidance.",
  keywords: [
    "medical exam preparation",
    "FCPS preparation",
    "USMLE prep",
    "AMC exam",
    "PLAB preparation",
    "MCQ practice",
    "medical education",
    "First Aid Made Easy",
  ],
  authors: [{ name: "First Aid Made Easy" }],
  openGraph: {
    type: "website",
    locale: "en_US",
    url: "https://firstaidmadeeasy.com.pk",
    siteName: "FAME — First Aid Made Easy",
    title: "FAME — First Aid Made Easy",
    description:
      "Pakistan's leading medical exam preparation platform with 77,000+ MCQs.",
  },
};

export default function RootLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <html lang="en" suppressHydrationWarning>
      <body className="min-h-screen bg-white font-sans antialiased">
        <QueryProvider>
          <ErrorBoundary>
            <AuthProvider>{children}</AuthProvider>
          </ErrorBoundary>
        </QueryProvider>
      </body>
    </html>
  );
}
