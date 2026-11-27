# Hostinger deployment (Carthage Visions)

## Artifacts

- `Dockerfile` — production API image built from `backend/`.
- `Dockerfile.web` — Vite production bundle served by nginx, with `/api` proxied to the API container.
- `Dockerfile.admin` / `admin-nginx.conf` — Blazor WASM admin published on its own hostname, with `/api` and `/uploads` proxied to the API container.
- `docker-compose.hostinger.yml` — full stack: SQL Server, API, web, admin, Caddy TLS reverse proxy.
- `Caddyfile` — automatic HTTPS for the chosen subdomain.
- `.env.hostinger.example` — secret **template only**. Real values belong in an untracked `.env.production` on the VPS.
- `schema.sql` — generated EF Core schema, including `CREATE DATABASE [CarthageVisions]`; applied once by the SSH deploy script on an empty database.
- `deploy-vps.ps1` — Windows PowerShell SSH deploy flow; derives an untracked `.env.production` from the ignored `.env.local` and never prints secrets.

## Required DNS

The final hostname is `carthage-visions.moustafahmed.com`; its DNS is controlled outside the
available Hostinger account, so it is reserved in `deploy/Caddyfile` and not yet active. Until
that domain is available, the public store is `https://carthage-visions.ithbat.cloud` and the
admin dashboard is `https://admin-cv.ithbat.cloud/admin`; both A records point to the VPS IPv4
address and both Let's Encrypt certificates are terminated by the host nginx. This VPS already
has a system nginx bound to host ports 80/443 for unrelated sites, so the compose project
publishes Caddy on `CV_EDGE_HTTP_PORT=8088` and `CV_EDGE_HTTPS_PORT=8443`, and the admin
container on `127.0.0.1:CV_ADMIN_HOST_PORT` (default `8090`). Once the final DNS is owned,
either place the subdomain behind the existing nginx front proxy or remap those host ports to
80/443 on a dedicated host. The admin must stay on its own hostname because the Blazor WASM
app uses `<base href="/" />`; mounting it under `/admin` would break `/_framework` and `/css`.

## Images

```powershell
docker build -f Dockerfile -t ghcr.io/mostafaahmed1/carthage-visions-api:latest .
docker build -f deploy/Dockerfile.web -t ghcr.io/mostafaahmed1/carthage-visions-web:latest .
docker build -f deploy/Dockerfile.admin -t ghcr.io/mostafaahmed1/carthage-visions-admin:latest .
docker push ghcr.io/mostafaahmed1/carthage-visions-api:latest
docker push ghcr.io/mostafaahmed1/carthage-visions-web:latest
docker push ghcr.io/mostafaahmed1/carthage-visions-admin:latest
```

## Hostinger VPS via SSH

The current Hostinger OS template does not support Docker Manager, but SSH key access and Docker are available. Run `./deploy/deploy-vps.ps1` from a Windows host. It uploads the working tree to `/var/www/carthage-visions`, writes an untracked `.env.production` from the ignored `.env.local`, fixes SQL Server data-directory ownership, starts SQL Server, applies `schema.sql` once on an empty database, then builds and starts the API, web, admin, and Caddy containers. The bootstrap owner email is supplied through `AdminBootstrap__Emails__0`; registering that email promotes the account to `Admin` immediately. No OS reinstall or destructive VPS recreation is performed.

If Docker Manager becomes available, the same compose file can be used as a project named `carthage-visions`; place the values from `.env.hostinger.example` in the project secret store. Relative volumes are under `deploy/data/` because paths are resolved from the compose file directory.

## API verification

```powershell
curl https://carthage-visions.ithbat.cloud/api/product?PageIndex=1&PageSize=1
curl https://carthage-visions.ithbat.cloud/payment-result
curl https://admin-cv.ithbat.cloud/api/product?PageIndex=1&PageSize=1
```

## Recorded Hostinger API state (2026-11-27)

- VPS `1301492` (`72.62.252.2`) is running.
- `vps_docker_list` returns `[VPS:2044] Currently installed operating system does not support Docker Manager` — Docker Manager is intentionally not used; direct SSH deployment is performed instead, so no OS template change is required.
- `dns_records_list` for `moustafahmed.com` returns `[DNS:4002] Customer does not own moustafahmed.com domain` — the DNS record for the final subdomain must be added at the registrar/account that controls `moustafahmed.com`.
- Domains owned by the API account: `ithbat.cloud`, `ahkam.cloud`, `ahkaam.cloud`.
- Temporary records `carthage-visions.ithbat.cloud` and `admin-cv.ithbat.cloud` both resolve to `72.62.252.2`; their Let's Encrypt certificates expire `2027-02-25` and are renewed by the host nginx proxy.

These are environment restrictions, not application defects. The compose/container artifacts above are ready for either restriction to be lifted.
