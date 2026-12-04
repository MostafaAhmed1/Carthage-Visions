import { useEffect, useMemo, useRef, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import { motion } from 'framer-motion'
import Seo from '../components/layout/Seo'
import Container from '../components/ui/Container'
import Section from '../components/ui/Section'
import Button from '../components/ui/Button'
import ApiImage from '../components/ui/ApiImage'
import Accordion from '../components/ui/Accordion'
import WhatsAppButton from '../components/cta/WhatsAppButton'
import ClosingBand from '../components/cta/ClosingBand'
import Testimonials from '../components/home/Testimonials'
import EmptyState from '../components/ui/EmptyState'
import { ArrowIcon, CheckIcon } from '../components/ui/Icons'
import { useProductsQuery } from '../hooks/useProductsQuery'
import { useCartController } from '../hooks/useCartController'
import { track } from '../lib/analytics'
import { buildWhatsAppLink } from '../lib/whatsapp'
import { localizedName } from '../utils/localized'
import { formatPrice } from '../utils/currency'
import { effectivePrice } from '../utils/pricing'
import { collectionSchema } from '../lib/seoSchema'
import { paths } from '../lib/paths'
import { scrollToId } from '../lib/scroll'
import shop from '../config/shop'

const newRequestId = () =>
  globalThis.crypto?.randomUUID?.() ?? `${Date.now()}-${Math.random().toString(36).slice(2)}`

/**
 * Paid-traffic landing page (/offer): one promise, live catalogue picks, one
 * order box. No fake urgency, no invented numbers — the offer is the free
 * survey + neat install + app setup, all confirmed. Full-funnel tracking:
 * ViewContent → Lead / InitiateCheckout → Purchase (checkout + CAPI).
 */
export default function Offer() {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const navigate = useNavigate()
  const { addItem } = useCartController()

  const { data: productData, isLoading, isError, refetch } = useProductsQuery({ pageSize: 6 })
  const picks = useMemo(() => (productData?.items || []).slice(0, 3), [productData])

  const [selectedId, setSelectedId] = useState(null)
  const selected = picks.find((p) => p.id === selectedId) || picks[0] || null
  const selectedPrice = effectivePrice(selected)

  const [name, setName] = useState('')
  const [phone, setPhone] = useState('')
  const [city, setCity] = useState('')
  const [qty, setQty] = useState(1)
  const [errors, setErrors] = useState({})
  const [submitting, setSubmitting] = useState(false)
  const viewedRef = useRef(false)

  // Keep the radio selection valid when live data arrives.
  useEffect(() => {
    if (!selectedId && picks.length) setSelectedId(picks[0].id)
  }, [picks, selectedId])

  // Funnel top: Meta ViewContent with real ids and value.
  useEffect(() => {
    if (viewedRef.current || !picks.length) return
    viewedRef.current = true
    track('view_item', {
      source: 'funnel_offer',
      content_ids: picks.map((p) => String(p.id)),
      value: picks.reduce((sum, p) => sum + (Number(effectivePrice(p)) || 0), 0),
      currency: 'OMR',
    })
  }, [picks])

  const faqItems = ['one', 'two', 'three', 'four'].map((key) => ({
    q: t(`funnel.faq.${key}.q`),
    a: t(`funnel.faq.${key}.a`),
  }))

  const jsonLd = useMemo(() => {
    if (!picks.length) return null
    return collectionSchema({
      name: t('funnel.seoTitle'),
      description: t('funnel.seoDesc'),
      url: `${shop.siteUrl}${paths.offer}`,
      items: picks.map((product) => ({ ...product, localizedName: localizedName(product, lang) })),
      lang,
    })
  }, [picks, t, lang])

  const validate = () => {
    const next = {}
    if (name.trim().length < 2) next.name = t('funnel.nameError')
    if (String(phone).replace(/[^\d]/g, '').length < 7) next.phone = t('funnel.phoneError')
    if (city.trim().length < 2) next.city = t('funnel.cityError')
    setErrors(next)
    return Object.keys(next).length === 0
  }

  const orderLines = () => {
    const productName = selected ? localizedName(selected, lang) : ''
    const total = selectedPrice ? selectedPrice * Math.max(1, qty) : null
    const lines =
      lang === 'ar'
        ? [
            `طلب جديد من صفحة العرض:`,
            `• المنتج: ${productName}`,
            `• الكمية: ${Math.max(1, qty)}`,
            total ? `• الإجمالي التقريبي: ${formatPrice(total, lang)}` : null,
            `• الاسم: ${name.trim()}`,
            `• الهاتف: ${phone.trim()}`,
            `• المدينة: ${city.trim()}`,
          ]
        : [
            `New order from the offer page:`,
            `• Product: ${productName}`,
            `• Quantity: ${Math.max(1, qty)}`,
            total ? `• Approx. total: ${formatPrice(total, lang)}` : null,
            `• Name: ${name.trim()}`,
            `• Phone: ${phone.trim()}`,
            `• City: ${city.trim()}`,
          ]
    return lines.filter(Boolean).join('\n')
  }

  const handleWhatsAppOrder = () => {
    if (!validate() || !selected) return
    setSubmitting(true)
    try {
      const eventID = newRequestId()
      track('quote_builder_submit', {
        source: 'funnel_offer',
        eventID,
        product_id: String(selected.id),
        value: selectedPrice ? selectedPrice * Math.max(1, qty) : undefined,
        currency: 'OMR',
      })
      const href = buildWhatsAppLink({
        rawText: orderLines(),
        lang,
        page: t('funnel.seoTitle'),
      })
      window.open(href, '_blank', 'noopener,noreferrer')
    } finally {
      setSubmitting(false)
    }
  }

  const handleOnlineCheckout = async () => {
    if (!selected) return
    if (!validate()) {
      scrollToId('offer-order')
      return
    }
    await addItem(selected, Math.max(1, qty))
    track('begin_checkout', {
      source: 'funnel_offer',
      content_ids: [String(selected.id)],
      value: selectedPrice ? selectedPrice * Math.max(1, qty) : undefined,
      currency: 'OMR',
    })
    navigate(paths.checkout)
  }

  const heroImage =
    selected?.imageUrls?.[0] || selected?.images?.[0]?.filePath || selected?.productImage || ''

  return (
    <>
      <Seo
        title={lang === 'ar' ? `عرض — ${t('funnel.seoTitle')}` : `Offer — ${t('funnel.seoTitle')}`}
        description={t('funnel.seoDesc')}
        path={paths.offer}
        jsonLd={jsonLd ? [jsonLd] : null}
      />

      {/* Sticky offer bar: price + one action, no popups */}
      <div className="sticky top-[var(--header-h)] z-30 border-b border-ink/10 bg-ivory/95 backdrop-blur-md">
        <Container className="flex items-center justify-between gap-3 py-2.5">
          <p className="min-w-0 truncate text-[0.8125rem] font-medium text-ink/80">
            {selected ? localizedName(selected, lang) : t('funnel.eyebrow')}
            {selectedPrice ? (
              <span dir="ltr" className="ms-2 font-semibold text-ink">
                {formatPrice(selectedPrice, lang)}
              </span>
            ) : null}
          </p>
          <Button size="sm" variant="ink" onClick={() => scrollToId('offer-order')} className="shrink-0">
            {t('funnel.orderCta')}
          </Button>
        </Container>
      </div>

      {/* Hero: one promise, live price, two paths */}
      <section className="relative isolate overflow-hidden bg-ink text-ivory">
        <div className="pointer-events-none absolute inset-0" aria-hidden="true">
          <div className="absolute -inset-x-20 -top-40 h-[70vh] bg-[radial-gradient(60%_60%_at_70%_35%,rgb(176_141_87_/_0.16),transparent_70%)]" />
          <div className="pause-offscreen absolute inset-0 arabesque opacity-[0.05]" />
        </div>
        <Container className="relative grid items-center gap-12 py-16 lg:grid-cols-12 lg:py-20">
          <div className="lg:col-span-7">
            <p className="mb-6 flex items-center gap-3 text-[0.6875rem] font-medium uppercase tracking-[0.2em] text-brass-soft/90">
              <span className="h-px w-8 bg-brass/50" aria-hidden="true" />
              {t('funnel.eyebrow')}
            </p>
            <h1 className="text-display-xl">{t('funnel.title')}</h1>
            <p className="mt-6 max-w-[34rem] text-lede leading-relaxed text-ivory/70">{t('funnel.lede')}</p>

            {isLoading ? (
              <div className="mt-8 h-16 w-64 animate-pulse rounded-card bg-ivory/10" />
            ) : selected ? (
              <div className="mt-8 flex flex-wrap items-end gap-x-5 gap-y-2">
                <p className="font-display text-[2rem] leading-none text-ivory">
                  <span dir="ltr">{formatPrice(selectedPrice, lang)}</span>
                </p>
                <p className="pb-1 text-[0.75rem] text-ivory/60">{t('funnel.priceNote')}</p>
              </div>
            ) : null}

            <div className="mt-8 flex flex-wrap items-center gap-3">
              <Button size="lg" variant="brass" onClick={() => scrollToId('offer-order')}>
                {t('funnel.orderCta')}
              </Button>
              <Button size="lg" variant="outlineLight" onClick={() => scrollToId('offer-picks')}>
                {t('funnel.includedTitle')}
              </Button>
            </div>

            <ul className="mt-8 flex flex-wrap items-center gap-x-5 gap-y-2 text-[0.75rem] text-ivory/65">
              {[t('funnel.trust.one'), t('funnel.trust.two'), t('funnel.trust.three')].map(
                (item, index) => (
                  <li key={item} className="flex items-center gap-2">
                    {index > 0 ? <span className="h-1 w-1 rounded-full bg-brass/60" aria-hidden="true" /> : null}
                    <CheckIcon className="h-3.5 w-3.5 text-brass-soft/80" />
                    {item}
                  </li>
                ),
              )}
            </ul>
          </div>

          <div className="lg:col-span-5">
            <div className="relative mx-auto aspect-[4/5] w-full max-w-[26rem] overflow-hidden rounded-card border border-ivory/10 bg-ink-2">
              {heroImage ? (
                <ApiImage
                  src={heroImage}
                  alt={selected ? localizedName(selected, lang) : t('funnel.seoTitle')}
                  sizes="(min-width: 1024px) 35vw, 90vw"
                  className="h-full w-full"
                />
              ) : (
                <div className="grid h-full w-full animate-pulse place-items-center bg-ink-2 text-ivory/40">
                  {t('funnel.eyebrow')}
                </div>
              )}
              <div
                className="pointer-events-none absolute inset-0 bg-gradient-to-t from-ink/60 via-transparent to-transparent"
                aria-hidden="true"
              />
            </div>
          </div>
        </Container>
      </section>

      {/* Live picks */}
      <Section
        id="offer-picks"
        tone="ivory"
        eyebrow={t('funnel.eyebrow')}
        title={t('funnel.includedTitle')}
        lede={t('funnel.includedLede')}
        className="scroll-mt-header"
      >
        {isLoading ? (
          <div className="grid gap-4 sm:grid-cols-3" data-testid="offer-loading">
            {[0, 1, 2].map((key) => (
              <div key={key} className="aspect-[4/5] animate-pulse rounded-card bg-sand/40" />
            ))}
          </div>
        ) : isError ? (
          <EmptyState
            title={t('catalog.loadError')}
            ctaLabel={t('common.whatsapp')}
            context={t('wa.contexts.consultation')}
            page={t('funnel.seoTitle')}
            source="funnel_offer_error"
          >
            <Button type="button" variant="outline" size="sm" onClick={() => refetch()}>
              {t('catalog.retry')}
            </Button>
          </EmptyState>
        ) : picks.length ? (
          <div className="grid gap-4 sm:grid-cols-3" role="radiogroup" aria-label={t('funnel.includedTitle')}>
            {picks.map((product) => {
              const active = selected?.id === product.id
              const price = effectivePrice(product)
              const image =
                product.imageUrls?.[0] || product.images?.[0]?.filePath || product.productImage || ''
              return (
                <button
                  key={product.id}
                  type="button"
                  role="radio"
                  aria-checked={active}
                  onClick={() => {
                    setSelectedId(product.id)
                    scrollToId('offer-order')
                  }}
                  className={`group overflow-hidden rounded-card border text-start transition-colors duration-300 ${
                    active ? 'border-brass bg-ivory shadow-lift' : 'border-ink/10 bg-ivory hover:border-ink/25'
                  }`}
                >
                  <div className="relative aspect-[4/3] overflow-hidden bg-sand/40">
                    {image ? (
                      <ApiImage
                        src={image}
                        alt={localizedName(product, lang)}
                        sizes="(min-width: 1024px) 30vw, 90vw"
                        className="h-full w-full transition-transform duration-[900ms] ease-calm group-hover:scale-[1.04]"
                      />
                    ) : (
                      <div className="grid h-full w-full place-items-center px-4 text-center text-xs text-ink/40">
                        {t('catalog.imageUnavailable')}
                      </div>
                    )}
                    {active ? (
                      <span className="absolute start-3 top-3 inline-flex items-center gap-1.5 rounded-full bg-ink px-3 py-1 text-[0.6875rem] font-medium text-ivory">
                        <CheckIcon className="h-3 w-3" />
                        {t('funnel.summary')}
                      </span>
                    ) : null}
                  </div>
                  <div className="p-5">
                    <h3 className="font-body text-[1rem] font-medium leading-snug text-ink">
                      {localizedName(product, lang)}
                    </h3>
                    <p className="mt-2 text-[0.8125rem] font-semibold text-ink">
                      <span className="me-1.5 font-normal text-ink/55">{t('funnel.fromLabel')}</span>
                      <span dir="ltr">{price ? formatPrice(price, lang) : t('catalog.product.requestPrice')}</span>
                    </p>
                  </div>
                </button>
              )
            })}
          </div>
        ) : null}
      </Section>

      {/* Steps */}
      <Section tone="sand" eyebrow={t('funnel.eyebrow')} title={t('funnel.stepsTitle')}>
        <div className="grid gap-3 sm:grid-cols-3 sm:gap-4">
          {['one', 'two', 'three'].map((key, index) => (
            <motion.article
              key={key}
              initial={{ opacity: 0, y: 16 }}
              whileInView={{ opacity: 1, y: 0 }}
              viewport={{ once: true, margin: '-40px' }}
              transition={{ duration: 0.6, delay: index * 0.06, ease: [0.22, 1, 0.36, 1] }}
              className="rounded-card border border-ink/10 bg-ivory p-6"
            >
              <span className="font-display text-[1.75rem] leading-none text-brass/80" aria-hidden="true">
                {String(index + 1).padStart(2, '0')}
              </span>
              <h3 className="mt-4 font-body text-[1.0625rem] font-medium text-ink">
                {t(`funnel.steps.${key}.title`)}
              </h3>
              <p className="mt-2 text-[0.875rem] leading-relaxed text-ink/65">
                {t(`funnel.steps.${key}.body`)}
              </p>
            </motion.article>
          ))}
        </div>
      </Section>

      <Testimonials />

      {/* Order box */}
      <Section
        id="offer-order"
        tone="ink"
        eyebrow={t('funnel.eyebrow')}
        title={t('funnel.formTitle')}
        lede={t('funnel.formLede')}
        className="scroll-mt-header"
      >
        <div className="grid gap-8 lg:grid-cols-12">
          <div className="rounded-card border border-ivory/10 bg-ink-2 p-6 sm:p-8 lg:col-span-7">
            <div className="grid gap-5 sm:grid-cols-2">
              <div className="sm:col-span-1">
                <label htmlFor="offer-name" className="mb-2 block text-sm font-medium text-ivory/85">
                  {t('funnel.name')}
                </label>
                <input
                  id="offer-name"
                  value={name}
                  onChange={(e) => setName(e.target.value)}
                  placeholder={t('funnel.namePh')}
                  autoComplete="name"
                  className="min-h-[3rem] w-full rounded-xl border border-ivory/15 bg-ivory/[0.06] px-4 text-[0.9375rem] text-ivory outline-none transition placeholder:text-ivory/35 focus:border-brass/60 focus:ring-1 focus:ring-brass/40"
                />
                {errors.name ? <p className="mt-2 text-xs text-terracotta">{errors.name}</p> : null}
              </div>
              <div className="sm:col-span-1">
                <label htmlFor="offer-phone" className="mb-2 block text-sm font-medium text-ivory/85">
                  {t('funnel.phone')}
                </label>
                <input
                  id="offer-phone"
                  value={phone}
                  onChange={(e) => setPhone(e.target.value)}
                  placeholder={t('funnel.phonePh')}
                  inputMode="tel"
                  autoComplete="tel"
                  dir="ltr"
                  className="min-h-[3rem] w-full rounded-xl border border-ivory/15 bg-ivory/[0.06] px-4 text-left text-[0.9375rem] text-ivory outline-none transition placeholder:text-ivory/35 focus:border-brass/60 focus:ring-1 focus:ring-brass/40"
                />
                {errors.phone ? <p className="mt-2 text-xs text-terracotta">{errors.phone}</p> : null}
              </div>
              <div>
                <label htmlFor="offer-city" className="mb-2 block text-sm font-medium text-ivory/85">
                  {t('funnel.city')}
                </label>
                <input
                  id="offer-city"
                  value={city}
                  onChange={(e) => setCity(e.target.value)}
                  placeholder={t('funnel.cityPh')}
                  autoComplete="address-level2"
                  className="min-h-[3rem] w-full rounded-xl border border-ivory/15 bg-ivory/[0.06] px-4 text-[0.9375rem] text-ivory outline-none transition placeholder:text-ivory/35 focus:border-brass/60 focus:ring-1 focus:ring-brass/40"
                />
                {errors.city ? <p className="mt-2 text-xs text-terracotta">{errors.city}</p> : null}
              </div>
              <div>
                <label htmlFor="offer-qty" className="mb-2 block text-sm font-medium text-ivory/85">
                  {t('funnel.qty')}
                </label>
                <div className="flex min-h-[3rem] items-center justify-between rounded-xl border border-ivory/15 bg-ivory/[0.06] px-2">
                  <button
                    type="button"
                    onClick={() => setQty((q) => Math.max(1, q - 1))}
                    aria-label="−"
                    className="grid h-10 w-10 place-items-center rounded-lg text-xl text-ivory/80 transition hover:bg-ivory/10"
                  >
                    −
                  </button>
                  <span className="font-display text-lg text-ivory" dir="ltr">
                    {qty}
                  </span>
                  <button
                    type="button"
                    onClick={() => setQty((q) => Math.min(9, q + 1))}
                    aria-label="+"
                    className="grid h-10 w-10 place-items-center rounded-lg text-xl text-ivory/80 transition hover:bg-ivory/10"
                  >
                    +
                  </button>
                </div>
              </div>
            </div>

            <div className="mt-7 flex flex-col gap-3">
              <Button
                type="button"
                variant="brass"
                size="lg"
                disabled={submitting || !selected}
                onClick={handleWhatsAppOrder}
                iconEnd={<ArrowIcon className="h-4 w-4 rtl:-scale-x-100" />}
              >
                {t('funnel.submitWa')}
              </Button>
              <div className="flex items-center gap-3 text-[0.6875rem] uppercase tracking-[0.18em] text-ivory/40">
                <span className="h-px flex-1 bg-ivory/10" aria-hidden="true" />
                {t('funnel.orDivider')}
                <span className="h-px flex-1 bg-ivory/10" aria-hidden="true" />
              </div>
              <Button type="button" variant="outlineLight" size="lg" disabled={!selected} onClick={handleOnlineCheckout}>
                {t('funnel.submitOnline')}
              </Button>
            </div>
          </div>

          <aside className="lg:col-span-5">
            <div className="rounded-card border border-ivory/10 bg-ivory/[0.04] p-6 sm:p-7 lg:sticky lg:top-[calc(var(--header-h)+5rem)]">
              <h3 className="text-[0.6875rem] font-medium uppercase tracking-[0.2em] text-brass-soft/90">
                {t('funnel.summary')}
              </h3>
              {selected ? (
                <div className="mt-4 flex items-start justify-between gap-4 border-b border-ivory/10 pb-4">
                  <div>
                    <p className="font-body text-[1rem] font-medium leading-snug text-ivory">
                      {localizedName(selected, lang)}
                    </p>
                    <p className="mt-1 text-[0.75rem] text-ivory/55">
                      {t('funnel.qty')}: <span dir="ltr">{qty}</span>
                    </p>
                  </div>
                  <p className="font-display text-[1.125rem] text-ivory">
                    <span dir="ltr">
                      {selectedPrice ? formatPrice(selectedPrice * Math.max(1, qty), lang) : '—'}
                    </span>
                  </p>
                </div>
              ) : null}
              <ul className="mt-4 space-y-2.5 text-[0.8125rem] leading-relaxed text-ivory/65">
                {[t('funnel.trust.one'), t('funnel.trust.two'), t('funnel.trust.three')].map((item) => (
                  <li key={item} className="flex items-start gap-2">
                    <CheckIcon className="mt-0.5 h-4 w-4 shrink-0 text-brass-soft/80" />
                    {item}
                  </li>
                ))}
              </ul>
              <p className="mt-5 border-t border-ivory/10 pt-4 text-[0.75rem] leading-relaxed text-ivory/50">
                {t('funnel.priceNote')}
              </p>
            </div>
          </aside>
        </div>
      </Section>

      {/* FAQ */}
      <Section eyebrow={t('funnel.eyebrow')} title={t('funnel.faqTitle')}>
        <div className="mx-auto max-w-3xl">
          <Accordion items={faqItems} />
        </div>
      </Section>

      <ClosingBand
        eyebrow={t('funnel.eyebrow')}
        title={t('funnel.finalTitle')}
        body={t('funnel.finalLede')}
        context={t('wa.contexts.consultation')}
        page={t('funnel.seoTitle')}
        source="funnel_final"
        primaryLabel={t('funnel.orderCta')}
        showPhone
      >
        <button
          type="button"
          onClick={() => scrollToId('offer-order')}
          className="mt-6 text-[0.8125rem] font-medium text-brass-soft underline-offset-4 transition-colors hover:text-ivory hover:underline"
        >
          {t('funnel.includedTitle')} ↑
        </button>
      </ClosingBand>
    </>
  )
}
