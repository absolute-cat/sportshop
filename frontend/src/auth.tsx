import { createContext, useContext, useEffect, useState } from 'react';

export type Role = 'Customer' | 'Seller' | 'Admin';

export interface User {
  id: number; email: string; firstName: string; lastName: string; role: Role; token: string;
}

interface AuthCtx { user: User | null; login: (u: User) => void; logout: () => void; }
const Ctx = createContext<AuthCtx>({ user: null, login: () => {}, logout: () => {} });

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [user, setUser] = useState<User | null>(() => {
    const raw = localStorage.getItem('user');
    return raw ? JSON.parse(raw) : null;
  });
  const login = (u: User) => { localStorage.setItem('user', JSON.stringify(u)); setUser(u); };
  const logout = () => { localStorage.removeItem('user'); setUser(null); };
  return <Ctx.Provider value={{ user, login, logout }}>{children}</Ctx.Provider>;
}
export const useAuth = () => useContext(Ctx);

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
