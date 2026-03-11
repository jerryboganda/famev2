import type { MetadataRoute } from "next";

export default function robots(): MetadataRoute.Robots {
  const baseUrl = process.env.NEXT_PUBLIC_SITE_URL || "https://firstaidmadeeasy.com.pk";

  return {
    rules: [
      {
        userAgent: "*",
        allow: "/",
        disallow: [
          "/admin/",
          "/dashboard/",
          "/profile/",
          "/settings/",
          "/tickets/",
          "/notifications/",
          "/checkout/",
          "/onboarding/",
          "/exams/take/",
          "/exams/results/",
          "/learn/",
          "/ambassador/",
          "/certificates/",
          "/api/",
        ],
      },
    ],
    sitemap: `${baseUrl}/sitemap.xml`,
  };
}
