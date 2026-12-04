param(
  [string]$Repo = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path,
  [string]$VmHost = 'root@72.62.252.2',
  [string]$SshKey = (Join-Path $env:USERPROFILE '.ssh\id_ed25519_vps_current')
)

$ErrorActionPreference = 'Stop'
$tmp = Join-Path ([System.IO.Path]::GetTempPath()) 'carthage-visions-deploy'
$src = Join-Path $tmp 'carthage-visions-src.tgz'
$envFile = Join-Path $tmp '.env.production'
$remoteDir = '/var/www/carthage-visions'

function Invoke-Remote {
  param([string[]]$SshArgs)
  $prev = $ErrorActionPreference
  $ErrorActionPreference = 'Continue'
  try {
    $out = & ssh @SshArgs 2>&1 | ForEach-Object { "$_" }
    $code = $LASTEXITCODE
  } finally {
    $ErrorActionPreference = $prev
  }
  # Write-Host keeps the log on the console without polluting this
  # function's output stream, so `return $code` stays a plain number.
  $out | ForEach-Object { Write-Host "$_" }
  return $code
}

function Invoke-Scp {
  param([string[]]$ScpArgs)
  $prev = $ErrorActionPreference
  $ErrorActionPreference = 'Continue'
  try {
    $out = & scp @ScpArgs 2>&1 | ForEach-Object { "$_" }
    $code = $LASTEXITCODE
  } finally {
    $ErrorActionPreference = $prev
  }
  $out | ForEach-Object { Write-Host "$_" }
  return $code
}

New-Item -ItemType Directory -Force -Path $tmp | Out-Null

# Build a source archive from the working tree, excluding all local secrets and build output.
& tar.exe --exclude='./.git' --exclude='./artifacts' --exclude='./node_modules' --exclude='./web/node_modules' --exclude='./dist' --exclude='./.env.local' --exclude='./.env' --exclude='./backend/*/bin' --exclude='./backend/*/obj' -czf $src -C $Repo .
if ($LASTEXITCODE -ne 0) { throw "Source archive failed with exit code $LASTEXITCODE" }

# Derive production env from the untracked local config; never print or commit these values.
$values = @{}
foreach ($line in Get-Content (Join-Path $Repo '.env.local')) {
  if (-not $line -or $line.StartsWith('#') -or $line -notmatch '=') { continue }
  $parts = $line -split '=', 2
  $values[$parts[0]] = $parts[1]
}
$values['COMPOSE_PROJECT_NAME'] = 'carthage-visions'
$values['CV_EDGE_HTTP_PORT'] = '8088'
$values['CV_EDGE_HTTPS_PORT'] = '8443'
$values['CV_ADMIN_HOST_PORT'] = '8090'
$values['ADMIN_BASE_URL'] = 'https://admin-cv.ithbat.cloud/'
$values['AdminBootstrap__Emails__0'] = 'owner@carthage-visions.ithbat.cloud'
$values['ConnectionStrings__DefaultConnection'] = 'Server=db,1433;Database=CarthageVisions;User Id=sa;Password=' + $values['MSSQL_SA_PASSWORD'] + ';TrustServerCertificate=True;MultipleActiveResultSets=True'
$values['AmwalPay__UseTestEnvironment'] = 'true'
$values['APIBaseUrl'] = 'https://carthage-visions.ithbat.cloud/'
$values['WebsiteBaseUrl'] = 'https://carthage-visions.ithbat.cloud/'
$values.Remove('Cors__AllowedOrigins__0')
$values.Remove('Cors__AllowedOrigins__1')
$values.Remove('Cors__AllowedOrigins__2')
$values.Remove('Cors__AllowedOrigins__3')
$values['Cors__AllowedOrigins__0'] = 'https://carthage-visions.ithbat.cloud'
$values['Cors__AllowedOrigins__1'] = 'http://72.62.252.2:8088'
$values['Cors__AllowedOrigins__2'] = 'https://admin-cv.ithbat.cloud'
$values['AmwalPay__ReturnUrl'] = 'https://carthage-visions.ithbat.cloud/payment-result'
$values['AmwalPay__CancelUrl'] = 'https://carthage-visions.ithbat.cloud/checkout'
$values['VITE_API_BASE_URL'] = '/api'
$lines = @()
foreach ($k in ($values.Keys | Sort-Object)) {
  $escaped = $values[$k].Replace('\', '\\').Replace('"', '\"')
  $lines += "$k=`"$escaped`""
}
[System.IO.File]::WriteAllText($envFile, ($lines -join "`n") + "`n", (New-Object System.Text.UTF8Encoding($false)))

$sshCode = Invoke-Remote @('-i', $SshKey, '-o', 'StrictHostKeyChecking=accept-new', $VmHost, "mkdir -p ${remoteDir}/deploy")
if ($sshCode -ne 0) { throw "Remote directory creation failed with exit code $sshCode" }

$scpCode = Invoke-Scp @('-i', $SshKey, '-o', 'StrictHostKeyChecking=accept-new', $src, "${VmHost}:/tmp/carthage-visions-src.tgz")
if ($scpCode -ne 0) { throw "Source upload failed with exit code $scpCode" }
$scpCode = Invoke-Scp @('-i', $SshKey, '-o', 'StrictHostKeyChecking=accept-new', $envFile, "${VmHost}:${remoteDir}/.env.production")
if ($scpCode -ne 0) { throw "Environment upload failed with exit code $scpCode" }

$remote = @'
set -e
REMOTE_DIR=/var/www/carthage-visions
cd "$REMOTE_DIR"

# The uploaded tree is authoritative. Remove stale files from earlier builds
# (deleted pages must not survive in the next publish), while preserving only
# the uploaded environment file and persistent deployment data.
find "$REMOTE_DIR" -mindepth 1 -maxdepth 1 ! -name '.env.production' ! -name 'deploy' -exec rm -rf {} +
find "$REMOTE_DIR/deploy" -mindepth 1 -maxdepth 1 ! -name 'data' -exec rm -rf {} +

tar -xzf /tmp/carthage-visions-src.tgz -C "$REMOTE_DIR"

# Remove a stale project name left by an earlier failed deploy, then recreate the stack.
docker compose -p carthage-visions-local --env-file .env.production -f deploy/docker-compose.hostinger.yml down || true
docker compose --env-file .env.production -f deploy/docker-compose.hostinger.yml down
mkdir -p deploy/data/mssql deploy/data/uploads deploy/data/caddy deploy/data/caddy-config
chown -R 10001:0 deploy/data/mssql
docker compose --env-file .env.production -f deploy/docker-compose.hostinger.yml up -d db
DB_CONTAINER=$(docker compose --env-file .env.production -f deploy/docker-compose.hostinger.yml ps -q db)
ATTEMPT=0
until [ "$(docker inspect -f '{{.State.Health.Status}}' "$DB_CONTAINER")" = "healthy" ]; do
  ATTEMPT=$((ATTEMPT + 1))
  if [ "$ATTEMPT" -gt 120 ]; then
    echo "DATABASE_HEALTH_TIMEOUT"
    docker logs --tail 50 "$DB_CONTAINER"
    exit 30
  fi
  sleep 2
done

DB_EXISTS=$(docker exec "$DB_CONTAINER" sh -c '/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -h -1 -Q "SET NOCOUNT ON; SELECT CASE WHEN DB_ID(N'"'"'CarthageVisions'"'"') IS NULL THEN 0 ELSE 1 END" | tr -d "[:space:]"')
TABLE_COUNT=0
if [ "$DB_EXISTS" = "1" ]; then
  TABLE_COUNT=$(docker exec "$DB_CONTAINER" sh -c '/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -h -1 -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM CarthageVisions.sys.tables" | tr -d "[:space:]"')
fi
if [ "$DB_EXISTS" != "1" ] || [ "$TABLE_COUNT" = "0" ]; then
  docker exec -i "$DB_CONTAINER" sh -c '/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -i /dev/stdin' < "$REMOTE_DIR/deploy/schema.sql"
fi

# Existing databases need the Sessions table too; this script is idempotent.
docker exec -i "$DB_CONTAINER" sh -c '/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -i /dev/stdin' < "$REMOTE_DIR/deploy/sessions-up.sql"

# Owner notification settings are additive and safe to reapply.
docker exec -i "$DB_CONTAINER" sh -c '/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -i /dev/stdin' < "$REMOTE_DIR/deploy/store-settings-email-up.sql"

# Owner analytics settings (GA4 + Meta Pixel/CAPI) are additive and safe to reapply.
docker exec -i "$DB_CONTAINER" sh -c '/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -i /dev/stdin' < "$REMOTE_DIR/deploy/analytics-settings-up.sql"

# Owner contact channels are additive and safe to reapply.
docker exec -i "$DB_CONTAINER" sh -c '/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -i /dev/stdin' < "$REMOTE_DIR/deploy/contact-settings-up.sql"

docker compose --env-file .env.production -f deploy/docker-compose.hostinger.yml up -d --build
docker compose --env-file .env.production -f deploy/docker-compose.hostinger.yml ps
EDGE_HTTP_PORT=8088
READY=0
ATTEMPT=0
until [ "$READY" = "1" ]; do
  ATTEMPT=$((ATTEMPT + 1))
  if curl -fsS "http://127.0.0.1:${EDGE_HTTP_PORT}/api/product?PageIndex=1&PageSize=1" >/dev/null; then
    READY=1
    break
  fi
  if [ "$ATTEMPT" -gt 30 ]; then
    echo "EDGE_READY_TIMEOUT"
    docker logs --tail 40 carthage-visions-api-1
    exit 40
  fi
  sleep 2
done
curl -fsS "http://127.0.0.1:${EDGE_HTTP_PORT}/api/product?PageIndex=1&PageSize=1" | head -c 200
echo
curl -fsS "http://127.0.0.1:${EDGE_HTTP_PORT}/" | head -c 120
echo
'@

$remote = $remote -replace "`r`n", "`n"
$scriptFile = Join-Path $tmp 'deploy.sh'
[System.IO.File]::WriteAllText($scriptFile, $remote, (New-Object System.Text.UTF8Encoding($false)))
$scpCode = Invoke-Scp @('-i', $SshKey, '-o', 'StrictHostKeyChecking=accept-new', $scriptFile, "${VmHost}:/tmp/cv-deploy.sh")
if ($scpCode -ne 0) { throw "Remote script upload failed with exit code $scpCode" }
$sshCode = Invoke-Remote @('-i', $SshKey, '-o', 'StrictHostKeyChecking=accept-new', $VmHost, 'bash /tmp/cv-deploy.sh')
if ($sshCode -ne 0) { throw "Remote deployment failed with exit code $sshCode" }

Remove-Item -LiteralPath $src, $envFile, $scriptFile -Force -ErrorAction SilentlyContinue
Write-Output 'DEPLOY_COMPLETE'
