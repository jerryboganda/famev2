import { NextResponse } from "next/server";

/**
 * Health check endpoint for load balancers, Docker, and monitoring.
 * GET /api/health → { status: "ok", timestamp, version }
 */
export async function GET() {
  return NextResponse.json(
    {
      status: "ok",
      timestamp: new Date().toISOString(),
      version: process.env.npm_package_version || "2.0.0",
      uptime: process.uptime(),
    },
    {
      status: 200,
      headers: {
        "Cache-Control": "no-store",
      },
    }
  );
}
