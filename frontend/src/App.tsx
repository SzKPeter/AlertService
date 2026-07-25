import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import './App.css'

type Session = { token: string; role: 'Admin' | 'User'; email: string }
type Topic = { id: string; name: string; description: string; category: string; isEnabled?: boolean }
type Channel = { id: string; name: string; type: 'Email' | 'SlackWebhook'; isEnabled?: boolean }
type SubscriptionSettings = { topicIds: string[]; emailAddress?: string; slackWebhookUrl?: string }

const storedSession = (): Session | null => {
  const value = localStorage.getItem('alert-service.session')
  return value ? JSON.parse(value) as Session : null
}

async function request<T>(path: string, session?: Session, options?: RequestInit): Promise<T> {
  const response = await fetch(path, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...(session ? { Authorization: `Bearer ${session.token}` } : {}),
      ...options?.headers,
    },
  })
  if (!response.ok) {
    const problem = await response.json().catch(() => null)
    throw new Error(problem?.title ?? problem?.errors?.subscription?.[0] ?? 'The request could not be completed.')
  }
  if (response.status === 204) return undefined as T
  return response.json() as Promise<T>
}

function App() {
  const [session, setSession] = useState<Session | null>(storedSession)

  const signOut = () => {
    localStorage.removeItem('alert-service.session')
    setSession(null)
  }

  return (
    <main className="app-shell">
      <header className="site-header">
        <span className="wordmark">Alert Service</span>
        {session && <div className="session-meta"><span>{session.email}</span><button className="text-button" onClick={signOut}>Sign out</button></div>}
      </header>
      {session ? session.role === 'Admin' ? <AdminDashboard session={session} /> : <UserDashboard session={session} /> : <AuthScreen onAuthenticated={setSession} />}
    </main>
  )
}

function AuthScreen({ onAuthenticated }: { onAuthenticated: (session: Session) => void }) {
  const [mode, setMode] = useState<'login' | 'register'>('login')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  const submit = async (event: FormEvent) => {
    event.preventDefault(); setError(''); setBusy(true)
    try {
      if (mode === 'register') {
        await request('/api/auth/register', undefined, { method: 'POST', body: JSON.stringify({ email, password }) })
      }
      const result = await request<{ accessToken: string; role: 'Admin' | 'User'; email: string }>('/api/auth/login', undefined, { method: 'POST', body: JSON.stringify({ email, password }) })
      const next = { token: result.accessToken, role: result.role, email: result.email }
      localStorage.setItem('alert-service.session', JSON.stringify(next)); onAuthenticated(next)
    } catch (reason) { setError(reason instanceof Error ? reason.message : 'Unable to continue.') } finally { setBusy(false) }
  }

  return <section className="auth-layout"><div className="intro"><p className="eyebrow">World events, on your terms</p><h1>Stay close to what matters.</h1><p>Choose the alert topics you care about and decide where updates should reach you.</p></div><form className="panel auth-panel" onSubmit={submit}><p className="eyebrow">{mode === 'login' ? 'Welcome back' : 'Create an account'}</p><h2>{mode === 'login' ? 'Sign in' : 'Start following alerts'}</h2><label>Email<input type="email" value={email} onChange={(event) => setEmail(event.target.value)} required /></label><label>Password<input type="password" value={password} onChange={(event) => setPassword(event.target.value)} minLength={8} required /></label>{error && <p className="form-error">{error}</p>}<button className="primary" disabled={busy}>{busy ? 'Working…' : mode === 'login' ? 'Sign in' : 'Create account'}</button><button type="button" className="text-button" onClick={() => setMode(mode === 'login' ? 'register' : 'login')}>{mode === 'login' ? 'Need an account? Register' : 'Already have an account? Sign in'}</button></form></section>
}

function UserDashboard({ session }: { session: Session }) {
  const [topics, setTopics] = useState<Topic[]>([]); const [channels, setChannels] = useState<Channel[]>([])
  const [settings, setSettings] = useState<SubscriptionSettings>({ topicIds: [] }); const [notice, setNotice] = useState(''); const [error, setError] = useState('')
  useEffect(() => { Promise.all([request<Topic[]>('/api/topics', session), request<Channel[]>('/api/channels', session), request<SubscriptionSettings>('/api/subscriptions/me', session)]).then(([nextTopics, nextChannels, nextSettings]) => { setTopics(nextTopics); setChannels(nextChannels); setSettings(nextSettings) }).catch((reason: Error) => setError(reason.message)) }, [session])
  const hasEmail = channels.some((channel) => channel.type === 'Email'); const hasSlack = channels.some((channel) => channel.type === 'SlackWebhook')
  const toggleTopic = (id: string) => setSettings((current) => ({ ...current, topicIds: current.topicIds.includes(id) ? current.topicIds.filter((topicId) => topicId !== id) : [...current.topicIds, id] }))
  const save = async (event: FormEvent) => { event.preventDefault(); setError(''); setNotice(''); try { await request<void>('/api/subscriptions/me', session, { method: 'PUT', body: JSON.stringify(settings) }); setNotice('Notification preferences saved.') } catch (reason) { setError(reason instanceof Error ? reason.message : 'Unable to save.') } }
  return <section className="dashboard"><div className="heading"><div><p className="eyebrow">Your alert settings</p><h1>Choose what to follow.</h1></div><p>Subscribe to topics, then add one or both delivery destinations.</p></div><form onSubmit={save} className="settings-grid"><section className="panel"><h2>Topics</h2><p className="muted">Select the news and event topics you want to receive.</p><div className="topic-list">{topics.map((topic) => <label className="topic-option" key={topic.id}><input type="checkbox" checked={settings.topicIds.includes(topic.id)} onChange={() => toggleTopic(topic.id)} /><span><strong>{topic.name}</strong><small>{topic.description} · {topic.category}</small></span></label>)}</div></section><section className="panel"><h2>Delivery options</h2>{hasEmail && <label>Email address<input type="email" value={settings.emailAddress ?? ''} onChange={(event) => setSettings({ ...settings, emailAddress: event.target.value })} placeholder="you@example.com" /></label>}{hasSlack && <label>Slack webhook URL<input type="url" value={settings.slackWebhookUrl ?? ''} onChange={(event) => setSettings({ ...settings, slackWebhookUrl: event.target.value })} placeholder="https://hooks.slack.com/..." /></label>}<p className="muted">At least one notification option is required.</p>{error && <p className="form-error">{error}</p>}{notice && <p className="success">{notice}</p>}<button className="primary">Save preferences</button></section></form></section>
}

function AdminDashboard({ session }: { session: Session }) {
  const [topics, setTopics] = useState<Topic[]>([]); const [channels, setChannels] = useState<Channel[]>([]); const [error, setError] = useState('')
  const load = () => Promise.all([request<Topic[]>('/api/admin/topics', session), request<Channel[]>('/api/admin/channels', session)]).then(([nextTopics, nextChannels]) => { setTopics(nextTopics); setChannels(nextChannels) }).catch((reason: Error) => setError(reason.message))
  useEffect(() => { load() }, [session])
  const addTopic = async (event: FormEvent<HTMLFormElement>) => { event.preventDefault(); const form = new FormData(event.currentTarget); await request('/api/admin/topics', session, { method: 'POST', body: JSON.stringify({ name: form.get('name'), description: form.get('description'), category: form.get('category'), isEnabled: true }) }); event.currentTarget.reset(); load() }
  const addChannel = async (event: FormEvent<HTMLFormElement>) => { event.preventDefault(); const form = new FormData(event.currentTarget); await request('/api/admin/channels', session, { method: 'POST', body: JSON.stringify({ name: form.get('name'), type: form.get('type'), isEnabled: true }) }); event.currentTarget.reset(); load() }
  const remove = async (kind: 'topics' | 'channels', id: string) => { await request(`/api/admin/${kind}/${id}`, session, { method: 'DELETE' }); load() }
  return <section className="dashboard"><div className="heading"><div><p className="eyebrow">Administration</p><h1>Manage the alert catalogue.</h1></div><p>Create the topics users can follow and the delivery channel types they can use.</p></div>{error && <p className="form-error">{error}</p>}<div className="admin-grid"><section className="panel"><h2>Topics</h2><form className="compact-form" onSubmit={addTopic}><input name="name" placeholder="Topic name" required /><input name="description" placeholder="Short description" required /><select name="category" defaultValue="News"><option>News</option><option>Market</option><option>Disaster</option></select><button className="primary">Add topic</button></form><CatalogList items={topics} onRemove={(id) => remove('topics', id)} /></section><section className="panel"><h2>Notification channels</h2><form className="compact-form" onSubmit={addChannel}><input name="name" placeholder="Channel name" required /><select name="type" defaultValue="Email"><option value="Email">Email</option><option value="SlackWebhook">Slack webhook</option></select><button className="primary">Add channel</button></form><CatalogList items={channels} onRemove={(id) => remove('channels', id)} /></section></div></section>
}

function CatalogList({ items, onRemove }: { items: Array<Topic | Channel>; onRemove: (id: string) => void }) { return <ul className="catalog-list">{items.map((item) => <li key={item.id}><span><strong>{item.name}</strong><small>{'description' in item ? `${item.category} · ${item.description}` : item.type}</small></span><button type="button" className="text-button danger" onClick={() => onRemove(item.id)}>Delete</button></li>)}</ul> }

export default App
