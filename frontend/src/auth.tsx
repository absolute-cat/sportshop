import { createContext, ReactNode, useContext, useEffect, useState } from 'react';
import { api, getToken, setToken } from './api';
import type { User } from './types';

interface RegisterData { email: string; password: string; firstName: string; lastName: string; phone: string }
interface AuthResp { token: string; user: User }
interface Ctx {
  user: User | null;
  loading: boolean;
  login: (email: string, password: string) => Promise<User>;
  register: (d: RegisterData) => Promise<User>;
  logout: () => void;
  setUser: (u: User) => void;
}

const AuthContext = createContext<Ctx>(null!);
export const useAuth = () => useContext(AuthContext);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null);
  const [loading, setLoading] = useState(!!getToken());

  useEffect(() => {
    if (!getToken()) return;
    api.get<User>('/profile').then(setUser).catch(() => setToken(null)).finally(() => setLoading(false));
  }, []);

  const finish = (r: AuthResp) => { setToken(r.token); setUser(r.user); return r.user; };
  const login = async (email: string, password: string) => finish(await api.post<AuthResp>('/auth/login', { email, password }));
  const register = async (d: RegisterData) => finish(await api.post<AuthResp>('/auth/register', d));
  const logout = () => { setToken(null); setUser(null); };

  return <AuthContext.Provider value={{ user, loading, login, register, logout, setUser }}>{children}</AuthContext.Provider>;
}
