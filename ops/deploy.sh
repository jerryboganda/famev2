#!/bin/bash
# ==============================================
# FAME v2 — Production Deployment Script
# ==============================================
# Usage: ./ops/deploy.sh [--build] [--migrate]
#
# Prerequisites:
#   - Docker & Docker Compose installed
#   - .env file configured (copy from .env.production.example)
#   - SSL certificates in /etc/letsencrypt/
#
# Flags:
#   --build    Force rebuild of images
#   --migrate  Run database migrations before starting

set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
PROJECT_DIR="$(dirname "$SCRIPT_DIR")"
cd "$PROJECT_DIR"

# ── Parse flags ─────────────────────────────────────
BUILD_FLAG=""
RUN_MIGRATE=false

for arg in "$@"; do
    case $arg in
        --build)   BUILD_FLAG="--build" ;;
        --migrate) RUN_MIGRATE=true ;;
        *)         echo "Unknown flag: $arg"; exit 1 ;;
    esac
done

# ── Preflight checks ───────────────────────────────
echo "🔍 Preflight checks..."

if [ ! -f .env ]; then
    echo "❌ .env file not found. Copy from .env.production.example and configure."
    exit 1
fi

if ! command -v docker &> /dev/null; then
    echo "❌ Docker is not installed."
    exit 1
fi

if ! docker info &> /dev/null; then
    echo "❌ Docker daemon is not running."
    exit 1
fi

echo "✅ Preflight checks passed."

# ── Pull latest code (if git repo) ─────────────────
if [ -d .git ]; then
    echo "📥 Pulling latest code..."
    git pull --ff-only || echo "⚠️  Git pull failed, continuing with current code."
fi

# ── Backup database ────────────────────────────────
echo "💾 Creating database backup..."
BACKUP_DIR="$PROJECT_DIR/backups"
mkdir -p "$BACKUP_DIR"
TIMESTAMP=$(date +%Y%m%d_%H%M%S)

if docker compose ps db --status running -q 2>/dev/null | grep -q .; then
    docker compose exec -T db pg_dump -U "${DB_USER:-fame}" fame_v2 \
        | gzip > "$BACKUP_DIR/fame_v2_${TIMESTAMP}.sql.gz"
    echo "✅ Backup saved to backups/fame_v2_${TIMESTAMP}.sql.gz"
else
    echo "⚠️  Database not running, skipping backup."
fi

# ── Deploy ─────────────────────────────────────────
echo "🚀 Deploying FAME v2..."

docker compose -f docker-compose.yml -f docker-compose.prod.yml up -d $BUILD_FLAG

# ── Run migrations ─────────────────────────────────
if [ "$RUN_MIGRATE" = true ]; then
    echo "🗄️  Running database migrations..."
    docker compose exec api dotnet ef database update || echo "⚠️  Migration skipped (EF not available in runtime image)."
fi

# ── Health checks ──────────────────────────────────
echo "⏳ Waiting for services to be healthy..."
sleep 10

# Check web
for i in {1..30}; do
    if curl -sf http://localhost:3000/api/health > /dev/null 2>&1; then
        echo "✅ Web frontend is healthy."
        break
    fi
    if [ $i -eq 30 ]; then
        echo "❌ Web frontend failed to start."
        docker compose logs web --tail 50
        exit 1
    fi
    sleep 2
done

# Check API
for i in {1..30}; do
    if curl -sf http://localhost:5000/health > /dev/null 2>&1; then
        echo "✅ API backend is healthy."
        break
    fi
    if [ $i -eq 30 ]; then
        echo "❌ API backend failed to start."
        docker compose logs api --tail 50
        exit 1
    fi
    sleep 2
done

# ── Cleanup ────────────────────────────────────────
echo "🧹 Cleaning up old images..."
docker image prune -f --filter "until=168h" 2>/dev/null || true

# ── Summary ────────────────────────────────────────
echo ""
echo "════════════════════════════════════════════════"
echo "  ✅ FAME v2 Deployment Complete!"
echo "════════════════════════════════════════════════"
echo "  Web:         http://localhost:3000"
echo "  API:         http://localhost:5000"
echo "  Seq (Logs):  http://localhost:8081"
echo "  Meilisearch: http://localhost:7700"
echo "════════════════════════════════════════════════"
echo ""

docker compose ps
