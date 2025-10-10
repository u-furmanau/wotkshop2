import { useLocations } from '@/hooks/useApi'
import { LocationCard } from '@/components/LocationCard'
import { LoadingSpinner } from '@/components/LoadingSpinner'
import { ErrorMessage } from '@/components/ErrorMessage'
import { EmptyState } from '@/components/EmptyState'
import './LocationsPage.css'

export function LocationsPage() {
  const { data: locations, isLoading, error } = useLocations()

  if (isLoading) {
    return (
      <div className="locations-page">
        <h1>Office Locations</h1>
        <LoadingSpinner />
      </div>
    )
  }

  if (error) {
    return (
      <div className="locations-page">
        <h1>Office Locations</h1>
        <ErrorMessage 
          error={error} 
          message="Failed to load locations" 
        />
      </div>
    )
  }

  if (!locations || locations.length === 0) {
    return (
      <div className="locations-page">
        <h1>Office Locations</h1>
        <EmptyState
          title="No Locations Available"
          description="There are currently no office locations configured. Please contact your administrator to set up office locations."
          icon="🏢"
        />
      </div>
    )
  }

  return (
    <div className="locations-page">
      <h1>Office Locations</h1>
      <p className="page-description">
        Choose a location to view available tables and make a booking.
      </p>
      <div className="locations-grid">
        {locations.map((location) => (
          <LocationCard key={location.id} location={location} />
        ))}
      </div>
    </div>
  )
}