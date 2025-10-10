import { Link } from 'react-router-dom'
import type { LocationSummary } from '@/types/api'
import './LocationCard.css'

interface LocationCardProps {
  location: LocationSummary
}

export function LocationCard({ location }: LocationCardProps) {
  return (
    <div className="location-card">
      <div className="location-card-content">
        <h3 className="location-name">{location.name}</h3>
        <p className="location-address">{location.address}</p>
        <div className="location-stats">
          <span className="table-count">
            {location.tableCount} {location.tableCount === 1 ? 'table' : 'tables'}
          </span>
        </div>
      </div>
      <div className="location-card-actions">
        <Link 
          to={`/locations/${location.id}`}
          className="view-tables-button"
          aria-label={`View tables at ${location.name}`}
        >
          View Tables
        </Link>
      </div>
    </div>
  )
}