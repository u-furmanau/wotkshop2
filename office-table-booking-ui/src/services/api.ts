import type {
  LocationSummary,
  LocationDetail,
  AvailableTable,
  Booking,
  CreateBookingRequest,
  AvailabilityRequest,
} from '@/types/api'

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5137/api'

// Custom error class for API errors
export class ApiException extends Error {
  public status: number
  public fieldErrors?: Record<string, string>

  constructor(
    status: number,
    message: string,
    fieldErrors?: Record<string, string>
  ) {
    super(message)
    this.name = 'ApiException'
    this.status = status
    this.fieldErrors = fieldErrors
  }
}

// Generic API response handler
async function handleApiResponse<T>(response: Response): Promise<T> {
  if (!response.ok) {
    let errorMessage = `HTTP ${response.status}: ${response.statusText}`
    let fieldErrors: Record<string, string> | undefined

    try {
      const errorData = await response.json()
      
      // Handle validation errors (400)
      if (response.status === 400 && errorData.errors) {
        fieldErrors = errorData.errors
        errorMessage = errorData.title || 'Validation failed'
      } else if (errorData.message || errorData.title) {
        errorMessage = errorData.message || errorData.title
      }
    } catch {
      // If we can't parse the error response, use the default message
    }

    throw new ApiException(response.status, errorMessage, fieldErrors)
  }

  // Handle empty responses (like 204 No Content)
  if (response.status === 204 || response.headers.get('content-length') === '0') {
    return {} as T
  }

  try {
    return await response.json()
  } catch (error) {
    throw new ApiException(500, 'Invalid JSON response from server')
  }
}

// Generic fetch wrapper with error handling
async function apiRequest<T>(
  endpoint: string,
  options: RequestInit = {}
): Promise<T> {
  const url = `${API_BASE_URL}${endpoint}`
  
  const config: RequestInit = {
    headers: {
      'Content-Type': 'application/json',
      ...options.headers,
    },
    ...options,
  }

  try {
    const response = await fetch(url, config)
    return await handleApiResponse<T>(response)
  } catch (error) {
    if (error instanceof ApiException) {
      throw error
    }
    
    // Network or other fetch errors
    if (error instanceof TypeError && error.message.includes('fetch')) {
      throw new ApiException(0, 'Network error - please check your connection')
    }
    
    throw new ApiException(500, 'An unexpected error occurred')
  }
}

// API service methods
export const apiService = {
  // Locations
  async getLocations(): Promise<LocationSummary[]> {
    return apiRequest<LocationSummary[]>('/Locations')
  },

  async getLocation(id: number): Promise<LocationDetail> {
    return apiRequest<LocationDetail>(`/Locations/${id}`)
  },

  // Bookings
  async getAvailability(request: AvailabilityRequest): Promise<AvailableTable[]> {
    return apiRequest<AvailableTable[]>('/Bookings/availability', {
      method: 'POST',
      body: JSON.stringify(request),
    })
  },

  async createBooking(booking: CreateBookingRequest): Promise<Booking> {
    return apiRequest<Booking>('/Bookings', {
      method: 'POST',
      body: JSON.stringify(booking),
    })
  },

  async getUserBookings(userId: string): Promise<Booking[]> {
    return apiRequest<Booking[]>(`/Bookings/user/${encodeURIComponent(userId)}`)
  },

  async cancelBooking(bookingId: number, userId: string): Promise<Booking> {
    return apiRequest<Booking>(`/Bookings/${bookingId}/cancel?userId=${encodeURIComponent(userId)}`, {
      method: 'PUT',
    })
  },
}

