import { createContext, useContext, useEffect, useState } from 'react';
import { api } from './api';

interface CartCtx { count: number; refresh: () => void; }
const Ctx = createContext<CartCtx>({ count: 0, refresh: () => {} });
export const useCart = () => useContext(Ctx);

export function CartProvider({ children }: { children: React.ReactNode }) {
  const [count, setCount] = useState(0);
  const refresh = async () => {
    try {
      const items = await api<any[]>('/cart');
      setCount(items.reduce((s, i) => s + i.quantity, 0));
    } catch { setCount(0); }
  };
  useEffect(() => { refresh(); }, []);
  return <Ctx.Provider value={{ count, refresh }}>{children}</Ctx.Provider>;
}
