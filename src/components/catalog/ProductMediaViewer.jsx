import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import ApiImage from '../ui/ApiImage'

export default function ProductMediaViewer({ images = [], videos = [], youtubeUrls = [], productName = '' }) {
  const [selectedIndex, setSelectedIndex] = useState(0)
  const { t } = useTranslation()

  const mediaItems = []

  images.forEach((image) => {
    const path = typeof image === 'string' ? image : image?.filePath || image?.fileName
    if (path) mediaItems.push({ type: 'image', path })
  })

  videos.forEach((video) => {
    const isYouTube =
      typeof video !== 'string' && (video.type === 1 || video.type === 'YouTube' || video.externalUrl)
    const path = typeof video === 'string' ? video : video.externalUrl || video.filePath
    if (!path) return
    mediaItems.push({ type: isYouTube ? 'youtube' : 'video', path })
  })

  youtubeUrls.forEach((url) => {
    if (url) mediaItems.push({ type: 'youtube', path: url })
  })

  const activeItem = mediaItems[selectedIndex] || { type: 'image', path: '' }

  const getYoutubeEmbed = (url) => {
    if (!url) return ''
    const regExp = /^.*(youtu.be\/|v\/|u\/\w\/|embed\/|watch\?v=|&v=)([^#&?]*).*/
    const match = url.match(regExp)
    const id = match && match[2].length === 11 ? match[2] : ''
    return id ? `https://www.youtube.com/embed/${id}` : url
  }

  const renderMedia = (item, compact = false) => {
    if (item.type === 'youtube') {
      return compact ? (
        <div className="flex h-full w-full items-center justify-center bg-ink/10 text-[9px] font-semibold text-ink">
          {t('catalog.media.youtube')}
        </div>
      ) : (
        <iframe
          src={getYoutubeEmbed(item.path)}
          title={productName}
          className="h-full w-full"
          allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
          allowFullScreen
        />
      )
    }

    if (item.type === 'video') {
      return compact ? (
        <div className="flex h-full w-full items-center justify-center bg-ink/10 text-[9px] font-semibold text-ink">
          {t('catalog.media.video')}
        </div>
      ) : (
        <video src={item.path} controls className="h-full w-full object-contain" />
      )
    }

    if (!item.path) {
      return (
        <div className="flex h-full w-full items-center justify-center px-4 text-center text-xs text-ink/40">
          {t('catalog.imageUnavailable')}
        </div>
      )
    }

    return <ApiImage src={item.path} alt={compact ? '' : productName} className="h-full w-full object-cover" />
  }

  return (
    <div className="flex flex-col gap-4">
      <div className="relative aspect-[4/3] w-full overflow-hidden rounded-2xl border border-ink/10 bg-sand/30 shadow-sm sm:aspect-[1/1]">
        {renderMedia(activeItem)}
      </div>

      {mediaItems.length > 1 && (
        <div className="flex gap-2 overflow-x-auto pb-2">
          {mediaItems.map((item, index) => {
            const isSelected = index === selectedIndex
            return (
              <button
                key={`${item.type}-${index}`}
                type="button"
                onClick={() => setSelectedIndex(index)}
                className={`relative h-16 w-16 shrink-0 overflow-hidden rounded-xl border transition ${
                  isSelected ? 'border-brass ring-2 ring-brass/30' : 'border-ink/15 opacity-70 hover:opacity-100'
                }`}
                aria-label={`${t('catalog.product.gallery')} ${index + 1}`}
              >
                {renderMedia(item, true)}
              </button>
            )
          })}
        </div>
      )}
    </div>
  )
}
