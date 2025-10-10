import './EmptyState.css'

interface EmptyStateProps {
  title: string
  description?: string
  icon?: string
  action?: React.ReactNode
}

export function EmptyState({ title, description, icon = "📭", action }: EmptyStateProps) {
  return (
    <div className="empty-state">
      <div className="empty-state-icon">{icon}</div>
      <h3 className="empty-state-title">{title}</h3>
      {description && <p className="empty-state-description">{description}</p>}
      {action && <div className="empty-state-action">{action}</div>}
    </div>
  )
}