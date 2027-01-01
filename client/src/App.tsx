import { useEffect, useState } from 'react'
import { getCurrentUser, logOut, type User } from './api'
import AuthForm from './AuthForm'

type Session = { kind: 'loading' } | { kind: 'unavailable' } | { kind: 'ready'; user: User | null }

export default function App() {
  const [session, setSession] = useState<Session>({ kind: 'loading' })
  const [logOutError, setLogOutError] = useState<string | null>(null)

  useEffect(() => {
    const controller = new AbortController()
    getCurrentUser(controller.signal)
      .then((user) => setSession({ kind: 'ready', user }))
      .catch(() => {
        if (!controller.signal.aborted) setSession({ kind: 'unavailable' })
      })
    return () => controller.abort()
  }, [])

  async function handleLogOut() {
    setLogOutError(null)
    try {
      await logOut()
      setSession({ kind: 'ready', user: null })
    } catch (reason) {
      // Stay on this screen: the user is still logged in and needs to know.
      setLogOutError((reason as Error).message)
    }
  }

  const user = session.kind === 'ready' ? session.user : null

  return (
    <>
      <header>
        <h1>Job Application Tracker</h1>
        {user && (
          <div className="account">
            <span>{user.email}</span>
            <button type="button" onClick={handleLogOut}>
              Log out
            </button>
          </div>
        )}
      </header>
      <main>
        {logOutError && <p role="alert">{logOutError}</p>}
        {session.kind === 'loading' && <p role="status">Loading…</p>}
        {session.kind === 'unavailable' && (
          <p role="alert">The server is not responding. Please try again shortly.</p>
        )}
        {session.kind === 'ready' &&
          (user ? (
            <p>You're logged in. Adding applications comes next.</p>
          ) : (
            <AuthForm onSignedIn={(signedIn) => setSession({ kind: 'ready', user: signedIn })} />
          ))}
      </main>
    </>
  )
}
