#!/bin/bash
# ============================================================
# FAME v2 — PostgreSQL Restore Script
# ============================================================
# Usage:
#   ./restore-db.sh backup_file.sql.gz
#   ./restore-db.sh backup_file.sql.gz fame_v2_staging
# ============================================================

set -euo pipefail

if [ $# -lt 1 ]; then
    echo "Usage: $0 <backup-file> [target-database]"
    echo "  backup-file:     Path to the .sql.gz backup file"
    echo "  target-database:  Database to restore into (default: fame_v2)"
    exit 1
fi

BACKUP_FILE="$1"
DB_NAME="${2:-${PGDATABASE:-fame_v2}}"
DB_HOST="${PGHOST:-localhost}"
DB_PORT="${PGPORT:-5432}"
DB_USER="${PGUSER:-fame}"

if [ ! -f "$BACKUP_FILE" ]; then
    echo "ERROR: Backup file not found: $BACKUP_FILE"
    exit 1
fi

echo "=== FAME v2 Database Restore ==="
echo "Source:   $BACKUP_FILE"
echo "Target:   $DB_NAME @ $DB_HOST:$DB_PORT"
echo "Time:     $(date -Iseconds)"
echo ""
echo "WARNING: This will drop and recreate the target database!"
read -p "Continue? (y/N): " confirm
if [ "$confirm" != "y" ] && [ "$confirm" != "Y" ]; then
    echo "Aborted."
    exit 0
fi

echo "Dropping existing database..."
dropdb -h "$DB_HOST" -p "$DB_PORT" -U "$DB_USER" --if-exists "$DB_NAME"

echo "Creating database..."
createdb -h "$DB_HOST" -p "$DB_PORT" -U "$DB_USER" "$DB_NAME"

echo "Restoring from backup..."
pg_restore \
    -h "$DB_HOST" \
    -p "$DB_PORT" \
    -U "$DB_USER" \
    -d "$DB_NAME" \
    --verbose \
    --no-owner \
    --no-acl \
    "$BACKUP_FILE" \
    2>&1

echo ""
echo "=== Restore complete ==="
echo "Database '$DB_NAME' restored from $BACKUP_FILE"
