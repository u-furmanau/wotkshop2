import React from 'react'
import { Link, useLocation } from 'react-router-dom'
import './Layout.css'

interface LayoutProps {
  children: React.ReactNode
}

export function Layout({ children }: LayoutProps) {
  const location = useLocation()

  return (
    <div className="app-container">
      <header className="app-header">
        <div className="header-content">
          <h1 className="app-title">
            <Link to="/" className="title-link">
              Office Table Booking
            </Link>
          </h1>
          <nav className="main-nav" role="navigation" aria-label="Main navigation">
            <Link 
              to="/locations" 
              className={`nav-link ${location.pathname.startsWith('/locations') ? 'active' : ''}`}
              aria-current={location.pathname.startsWith('/locations') ? 'page' : undefined}
            >
              Locations
            </Link>
            <Link 
              to="/my-bookings" 
              className={`nav-link ${location.pathname === '/my-bookings' ? 'active' : ''}`}
              aria-current={location.pathname === '/my-bookings' ? 'page' : undefined}
            >
              My Bookings
            </Link>
          </nav>
        </div>
      </header>
      
      <main className="main-content">
        {children}
      </main>
      
      <footer className="app-footer">
        <div className="footer-content">
          <p>&copy; 2025 Office Table Booking System</p>
        </div>
      </footer>
    </div>
  )
}