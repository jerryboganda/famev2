# Environment Configuration

FAME v2 uses environment variables for all runtime configuration.
No secrets are stored in source code.

## Backend (ASP.NET Core)

### Connection Strings

| Variable | Description | Dev Default |
|----------|-------------|-------------|
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string | `Host=localhost;Port=5432;Database=fame_v2;Username=fame;Password=fame_dev_2026` |
| `ConnectionStrings__Redis` | Redis connection string | `localhost:6379` |

### JWT Authentication

| Variable | Description | Dev Default |
|----------|-------------|-------------|
| `Jwt__Key` | HMAC-SHA256 signing key (min 32 chars) | `fame-v2-super-secret-key-change-in-production-min-32-chars!!` |
| `Jwt__Issuer` | Token issuer claim | `fame-v2-api` |
| `Jwt__Audience` | Token audience claim | `fame-v2-web` |
| `Jwt__AccessTokenExpiryMinutes` | Access token TTL | `15` |
| `Jwt__RefreshTokenExpiryDays` | Refresh token TTL | `7` |

### Logging

| Variable | Description | Dev Default |
|----------|-------------|-------------|
| `Seq__Url` | Seq ingestion endpoint | `http://localhost:5341` |
| `Serilog__MinimumLevel__Default` | Minimum log level | `Information` |

### CORS

| Variable | Description | Dev Default |
|----------|-------------|-------------|
| `Cors__Origins__0` | First allowed origin | `http://localhost:3000` |
| `Cors__Origins__1` | Second allowed origin (optional) | — |

### Other

| Variable | Description | Dev Default |
|----------|-------------|-------------|
| `ASPNETCORE_ENVIRONMENT` | Runtime environment | `Development` |
| `ASPNETCORE_URLS` | Listen URL(s) | `http://+:5000` |

## Frontend (Next.js)

| Variable | Description | Dev Default |
|----------|-------------|-------------|
| `NEXT_PUBLIC_API_URL` | Backend API base URL | `http://localhost:5000` |
| `NEXT_PUBLIC_SITE_URL` | Public site URL | `http://localhost:3000` |

## Docker Compose (Infrastructure)

| Service | Environment Variable | Default |
|---------|---------------------|---------|
| PostgreSQL | `POSTGRES_DB` | `fame_v2` |
| PostgreSQL | `POSTGRES_USER` | `fame` |
| PostgreSQL | `POSTGRES_PASSWORD` | `fame_dev_2026` |
| Meilisearch | `MEILI_MASTER_KEY` | `fame_search_dev_key` |
| Seq | `ACCEPT_EULA` | `Y` |

## Production Checklist

- [ ] Generate a strong `Jwt__Key` (64+ chars, random)
- [ ] Set `ASPNETCORE_ENVIRONMENT=Production`
- [ ] Use a strong `POSTGRES_PASSWORD`
- [ ] Configure TLS/HTTPS termination (reverse proxy)
- [ ] Set `Cors__Origins` to actual frontend domain
- [ ] Configure Seq authentication
- [ ] Set Redis password: `ConnectionStrings__Redis=host:6379,password=xxx`
- [ ] Set Meilisearch API key
- [ ] Enable HSTS headers in reverse proxy
- [ ] Configure backup schedule (use `ops/backup-db.sh`)
