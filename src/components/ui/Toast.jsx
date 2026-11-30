import { AnimatePresence, motion } from 'framer-motion'
import { useTranslation } from 'react-i18next'
import { useToastStore } from '../../stores/toastStore'

function ToastIcon({ type }) {
  if (type === 'success') {
    return (
      <svg
        className="h-5 w-5 text-brass-deep"
        fill="none"
        viewBox="0 0 24 24"
        stroke="currentColor"
        strokeWidth={2}
        aria-hidden="true"
      >
        <path strokeLinecap="round" strokeLinejoin="round" d="M5 13l4 4L19 7" />
      </svg>
    )
  }

  if (type === 'error') {
    return (
      <svg
        className="h-5 w-5 text-terracotta"
        fill="none"
        viewBox="0 0 24 24"
        stroke="currentColor"
        strokeWidth={2}
        aria-hidden="true"
      >
        <circle cx="12" cy="12" r="9" />
        <line x1="12" y1="8" x2="12" y2="12" />
        <line x1="12" y1="16" x2="12.01" y2="16" />
      </svg>
    )
  }

  if (type === 'warning') {
    return (
      <svg
        className="h-5 w-5 text-brass"
        fill="none"
        viewBox="0 0 24 24"
        stroke="currentColor"
        strokeWidth={2}
        aria-hidden="true"
      >
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z"
        />
      </svg>
    )
  }

  return (
    <svg
      className="h-5 w-5 text-brass"
      fill="none"
      viewBox="0 0 24 24"
      stroke="currentColor"
      strokeWidth={2}
      aria-hidden="true"
    >
      <circle cx="12" cy="12" r="9" />
      <line x1="12" y1="16" x2="12" y2="12" />
      <line x1="12" y1="8" x2="12.01" y2="8" />
    </svg>
  )
}

export default function ToastContainer() {
  const toasts = useToastStore((state) => state.toasts)
  const removeToast = useToastStore((state) => state.removeToast)
  const { t } = useTranslation()

  return (
    <aside
      aria-label={t('a11y.notifications')}
      className="pointer-events-none fixed inset-x-4 top-4 z-[9999] flex flex-col items-center gap-2 sm:inset-x-auto sm:top-6 sm:end-6 sm:items-end"
    >
      <AnimatePresence>
        {toasts.map((toast) => (
          <motion.div
            key={toast.id}
            layout
            initial={{ opacity: 0, y: -20, scale: 0.95 }}
            animate={{ opacity: 1, y: 0, scale: 1 }}
            exit={{ opacity: 0, y: -15, scale: 0.95 }}
            transition={{ duration: 0.2 }}
            role={toast.type === 'error' ? 'alert' : 'status'}
            className="pointer-events-auto flex w-full max-w-sm items-start gap-3 rounded-xl border border-ink/10 bg-ivory/95 p-4 shadow-lg backdrop-blur-md"
          >
            <div className="shrink-0 pt-0.5">
              <ToastIcon type={toast.type} />
            </div>

            <div className="min-w-0 flex-1 text-start">
              {toast.title && (
                <h4 className="font-sans text-xs font-semibold uppercase tracking-wider text-ink">
                  {toast.title}
                </h4>
              )}
              <p className="font-sans text-sm text-ink/85">{toast.message}</p>
            </div>

            <button
              type="button"
              onClick={() => removeToast(toast.id)}
              className="shrink-0 p-1 text-ink/40 transition hover:text-ink focus:outline-none focus-visible:ring-2 focus-visible:ring-brass"
              aria-label={t('a11y.dismissNotification')}
            >
              <svg
                className="h-4 w-4"
                fill="none"
                viewBox="0 0 24 24"
                stroke="currentColor"
                strokeWidth={2}
                aria-hidden="true"
              >
                <path strokeLinecap="round" strokeLinejoin="round" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </motion.div>
        ))}
      </AnimatePresence>
    </aside>
  )
}
