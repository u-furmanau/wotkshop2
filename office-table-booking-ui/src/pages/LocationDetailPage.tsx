import { useParams, Link } from 'react-router-dom'
import { useLocation } from '@/hooks/useApi'
import { LoadingSpinner } from '@/components/LoadingSpinner'
import { ErrorMessage } from '@/components/ErrorMessage'

export function LocationDetailPage() {
  const { id } = useParams<{ id: string }>()
  const locationId = id ? parseInt(id, 10) : 0
  const { data: location, isLoading, error } = useLocation(locationId)

  if (isLoading) {
    return (
      <div className="location-detail-page">
        <LoadingSpinner />
      </div>
    )
  }

  if (error) {
    return (
      <div className="location-detail-page">
        <ErrorMessage 
          error={error} 
          message="Failed to load location details" 
        />
        <Link to="/locations" className="back-link">← Back to Locations</Link>
      </div>
    )
  }

  if (!location) {
    return (
      <div className="location-detail-page">
        <h1>Location Not Found</h1>
        <p>The requested location could not be found.</p>
        <Link to="/locations" className="back-link">← Back to Locations</Link>
      </div>
    )
  }

  return (
    <div className="location-detail-page">
      <div className="breadcrumb">
        <Link to="/locations">Locations</Link> / {location.name}
      </div>
      
      <h1>{location.name}</h1>
      <p className="location-address">{location.address}</p>
      {location.description && (
        <p className="location-description">{location.description}</p>
      )}

      <section>
        <h2>Available Tables</h2>
        {location.tables.length === 0 ? (
          <div className="empty-state">
            <p>No tables are currently available at this location.</p>
          </div>
        ) : (
          <div className="tables-grid">
            {location.tables.map((table) => (
              <div key={table.id} className="table-card">
                <h3>{table.name}</h3>
                <p>Capacity: {table.capacity} people</p>
                {table.description && <p>{table.description}</p>}
                <div className={`status ${table.isActive ? 'active' : 'inactive'}`}>
                  {table.isActive ? 'Available for booking' : 'Currently unavailable'}
                </div>
              </div>
            ))}
          </div>
        )}
      </section>
    </div>
  )
}