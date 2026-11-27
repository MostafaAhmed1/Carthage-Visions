import { Component } from 'react'
import { Link } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import Button from '../ui/Button'
import WhatsAppButton from '../cta/WhatsAppButton'
import { paths } from '../../lib/paths'
import { track } from '../../lib/analytics'

/**
 * Calm, on-brand recovery for a failed subtree. Passing `fallback` keeps the
 * silent-degradation contract used by the 3D hero; without one the boundary
 * offers reload, home and WhatsApp instead of a blank page.
 */
function RecoveryScreen({ error, reset }) {
  const { t } = useTranslation()

  return (
    <div
      role="alert"
      aria-live="assertive"
      className="mx-auto flex min-h-[50vh] max-w-xl flex-col items-center justify-center px-6 py-16 text-center"
    >
      <span className="grid h-12 w-12 place-items-center rounded-full bg-sand text-lg text-brass" aria-hidden="true">
        !
      </span>
      <h1 className="mt-6 font-display text-2xl text-ink">{t('errors.title')}</h1>
      <p className="mt-3 text-sm leading-relaxed text-ink/60">{t('errors.body')}</p>

      <div className="mt-7 flex flex-wrap justify-center gap-2">
        <Button type="button" variant="ink" size="sm" onClick={() => window.location.reload()}>
          {t('errors.reload')}
        </Button>
        <Button as={Link} to={paths.home} variant="outline" size="sm" onClick={reset}>
          {t('errors.home')}
        </Button>
        <WhatsAppButton
          source="error_boundary"
          context={t('wa.contexts.support')}
          page={t('wa.pages.contact')}
          label={t('errors.whatsapp')}
          variant="ghost"
          size="sm"
        />
      </div>

      {import.meta.env.DEV && error?.message ? (
        <p dir="ltr" className="mt-6 max-w-full truncate font-mono text-[0.6875rem] text-ink/40">
          {error.message}
        </p>
      ) : null}
    </div>
  )
}

export default class ErrorBoundary extends Component {
  constructor(props) {
    super(props)
    this.state = { failed: false, error: null }
    this.reset = this.reset.bind(this)
  }

  static getDerivedStateFromError(error) {
    return { failed: true, error }
  }

  componentDidCatch(error, info) {
    // No raw error text leaves the browser: only the placement is measured.
    track('error_boundary', { source: this.props.source ?? 'unknown' })
    this.props.onError?.(error, info)
    if (import.meta.env.DEV) {
      console.warn(`[${this.props.source ?? 'component'}] rendering fell back:`, error?.message)
    }
  }

  componentDidUpdate(previousProps) {
    if (!this.state.failed || !this.props.resetKeys) return
    const before = previousProps.resetKeys ?? []
    const after = this.props.resetKeys
    const changed =
      before.length !== after.length || before.some((value, index) => value !== after[index])
    if (changed) this.reset()
  }

  reset() {
    this.setState({ failed: false, error: null })
  }

  render() {
    if (!this.state.failed) return this.props.children

    if (this.props.fallback) {
      return typeof this.props.fallback === 'function'
        ? this.props.fallback({ error: this.state.error, reset: this.reset })
        : this.props.fallback
    }

    return <RecoveryScreen error={this.state.error} reset={this.reset} />
  }
}
