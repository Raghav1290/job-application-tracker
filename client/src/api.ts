export type User = { email: string }

type Problem = { title?: string; errors?: Record<string, string[]> }

const genericError = 'Something went wrong. Please try again.'

async function errorMessage(response: Response): Promise<string> {
  // Server failures carry nothing useful for the user, so only explain 4xx responses.
  if (response.status >= 500) return genericError
  const problem: Problem | null = await response.json().catch(() => null)
  const details = Object.values(problem?.errors ?? {}).flat()
  return details.length > 0 ? details.join(' ') : (problem?.title ?? genericError)
}

async function post(path: string, body?: unknown): Promise<Response> {
  const response = await fetch(path, {
    method: 'POST',
    headers: body ? { 'Content-Type': 'application/json' } : undefined,
    body: body ? JSON.stringify(body) : undefined,
  }).catch(() => {
    throw new Error('Could not reach the server. Please try again.')
  })
  if (!response.ok) throw new Error(await errorMessage(response))
  return response
}

/** Returns null when nobody is logged in. */
export async function getCurrentUser(signal: AbortSignal): Promise<User | null> {
  const response = await fetch('/api/auth/me', { signal })
  if (response.status === 401) return null
  if (!response.ok) throw new Error(genericError)
  return response.json()
}

export async function register(email: string, password: string): Promise<User> {
  return (await post('/api/auth/register', { email, password })).json()
}

export async function logIn(email: string, password: string): Promise<User> {
  return (await post('/api/auth/login', { email, password })).json()
}

export async function logOut(): Promise<void> {
  await post('/api/auth/logout')
}
