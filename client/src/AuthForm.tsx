import { useState, type SubmitEvent } from 'react'
import { logIn, register, type User } from './api'

export default function AuthForm({ onSignedIn }: { onSignedIn: (user: User) => void }) {
  const [mode, setMode] = useState<'login' | 'register'>('login')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  const registering = mode === 'register'

  async function submit(event: SubmitEvent) {
    event.preventDefault()
    setError(null)
    setSubmitting(true)
    try {
      onSignedIn(await (registering ? register : logIn)(email, password))
    } catch (reason) {
      setError((reason as Error).message)
      setSubmitting(false)
    }
  }

  function switchMode() {
    setMode(registering ? 'login' : 'register')
    setPassword('')
    setError(null)
  }

  return (
    <section className="auth">
      <h2>{registering ? 'Create your account' : 'Log in'}</h2>
      <form onSubmit={submit}>
        <label>
          Email
          <input
            type="email"
            autoComplete="email"
            required
            maxLength={256}
            value={email}
            onChange={(event) => setEmail(event.target.value)}
          />
        </label>
        <label>
          Password
          <input
            type="password"
            autoComplete={registering ? 'new-password' : 'current-password'}
            required
            minLength={registering ? 10 : undefined}
            maxLength={128}
            aria-describedby={registering ? 'password-hint' : undefined}
            value={password}
            onChange={(event) => setPassword(event.target.value)}
          />
        </label>
        {registering && <p id="password-hint">Use at least 10 characters.</p>}
        {error && <p role="alert">{error}</p>}
        <button type="submit" disabled={submitting}>
          {registering ? 'Create account' : 'Log in'}
        </button>
      </form>
      <p>
        {registering ? 'Already have an account?' : 'New here?'}{' '}
        <button type="button" className="link" onClick={switchMode}>
          {registering ? 'Log in' : 'Create an account'}
        </button>
      </p>
    </section>
  )
}
