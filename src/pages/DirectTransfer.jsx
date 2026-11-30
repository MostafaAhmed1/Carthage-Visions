import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useTranslation } from 'react-i18next'
import Seo from '../components/layout/Seo'
import Breadcrumbs from '../components/layout/Breadcrumbs'
import Container from '../components/ui/Container'
import Button from '../components/ui/Button'
import ApiImage from '../components/ui/ApiImage'
import directTransferApi from '../api/directTransfer'
import ordersApi from '../api/orders'
import { formatPrice } from '../utils/currency'
import { paths } from '../lib/paths'
import shop from '../config/shop'

const MAX_FILE_BYTES = 5 * 1024 * 1024
const ALLOWED_TYPES = ['image/jpeg', 'image/png', 'image/webp']

export default function DirectTransfer() {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const { orderId } = useParams()
  const queryClient = useQueryClient()

  const [walletId, setWalletId] = useState('')
  const [amount, setAmount] = useState('')
  const [notes, setNotes] = useState('')
  const [file, setFile] = useState(null)
  const [previewUrl, setPreviewUrl] = useState('')
  const [localError, setLocalError] = useState('')
  const [copiedId, setCopiedId] = useState('')
  const [submitted, setSubmitted] = useState(false)

  const orderQuery = useQuery({
    queryKey: ['orders', 'detail', orderId],
    queryFn: () => ordersApi.getOrder(orderId),
    enabled: Boolean(orderId),
    retry: 1,
  })

  const walletsQuery = useQuery({
    queryKey: ['wallets', 'active'],
    queryFn: directTransferApi.getActiveWallets,
    retry: 1,
  })

  const proofQuery = useQuery({
    queryKey: ['direct-transfer-proof', orderId],
    queryFn: () => directTransferApi.getProofByOrderId(orderId),
    enabled: submitted && Boolean(orderId),
    retry: 0,
  })

  const wallets = walletsQuery.data || []
  const order = orderQuery.data

  useEffect(() => {
    if (order?.totalAmount !== undefined && !amount) {
      setAmount(String(order.totalAmount))
    }
  }, [order?.totalAmount, amount])

  useEffect(() => {
    if (!file) {
      setPreviewUrl('')
      return undefined
    }
    const url = URL.createObjectURL(file)
    setPreviewUrl(url)
    return () => URL.revokeObjectURL(url)
  }, [file])

  useEffect(() => {
    if (!walletId && wallets.length) setWalletId(wallets[0].id)
  }, [wallets, walletId])

  const submitProof = useMutation({
    mutationFn: (formData) => directTransferApi.submitProof(formData),
    onSuccess: async () => {
      setSubmitted(true)
      setLocalError('')
      await queryClient.invalidateQueries({ queryKey: ['direct-transfer-proof', orderId] })
    },
    onError: (error) => setLocalError(error?.message || t('directTransfer.walletsLoadError')),
  })

  const handleFile = (event) => {
    const selected = event.target.files?.[0] || null
    if (!selected) {
      setFile(null)
      return
    }
    const valid =
      selected.size <= MAX_FILE_BYTES &&
      (ALLOWED_TYPES.includes(selected.type) ||
        /\.(jpe?g|png|webp)$/i.test(selected.name))
    if (!valid) {
      setFile(null)
      setLocalError(t('directTransfer.invalidFile'))
      return
    }
    setLocalError('')
    setFile(selected)
  }

  const handleSubmit = async (event) => {
    event.preventDefault()
    if (!walletId) {
      setLocalError(t('directTransfer.walletRequired'))
      return
    }
    if (!amount || Number(amount) <= 0) {
      setLocalError(t('directTransfer.amountRequired'))
      return
    }
    if (!file) {
      setLocalError(t('directTransfer.invalidFile'))
      return
    }

    const formData = new FormData()
    formData.append('OrderId', orderId)
    formData.append('WalletId', walletId)
    formData.append('Amount', String(Number(amount)))
    formData.append('CustomerNotes', notes.trim())
    formData.append('proofImage', file)

    try {
      await submitProof.mutateAsync(formData)
    } catch {
      // Shared client already surfaces the Arabic server error.
    }
  }

  const copyWallet = async (wallet) => {
    try {
      await navigator.clipboard.writeText(wallet.address)
      setCopiedId(wallet.id)
    } catch {
      setLocalError(t('directTransfer.copyFailed'))
    }
  }

  const proof = proofQuery.data
  const proofStatusLabel = (status) => {
    if (status === 'Completed') return t('directTransfer.completed')
    if (status === 'Failed' || status === 'Rejected') return t('directTransfer.failed')
    return t('directTransfer.pending')
  }

  const isLoading = orderQuery.isLoading || walletsQuery.isLoading

  return (
    <>
      <Seo title={`${t('directTransfer.title')} | ${shop.brand.name[lang]}`} path={paths.directTransfer(orderId)} noindex />

      <Container className="pb-section pt-[calc(var(--header-h)+2.5rem)]">
        <Breadcrumbs
          items={[
            { label: t('common.home'), to: paths.home },
            { label: t('checkout.title'), to: paths.checkout },
            { label: t('directTransfer.title') },
          ]}
        />

        <div className="mt-8">
          <span className="eyebrow text-ink/55">{shop.brand.name[lang]}</span>
          <h1 className="mt-2 text-display-md">{t('directTransfer.title')}</h1>
          <p className="mt-3 max-w-xl text-sm leading-relaxed text-ink/65">{t('directTransfer.intro')}</p>
        </div>

        {isLoading ? (
          <div className="mt-10 h-72 animate-pulse rounded-card bg-sand/30" />
        ) : orderQuery.isError || walletsQuery.isError ? (
          <div className="mt-10 rounded-card border border-terracotta/30 bg-terracotta/5 p-6 text-sm text-terracotta">
            <p>{t('directTransfer.orderLoadError')}</p>
            <button
              type="button"
              onClick={() => {
                orderQuery.refetch()
                walletsQuery.refetch()
              }}
              className="mt-3 text-xs underline"
            >
              {t('directTransfer.retry')}
            </button>
          </div>
        ) : (
          <div className="mt-10 grid gap-8 lg:grid-cols-12">
            <section className="lg:col-span-7">
              <h2 className="font-display text-lg text-ink">{t('directTransfer.walletsTitle')}</h2>
              <div className="mt-5 grid gap-3 sm:grid-cols-2">
                {wallets.map((wallet) => (
                  <button
                    key={wallet.id}
                    type="button"
                    onClick={() => setWalletId(wallet.id)}
                    className={`rounded-xl border p-4 text-start transition ${
                      walletId === wallet.id
                        ? 'border-brass-deep bg-brass/10'
                        : 'border-ink/10 bg-ivory hover:border-ink/30'
                    }`}
                  >
                    <span className="block text-sm font-medium text-ink">{wallet.name}</span>
                    <span dir="ltr" className="mt-2 block break-all text-xs text-ink/60">
                      {wallet.address}
                    </span>
                    <span
                      role="button"
                      tabIndex={0}
                      onClick={(event) => {
                        event.stopPropagation()
                        copyWallet(wallet)
                      }}
                      onKeyDown={(event) => {
                        if (event.key === 'Enter' || event.key === ' ') {
                          event.preventDefault()
                          event.stopPropagation()
                          copyWallet(wallet)
                        }
                      }}
                      className="mt-3 inline-block text-xs text-brass-deep underline"
                    >
                      {copiedId === wallet.id ? t('directTransfer.copied') : t('directTransfer.copy')}
                    </span>
                  </button>
                ))}
              </div>

              {submitted && (
                <div className="mt-6 rounded-card border border-brass-deep/30 bg-brass-deep/5 p-6">
                  <h2 className="font-display text-lg text-ink">{t('directTransfer.successTitle')}</h2>
                  <p className="mt-2 text-sm leading-relaxed text-ink/65">{t('directTransfer.successBody')}</p>
                  <p className="mt-4 text-xs text-ink/60">
                    {t('directTransfer.proofStatus')}: {proof ? proofStatusLabel(proof.status) : t('directTransfer.pending')}
                  </p>
                  <Button as={Link} to={paths.order(orderId)} variant="ink" size="sm" className="mt-5">
                    {t('directTransfer.viewOrder')}
                  </Button>
                </div>
              )}
            </section>

            <aside className="h-fit rounded-card border border-ink/10 bg-sand/25 p-6 lg:col-span-5">
              <h2 className="font-display text-lg text-ink">{t('directTransfer.title')}</h2>
              {order && (
                <p dir="ltr" className="mt-3 text-xs text-ink/60">
                  {order.orderNumber || order.id} — {formatPrice(order.totalAmount, lang)}
                </p>
              )}

              <form onSubmit={handleSubmit} className="mt-6 space-y-4">
                <label className="block text-xs text-ink/65">
                  {t('directTransfer.walletLabel')}
                  <select
                    value={walletId}
                    onChange={(event) => setWalletId(event.target.value)}
                    className="mt-1 w-full rounded-lg border border-ink/15 bg-white/80 px-3 py-2 text-sm text-ink outline-none focus:border-brass-deep"
                  >
                    <option value="">—</option>
                    {wallets.map((wallet) => (
                      <option key={wallet.id} value={wallet.id}>
                        {wallet.name}
                      </option>
                    ))}
                  </select>
                </label>

                <label className="block text-xs text-ink/65">
                  {t('directTransfer.amountLabel')}
                  <input
                    type="number"
                    min="0"
                    step="0.001"
                    dir="ltr"
                    value={amount}
                    onChange={(event) => setAmount(event.target.value)}
                    className="mt-1 w-full rounded-lg border border-ink/15 bg-white/80 px-3 py-2 text-sm text-ink outline-none focus:border-brass-deep"
                  />
                </label>

                <label className="block text-xs text-ink/65">
                  {t('directTransfer.fileLabel')}
                  <input
                    type="file"
                    accept=".jpg,.jpeg,.png,.webp,image/jpeg,image/png,image/webp"
                    onChange={handleFile}
                    className="mt-1 w-full text-xs text-ink"
                  />
                  <span className="mt-1 block text-[0.6875rem] text-ink/50">{t('directTransfer.fileHint')}</span>
                </label>

                {previewUrl && (
                  <ApiImage src={previewUrl} alt="" className="h-28 w-full rounded-lg" />
                )}

                <label className="block text-xs text-ink/65">
                  {t('directTransfer.notesLabel')}
                  <textarea
                    rows="3"
                    value={notes}
                    onChange={(event) => setNotes(event.target.value)}
                    className="mt-1 w-full rounded-lg border border-ink/15 bg-white/80 px-3 py-2 text-sm text-ink outline-none focus:border-brass-deep"
                  />
                </label>

                {localError && <p className="text-xs text-terracotta">{localError}</p>}

                <Button
                  type="submit"
                  variant="ink"
                  size="md"
                  className="w-full"
                  disabled={submitProof.isPending || submitted}
                >
                  {submitProof.isPending ? t('directTransfer.submitting') : t('directTransfer.submit')}
                </Button>
              </form>
            </aside>
          </div>
        )}
      </Container>
    </>
  )
}
