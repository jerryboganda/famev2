import type { Metadata } from "next";
import { Inter } from "next/font/google";
import "@/styles/globals.css";
import { AuthProvider } from "@/components/providers/auth-provider";
import { QueryProvider } from "@/components/providers/query-provider";
import { ErrorBoundary } from "@/components/ui/error-boundary";
import { Toaster } from "@/components/ui/toaster";
import { GoogleAnalytics, GoogleTagManager, GoogleTagManagerNoScript } from "@/components/analytics";

const inter = Inter({
  subsets: ["latin"],
  display: "swap",
  variable: "--font-sans",
});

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
  creator: "First Aid Made Easy",
  publisher: "First Aid Made Easy",
  metadataBase: new URL(
    process.env.NEXT_PUBLIC_SITE_URL || "https://firstaidmadeeasy.com.pk"
  ),
  icons: {
    icon: "/favicon.svg",
    apple: "/icons/icon-192.svg",
  },
  openGraph: {
    type: "website",
    locale: "en_US",
    url: "/",
    siteName: "FAME — First Aid Made Easy",
    title: "FAME — First Aid Made Easy",
    description:
      "Pakistan's leading medical exam preparation platform with 77,000+ MCQs across 13+ exam tracks.",
    images: [
      {
        url: "/images/og-default.svg",
        width: 1200,
        height: 630,
        alt: "FAME — First Aid Made Easy",
      },
    ],
  },
  twitter: {
    card: "summary_large_image",
    title: "FAME — First Aid Made Easy",
    description:
      "Pakistan's leading medical exam preparation platform with 77,000+ MCQs.",
    images: ["/images/og-default.svg"],
  },
  robots: {
    index: true,
    follow: true,
    googleBot: { index: true, follow: true },
  },
  alternates: {
    canonical: "/",
  },
};

export default function RootLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <html lang="en" suppressHydrationWarning>
      <body className={`${inter.variable} min-h-screen bg-white font-sans antialiased`}>
        <GoogleTagManagerNoScript />
        <QueryProvider>
          <ErrorBoundary>
            <AuthProvider>{children}</AuthProvider>
          </ErrorBoundary>
          <Toaster />
        </QueryProvider>
        <GoogleAnalytics />
        <GoogleTagManager />
      </body>
    </html>
  );
}
