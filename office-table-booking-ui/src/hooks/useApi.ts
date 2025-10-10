import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { apiService } from '@/services/api'
import type {
  Booking,
  CreateBookingRequest,
} from '@/types/api'

// Query keys for consistent caching
export const queryKeys = {
  locations: ['locations'] as const,
  location: (id: number) => ['locations', id] as const,
  availability: (locationId: number, date: string) => ['availability', locationId, date] as const,
  userBookings: (userId: string) => ['bookings', 'user', userId] as const,
}

// Locations hooks
export function useLocations() {
  return useQuery({
    queryKey: queryKeys.locations,
    queryFn: apiService.getLocations,
    staleTime: 5 * 60 * 1000, // 5 minutes
  })
}

export function useLocation(id: number) {
  return useQuery({
    queryKey: queryKeys.location(id),
    queryFn: () => apiService.getLocation(id),
    enabled: !!id,
  })
}

// Availability hook
export function useAvailability(locationId: number, date: string) {
  return useQuery({
    queryKey: queryKeys.availability(locationId, date),
    queryFn: () => apiService.getAvailability({ locationId, date }),
    enabled: !!locationId && !!date,
    staleTime: 60 * 1000, // 1 minute for availability data
  })
}

// User bookings hook
export function useUserBookings(userId: string) {
  return useQuery({
    queryKey: queryKeys.userBookings(userId),
    queryFn: () => apiService.getUserBookings(userId),
    enabled: !!userId,
  })
}

// Booking mutations
export function useCreateBooking() {
  const queryClient = useQueryClient()
  
  return useMutation({
    mutationFn: (booking: CreateBookingRequest) => apiService.createBooking(booking),
    onSuccess: (data, variables) => {
      // Invalidate relevant queries
      queryClient.invalidateQueries({ queryKey: queryKeys.userBookings(variables.userId) })
      queryClient.invalidateQueries({ 
        queryKey: queryKeys.availability(data.tableId, variables.startTime.split('T')[0]) 
      })
    },
  })
}

export function useCancelBooking() {
  const queryClient = useQueryClient()
  
  return useMutation({
    mutationFn: ({ bookingId, userId }: { bookingId: number; userId: string }) => 
      apiService.cancelBooking(bookingId, userId),
    onSuccess: (data, variables) => {
      // Update the booking in cache with optimistic update
      queryClient.setQueryData<Booking[]>(
        queryKeys.userBookings(variables.userId),
        (oldBookings) => {
          if (!oldBookings) return oldBookings
          return oldBookings.map(booking => 
            booking.id === variables.bookingId 
              ? { ...booking, status: 'Cancelled' as const, cancelledAt: new Date().toISOString() }
              : booking
          )
        }
      )
      
      // Invalidate availability for the booking date
      const bookingDate = data.startTime.split('T')[0]
      queryClient.invalidateQueries({ 
        queryKey: queryKeys.availability(data.tableId, bookingDate) 
      })
    },
  })
}