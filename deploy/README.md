# Hostinger deployment (Carthage Visions)

## Artifacts

- `Dockerfile` — production API image built from `backend/`.
- `Dockerfile.web` — Vite production bundle served by nginx, with `/api` proxied to the API container.
- `docker-compose.hostinger.yml` — full stack: SQL Server, API, web, Caddy TLS reverse proxy.
- `Caddyfile` — automatic HTTPS for the chosen subdomain.
- `.env.hostinger.example` — secret **template only**. Real values belong in an untracked `.env.production` on the VPS.
- `schema.sql` — generated EF Core schema, including `CREATE DATABASE [CarthageVisions]`; applied once by the SSH deploy script on an empty database.
- `deploy-vps.ps1` — Windows PowerShell SSH deploy flow; derives an untracked `.env.production` from the ignored `.env.local` and never prints secrets.

## Required DNS

Create an `A` record for `carthage-visions.moustafahmed.com` pointing to the VPS IPv4 address, then set the hostname in `deploy/Caddyfile` to the same subdomain. Caddy can only issue a certificate after DNS resolves to the VPS. This VPS already has a system nginx bound to host ports 80/443 for unrelated sites, so the compose project publishes Caddy on `CV_EDGE_HTTP_PORT=8088` and `CV_EDGE_HTTPS_PORT=8443` by default. Once DNS is owned by the available account, either place the subdomain behind the existing nginx front proxy or remap those host ports to 80/443 on a dedicated host.

## Images

```powershell
docker build -f Dockerfile -t ghcr.io/mostafaahmed1/carthage-visions-api:latest .
docker build -f deploy/Dockerfile.web -t ghcr.io/mostafaahmed1/carthage-visions-web:latest .
docker push ghcr.io/mostafaahmed1/carthage-visions-api:latest
docker push ghcr.io/mostafaahmed1/carthage-visions-web:latest
```

## Hostinger VPS via SSH

The current Hostinger OS template does not support Docker Manager, but SSH key access and Docker are available. Run `./deploy/deploy-vps.ps1` from a Windows host. It uploads the working tree to `/var/www/carthage-visions`, writes an untracked `.env.production` from the ignored `.env.local`, fixes SQL Server data-directory ownership, starts SQL Server, applies `schema.sql` once on an empty database, then builds and starts the API, web, and Caddy containers. No OS reinstall or destructive VPS recreation is performed.

If Docker Manager becomes available, the same compose file can be used as a project named `carthage-visions`; place the values from `.env.hostinger.example` in the project secret store. Relative volumes are under `deploy/data/` because paths are resolved from the compose file directory.

## API verification

```powershell
curl https://carthage-visions.moustafahmed.com/api/product?PageIndex=1&PageSize=1
curl https://carthage-visions.moustafahmed.com/payment-result
```

## Recorded Hostinger API state (2026-11-27)

- VPS `1301492` (`72.62.252.2`) is running.
- `vps_docker_list` returns `[VPS:2044] Currently installed operating system does not support Docker Manager` — Docker Manager is intentionally not used; direct SSH deployment is performed instead, so no OS template change is required.
- `dns_records_list` for `moustafahmed.com` returns `[DNS:4002] Customer does not own moustafahmed.com domain` — the DNS record for the subdomain must be added at the registrar/account that controls `moustafahmed.com`.
- Domains owned by the API account: `ithbat.cloud`, `ahkam.cloud`, `ahkaam.cloud`.

These are environment restrictions, not application defects. The compose/container artifacts above are ready for either restriction to be lifted.
