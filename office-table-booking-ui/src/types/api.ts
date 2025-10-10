// API Types based on the backend DTOs

export interface LocationSummary {
  id: number
  name: string
  address: string
  tableCount: number
}

export interface LocationDetail {
  id: number
  name: string
  description?: string
  address: string
  tables: Table[]
}

export interface Table {
  id: number
  name: string
  locationId: number
  locationName: string
  capacity: number
  description?: string
  isActive: boolean
}

export interface AvailableTable {
  id: number
  name: string
  capacity: number
  description?: string
  isAvailable: boolean
  unavailableSlots: BookingSlot[]
}

export interface BookingSlot {
  startTime: string // ISO date string
  endTime: string // ISO date string
}

export interface Booking {
  id: number
  tableId: number
  tableName: string
  locationName: string
  userId: string
  userName: string
  userEmail: string
  startTime: string // ISO date string
  endTime: string // ISO date string
  notes?: string
  status: BookingStatus
  createdAt: string // ISO date string
  cancelledAt?: string // ISO date string
}

export const BookingStatus = {
  Active: 'Active',
  Cancelled: 'Cancelled'
} as const

export type BookingStatus = typeof BookingStatus[keyof typeof BookingStatus]

export interface CreateBookingRequest {
  tableId: number
  userId: string
  userName: string
  userEmail: string
  startTime: string // ISO date string
  endTime: string // ISO date string
  notes?: string
}

export interface AvailabilityRequest {
  locationId: number
  date: string // ISO date string (YYYY-MM-DD)
}

// API Response wrapper types
export interface ApiError {
  status: number
  message: string
  fieldErrors?: Record<string, string>
}

export interface ApiSuccess<T> {
  data: T
}

// Form types
export interface BookingFormData {
  tableId: number
  userId: string
  userName: string
  userEmail: string
  startTime: string
  endTime: string
  notes?: string
}

// User interface types
export interface UserContext {
  userId: string
  userName: string
  userEmail: string
}

// UI State types
export interface ToastMessage {
  id: string
  type: 'success' | 'error' | 'info'
  message: string
  duration?: number
}

export interface LoadingState {
  isLoading: boolean
  error?: string
}