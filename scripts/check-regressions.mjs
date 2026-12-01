import { existsSync, readFileSync, readdirSync, statSync } from 'node:fs'
import { extname, join, relative, resolve } from 'node:path'

const root = process.cwd()
const problems = []
const extensions = new Set(['.js', '.jsx', '.mjs', '.razor', '.cs', '.html', '.json'])
const skipped = new Set(['node_modules', 'dist', 'obj', 'bin', 'wwwroot', 'css', 'lib', '.git'])

const sources = []
const walk = (dir) => {
  if (!existsSync(dir)) return
  for (const entry of readdirSync(dir)) {
    const full = join(dir, entry)
    if (statSync(full).isDirectory()) {
      if (!skipped.has(entry)) walk(full)
      continue
    }
    if (!extensions.has(extname(entry))) continue
    // appsettings carry this API's own callback URLs; ADR-009 covers code paths.
    if (/^appsettings.*\.json$/i.test(entry)) continue
    sources.push({ rel: relative(root, full).replace(/\\/g, '/'), text: readFileSync(full, 'utf8') })
  }
}
walk(resolve(root, 'src'))
walk(resolve(root, 'backend'))
walk(resolve(root, 'deploy'))
sources.push({ rel: 'index.html', text: readFileSync(resolve(root, 'index.html'), 'utf8') })
sources.push({
  rel: 'backend/ECommerceApp.WebSite/wwwroot/index.html',
  text: readFileSync(resolve(root, 'backend/ECommerceApp.WebSite/wwwroot/index.html'), 'utf8'),
})

const forbidden = [
  ['handoff endpoint', /\/api\/handoff\/consume/i],
  ['postMessage', /\bpostMessage\s*\(/i],
  ['ticket in query', /[?&][^'"\s]*(?:ticket|session_?ticket|cv_?sid|access_?token|refresh_?token)=/i],
  ['ticket in fragment', /#[^'"\s]*(?:ticket|session_?ticket|cv_?sid|access_?token|refresh_?token)=/i],
  ['seed manifest', /seed[-_]?manifest/i],
  ['external API host', /https?:\/\/[^\s'"`]+\/api\//i],
]
for (const source of sources) {
  for (const [label, pattern] of forbidden) {
    if (pattern.test(source.text)) problems.push(`${source.rel}: ${label}`)
  }
}

if (existsSync(resolve(root, 'deploy/seed-manifest.json'))) {
  problems.push('deploy/seed-manifest.json exists')
}

// A stored bearer must never be replayed on the session or trust-event reads.
const clientSource = sources.find((source) => source.rel === 'src/api/client.js')?.text ?? ''
const requestSession = clientSource.match(/const requestSession = async[\s\S]*?\n\}/)?.[0] ?? ''
if (!requestSession) {
  problems.push('src/api/client.js: requestSession is missing')
} else if (/Authorization|Bearer/i.test(requestSession)) {
  problems.push('src/api/client.js: requestSession replays a bearer')
}

const handler = sources.find(
  (source) => source.rel === 'backend/ECommerceApp.WebSite/Helpers/AuthHttpClientHandler.cs',
)?.text ?? ''
const authSkip = handler.indexOf('/api/Auth/')
const bearer = handler.search(/new AuthenticationHeaderValue\s*\(\s*"Bearer"/)
if (authSkip < 0 || bearer < 0 || authSkip > bearer) {
  problems.push('AuthHttpClientHandler.cs: bearer is attached before the auth-endpoint bypass')
}

// Sign-out must revoke the HttpOnly cookie row itself, not only the cached
// bearer. Both clients must reach the cookie-only session revoke endpoint.
const authController = sources.find(
  (source) => source.rel === 'backend/ECommerceApp.API/Controllers/AuthController.cs',
)?.text ?? ''
const authStore = sources.find((source) => source.rel === 'src/stores/authStore.js')?.text ?? ''
const authClient = sources.find(
  (source) =>
    source.rel === 'backend/ECommerceApp.WebSite/Services/Auth/AuthClientService.cs',
)?.text ?? ''

if (!/\[HttpPost\("session\/revoke"\)\]/.test(authController)) {
  problems.push('AuthController.cs: cookie-only session/revoke endpoint is missing')
}
if (!/revokeSession\s*\(/.test(authStore)) {
  problems.push('authStore.js: sign-out does not call revokeSession')
}
if (!/ApiRoutes\.Auth\.SessionRevoke/.test(authClient)) {
  problems.push('AuthClientService.cs: sign-out does not call SessionRevoke')
}

if (problems.length) {
  console.error('Regression guard failed:')
  problems.forEach((problem) => console.error(`- ${problem}`))
  process.exit(1)
}

console.log('Regression guard passed: no handoff, ticket, postMessage, replayed bearer or external API host.')
