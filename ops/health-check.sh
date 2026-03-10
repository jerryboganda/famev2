#!/bin/bash
# ============================================================
# FAME v2 — Health Check Script
# ============================================================
# Usage: ./health-check.sh [api-url]
# Checks: API, PostgreSQL, Redis, Meilisearch, Seq
# ============================================================

set -euo pipefail

API_URL="${1:-http://localhost:5000}"

echo "=== FAME v2 Health Check ==="
echo "Time: $(date -Iseconds)"
echo ""

check_service() {
    local name="$1"
    local url="$2"
    local expected="${3:-200}"

    status=$(curl -sf -o /dev/null -w "%{http_code}" "$url" 2>/dev/null || echo "000")
    if [ "$status" = "$expected" ]; then
        echo "  ✓ $name ($url) — HTTP $status"
    else
        echo "  ✗ $name ($url) — HTTP $status (expected $expected)"
    fi
}

check_tcp() {
    local name="$1"
    local host="$2"
    local port="$3"

    if nc -z -w2 "$host" "$port" 2>/dev/null; then
        echo "  ✓ $name ($host:$port) — reachable"
    else
        echo "  ✗ $name ($host:$port) — unreachable"
    fi
}

echo "Services:"
check_service "API Root" "$API_URL/"
check_service "API Health" "$API_URL/health"
check_service "Swagger" "$API_URL/swagger/v1/swagger.json"
check_tcp "PostgreSQL" "localhost" "5432"
check_tcp "Redis" "localhost" "6379"
check_service "Meilisearch" "http://localhost:7700/health"
check_service "Seq" "http://localhost:5341/"
check_service "MailHog" "http://localhost:8025/"

echo ""
echo "=== Check complete ==="
