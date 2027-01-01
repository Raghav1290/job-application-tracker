import { useEffect, useState } from 'react'

type Status = { databaseConnected: boolean; applicationCount: number | null }

type View =
  | { kind: 'loading' }
  | { kind: 'api-down' }
  | { kind: 'loaded'; status: Status }

async function fetchStatus(signal: AbortSignal): Promise<Status> {
  const response = await fetch('/api/status', { signal })
  // 503 is an expected answer: the API is up, but its database is not.
  if (!response.ok && response.status !== 503) {
    throw new Error(`Unexpected response: ${response.status}`)
  }
  return response.json()
}

function message(view: View): string {
  if (view.kind === 'loading') return 'Checking the connection…'
  if (view.kind === 'api-down') return 'The API is not responding. Check that the server is running.'
  if (!view.status.databaseConnected) return 'The API is running, but it cannot read from the database.'
  const count = view.status.applicationCount ?? 0
  return `Connected. ${count} ${count === 1 ? 'application' : 'applications'} saved.`
}

export default function App() {
  const [view, setView] = useState<View>({ kind: 'loading' })

  useEffect(() => {
    const controller = new AbortController()
    fetchStatus(controller.signal)
      .then((status) => setView({ kind: 'loaded', status }))
      .catch(() => {
        if (!controller.signal.aborted) setView({ kind: 'api-down' })
      })
    return () => controller.abort()
  }, [])

  return (
    <main>
      <h1>Job Application Tracker</h1>
      <p role="status">{message(view)}</p>
    </main>
  )
}
