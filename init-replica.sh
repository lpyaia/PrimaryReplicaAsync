#!/bin/bash
set -e

echo "Configuring replica..."

# Wait for primary to accept connections
echo "Waiting for primary to be ready..."
until pg_isready -h pg_primary -p 5432 -U "$REPLICATION_USER"; do
  echo "Primary is not ready yet, waiting..."
  sleep 2
done

echo "Primary is ready. Proceeding with base backup..."

# Ensure PGDATA exists
mkdir -p "$PGDATA"

# Clean everything inside PGDATA
find "$PGDATA" -mindepth 1 -delete

# Base backup (non-interactive)
PGPASSWORD="$REPLICATION_PASSWORD" \
pg_basebackup -h pg_primary \
              -D "$PGDATA" \
              -U "$REPLICATION_USER" \
              -Fp -Xs -P --no-slot

# Enable replica mode
touch "$PGDATA/standby.signal"

# Configure connection info
cat >> "$PGDATA/postgresql.auto.conf" <<EOF
primary_conninfo = 'host=pg_primary port=5432 user=$REPLICATION_USER password=$REPLICATION_PASSWORD'
EOF

# Fix permissions
chown -R postgres:postgres "$PGDATA"

# Start PostgreSQL
exec docker-entrypoint.sh postgres
