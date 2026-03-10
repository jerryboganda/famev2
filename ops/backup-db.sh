#!/bin/bash
# ============================================================
# FAME v2 — PostgreSQL Backup Script
# ============================================================
# Usage:
#   ./backup-db.sh                    # Backup to default location
#   ./backup-db.sh /path/to/backups   # Backup to custom location
#
# Environment variables (or defaults):
#   PGHOST, PGPORT, PGUSER, PGPASSWORD, PGDATABASE
# ============================================================

set -euo pipefail

BACKUP_DIR="${1:-./backups}"
TIMESTAMP=$(date +%Y%m%d_%H%M%S)
DB_NAME="${PGDATABASE:-fame_v2}"
DB_HOST="${PGHOST:-localhost}"
DB_PORT="${PGPORT:-5432}"
DB_USER="${PGUSER:-fame}"

mkdir -p "$BACKUP_DIR"

FILENAME="${BACKUP_DIR}/${DB_NAME}_${TIMESTAMP}.sql.gz"

echo "=== FAME v2 Database Backup ==="
echo "Database: $DB_NAME @ $DB_HOST:$DB_PORT"
echo "Output:   $FILENAME"
echo "Time:     $(date -Iseconds)"
echo ""

pg_dump \
    -h "$DB_HOST" \
    -p "$DB_PORT" \
    -U "$DB_USER" \
    -d "$DB_NAME" \
    --format=custom \
    --compress=6 \
    --verbose \
    --file="$FILENAME" \
    2>&1

SIZE=$(du -sh "$FILENAME" | cut -f1)
echo ""
echo "=== Backup complete ==="
echo "File: $FILENAME ($SIZE)"

# Cleanup old backups (keep last 7 days)
find "$BACKUP_DIR" -name "${DB_NAME}_*.sql.gz" -mtime +7 -delete 2>/dev/null || true
echo "Old backups (>7 days) cleaned up."
