import { useEffect, useState } from 'react'
import './App.css'

type ServiceState = 'checking' | 'online' | 'offline'

function App() {
  const [serviceState, setServiceState] = useState<ServiceState>('checking')

  useEffect(() => {
    fetch('/api/health')
      .then((response) => {
        setServiceState(response.ok ? 'online' : 'offline')
      })
      .catch(() => setServiceState('offline'))
  }, [])

  return (
    <main className="page-shell">
      <header className="site-header">
        <span className="wordmark">Alert Service</span>
        <span className={`service-status ${serviceState}`}>
          <span className="status-dot" />
          API {serviceState}
        </span>
      </header>

      <section className="intro" aria-labelledby="page-title">
        <p className="eyebrow">PoC foundation</p>
        <h1 id="page-title">Important events, delivered clearly.</h1>
        <p className="lede">
          The first iteration establishes the alerting platform’s secure API,
          persistent topic catalogue, and asynchronous event-processing boundary.
        </p>
      </section>

      <section className="progress-card" aria-labelledby="iteration-title">
        <div>
          <p className="eyebrow">Iteration one</p>
          <h2 id="iteration-title">Foundation running</h2>
        </div>
        <ul>
          <li>SQLite-backed API with seeded topics and administrator account</li>
          <li>JWT authentication and role-aware API boundary</li>
          <li>Normalized REST event ingestion for curl or Postman</li>
          <li>Persisted asynchronous alert-matching work scaffold</li>
        </ul>
      </section>

      <section className="next-step" aria-label="Next implementation step">
        <span>Next</span>
        <p>Topic administration and user subscriptions.</p>
      </section>
    </main>
  )
}

export default App
