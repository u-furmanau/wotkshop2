import { ApiException } from '@/services/api'
import './ErrorMessage.css'

interface ErrorMessageProps {
  error: unknown
  message?: string
  onRetry?: () => void
}

export function ErrorMessage({ error, message, onRetry }: ErrorMessageProps) {
  let errorMessage = message || 'An error occurred'
  let details: string | undefined
  let isNetworkError = false

  if (error instanceof ApiException) {
    errorMessage = error.message
    if (error.status === 0) {
      isNetworkError = true
    }
    if (error.fieldErrors) {
      details = Object.entries(error.fieldErrors)
        .map(([field, msg]) => `${field}: ${msg}`)
        .join(', ')
    }
  } else if (error instanceof Error) {
    errorMessage = error.message
  } else if (typeof error === 'string') {
    errorMessage = error
  }

  return (
    <div className="error-message-container">
      <div className="error-icon">⚠️</div>
      <div className="error-content">
        <h3 className="error-title">{errorMessage}</h3>
        {details && (
          <p className="error-details">{details}</p>
        )}
        {isNetworkError && (
          <p className="error-details">
            Please check your internet connection and try again.
          </p>
        )}
        {onRetry && (
          <button 
            onClick={onRetry}
            className="retry-button"
            type="button"
          >
            Try Again
          </button>
        )}
      </div>
    </div>
  )
}