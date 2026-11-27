import { useState } from 'react'
import { resolveImageUrl } from '../../utils/media'

/**
 * ApiImage - renders images served from remote backend API uploads.
 * Handles loading skeleton, error fallback, and path resolution.
 */
export default function ApiImage({
  src,
  alt = '',
  className = '',
  fallback = '/images/placeholder.svg',
  loading = 'lazy',
  ...rest
}) {
  const [hasError, setHasError] = useState(false)
  const [isLoaded, setIsLoaded] = useState(false)

  const resolvedSrc = hasError || !src ? fallback : resolveImageUrl(src, fallback)

  return (
    <div className={`relative overflow-hidden bg-sand/30 ${className}`}>
      {!isLoaded && !hasError && (
        <div className="absolute inset-0 animate-pulse bg-sand/40" aria-hidden="true" />
      )}
      <img
        src={resolvedSrc}
        alt={alt}
        loading={loading}
        onLoad={() => setIsLoaded(true)}
        onError={() => {
          setHasError(true)
          setIsLoaded(true)
        }}
        className={`h-full w-full object-cover transition-opacity duration-300 ${
          isLoaded ? 'opacity-100' : 'opacity-0'
        }`}
        {...rest}
      />
    </div>
  )
}
