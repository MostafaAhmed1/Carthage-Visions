import { StrictMode, useEffect, useState } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router-dom'
import App from './App'
import { applySessionLanguage } from './i18n'
import { useAuthStore } from './stores/authStore'
import { fetchTrustEvent, getSessionSnapshot } from './api/client'
import { startSessionLifecycle } from './api/sessionLifecycle'

import './styles/fonts.css'
import './styles/index.css'

window.addEventListener('cv_session_verified', (event) => {
  if (!event.detail) return
  applySessionLanguage(event.detail)
  fetchTrustEvent(event.detail.requestId)
})

function Root() {
  const isHydrating = useAuthStore((state) => state.isHydrating)
  const [trustShell, setTrustShell] = useState(true)

  useEffect(() => {
    if (!isHydrating) {
      document.getElementById('cv-trust-shell')?.remove()
      setTrustShell(false)
    }
  }, [isHydrating])

  if (trustShell) return null

  return (
    <BrowserRouter>
      <App />
    </BrowserRouter>
  )
}

// Any DOM edit to the signed values drops every derived state in this frame.
if (typeof window !== 'undefined') {
  const observer = new window.MutationObserver(() => {
    const signed = document.documentElement.dataset.cvSession || ''
    const expected = getSessionSnapshot()?.revision || ''
    if (expected && signed !== expected) {
      document.documentElement.classList.add('cv-untrusted')
      document.querySelectorAll('[data-cv-signed]').forEach((node) => node.remove())
      // Green is a derived state too: it disappears with the signed value.
      document.querySelectorAll('[class*="green"]').forEach((node) => {
        node.style.display = 'none'
      })
      useAuthStore.setState({ isAuthenticated: false })
    }
  })
  observer.observe(document.documentElement, {
    attributes: true,
    attributeFilter: ['data-cv-session', 'data-trust', 'dir'],
  })
}

// Identity is never trusted from storage: hydrate from the signed session row.
useAuthStore.getState().hydrateSession()
startSessionLifecycle()

createRoot(document.getElementById('root')).render(
  <StrictMode>
    <Root />
  </StrictMode>,
)
