export async function api<T = any>(path: string, init?: RequestInit): Promise<T> {
  const u = localStorage.getItem('user');
  const token = u ? JSON.parse(u).token : null;
  const res = await fetch('/api' + path, {
    ...init,
    headers: { 'Content-Type': 'application/json', ...(token ? { Authorization: `Bearer ${token}` } : {}), ...(init?.headers || {}) },
  });
  if (!res.ok) {
    let msg = 'Помилка запиту';
    try { const j = await res.json(); msg = j.message || msg; } catch {}
    throw new Error(msg);
  }
  if (res.status === 204) return undefined as T;
  return res.json();
}
