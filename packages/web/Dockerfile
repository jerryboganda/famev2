# ==============================================
# FAME v2 Web — Multi-stage Dockerfile
# ==============================================
# Builds a minimal production image for the Next.js frontend.
# Stage 1: Install dependencies
# Stage 2: Build
# Stage 3: Runtime (standalone output)

FROM node:22-alpine AS deps
WORKDIR /app

# Install dependencies
COPY packages/web/package.json packages/web/package-lock.json* ./
RUN npm ci --ignore-scripts

# --- Build ---
FROM node:22-alpine AS build
WORKDIR /app

COPY --from=deps /app/node_modules ./node_modules
COPY packages/web/ ./

# Build-time env vars
ARG NEXT_PUBLIC_API_URL=http://localhost:5000
ARG NEXT_PUBLIC_SITE_URL=http://localhost:3000
ENV NEXT_PUBLIC_API_URL=$NEXT_PUBLIC_API_URL
ENV NEXT_PUBLIC_SITE_URL=$NEXT_PUBLIC_SITE_URL

# Enable standalone output for Docker
ENV NEXT_OUTPUT=standalone

RUN npm run build

# --- Runtime ---
FROM node:22-alpine AS runtime
WORKDIR /app

# Security: run as non-root
RUN addgroup -g 1001 -S fame && adduser -u 1001 -S fame -G fame

# Copy standalone output
COPY --from=build --chown=fame:fame /app/.next/standalone ./
COPY --from=build --chown=fame:fame /app/.next/static ./.next/static
COPY --from=build --chown=fame:fame /app/public ./public

USER fame

EXPOSE 3000
ENV PORT=3000
ENV HOSTNAME="0.0.0.0"

CMD ["node", "server.js"]
