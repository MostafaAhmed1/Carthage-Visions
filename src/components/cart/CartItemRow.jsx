import { Link } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import ApiImage from '../ui/ApiImage'
import { ArrowIcon } from '../ui/Icons'
import { formatPrice } from '../../utils/currency'
import { localizedName, productHref } from '../../utils/localized'

export default function CartItemRow({ item, onUpdateQuantity, onRemove, disabled = false }) {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const product = item.product
  const name = localizedName(product, lang) || t('catalog.imageUnavailable')
  const href = productHref(product)
  const imagePath =
    product?.imageUrls?.[0] ||
    product?.images?.[0]?.filePath ||
    product?.productImage ||
    ''

  return (
    <li className="flex gap-4 py-5">
      <Link
        to={href}
        className="h-20 w-20 shrink-0 overflow-hidden rounded-xl border border-ink/10 bg-sand/30"
        tabIndex={-1}
        aria-hidden="true"
      >
        {imagePath ? (
          <ApiImage src={imagePath} alt="" className="h-full w-full object-cover" />
        ) : (
          <span className="grid h-full w-full place-items-center px-2 text-center text-[10px] text-ink/40">
            {t('catalog.imageUnavailable')}
          </span>
        )}
      </Link>

      <div className="min-w-0 flex-1">
        <Link to={href} className="link-underline font-body text-sm font-medium text-ink">
          {name}
        </Link>
        <p dir="ltr" className="mt-1 text-xs text-ink/60">
          {item.isPriceLive ? formatPrice(item.unitPrice, lang) : t('cart.priceUnavailable')}
        </p>

        <div className="mt-3 flex flex-wrap items-center gap-3">
          <div className="flex items-center rounded-lg border border-ink/15 bg-white/70">
            <button
              type="button"
              disabled={disabled || item.quantity <= 1}
              onClick={() => onUpdateQuantity(item, item.quantity - 1)}
              aria-label={t('cart.decrease')}
              className="px-3 py-1.5 text-sm text-ink/70 transition hover:text-ink disabled:opacity-30"
            >
              −
            </button>
            <span dir="ltr" className="w-7 text-center text-xs font-semibold text-ink">
              {item.quantity}
            </span>
            <button
              type="button"
              disabled={disabled || (item.stockQuantity > 0 && item.quantity >= item.stockQuantity)}
              onClick={() => onUpdateQuantity(item, item.quantity + 1)}
              aria-label={t('cart.increase')}
              className="px-3 py-1.5 text-sm text-ink/70 transition hover:text-ink disabled:opacity-30"
            >
              +
            </button>
          </div>

          <button
            type="button"
            disabled={disabled}
            onClick={() => onRemove(item)}
            className="text-xs text-terracotta transition hover:underline disabled:opacity-30"
          >
            {t('cart.remove')}
          </button>
        </div>
      </div>

      <div className="shrink-0 text-end">
        <span dir="ltr" className="block font-display text-sm font-semibold text-ink">
          {item.isPriceLive ? formatPrice(item.lineTotal, lang) : '—'}
        </span>
        <ArrowIcon className="ms-auto mt-2 h-3.5 w-3.5 text-ink/35 rtl:-scale-x-100" />
      </div>
    </li>
  )
}
