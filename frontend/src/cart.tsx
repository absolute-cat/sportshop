import { createContext, ReactNode, useContext, useEffect, useState } from 'react';
import type { CartItem, Product } from './types';

const KEY = 'sportshop_cart';
export const itemKey = (i: { productId: number; size: string | null; color: string | null }) => `${i.productId}|${i.size}|${i.color}`;

interface Ctx {
  items: CartItem[];
  count: number;
  subtotal: number;
  add: (p: Product, qty: number, size: string | null, color: string | null) => string | null; // повертає текст помилки
  setQty: (key: string, qty: number) => void;
  remove: (key: string) => void;
  clear: () => void;
}
const CartContext = createContext<Ctx>(null!);
export const useCart = () => useContext(CartContext);

export function CartProvider({ children }: { children: ReactNode }) {
  const [items, setItems] = useState<CartItem[]>(() => {
    try { return JSON.parse(localStorage.getItem(KEY) ?? '[]'); } catch { return []; }
  });
  useEffect(() => { try { localStorage.setItem(KEY, JSON.stringify(items)); } catch { /* ignore */ } }, [items]);

  const add: Ctx['add'] = (p, qty, size, color) => {
    if (p.stock <= 0) return 'Товару немає в наявності';
    const inCart = items.filter(i => i.productId === p.id).reduce((s, i) => s + i.quantity, 0);
    if (inCart + qty > p.stock) return `Доступно лише ${p.stock} шт. (у кошику вже ${inCart})`;
    const item: CartItem = { productId: p.id, name: p.name, price: p.price, image: p.image, size, color, quantity: qty, stock: p.stock };
    const k = itemKey(item);
    setItems(prev => prev.some(i => itemKey(i) === k)
      ? prev.map(i => (itemKey(i) === k ? { ...i, quantity: i.quantity + qty, stock: p.stock, price: p.price } : i))
      : [...prev, item]);
    return null;
  };
  const setQty = (key: string, qty: number) =>
    setItems(prev => prev.map(i => (itemKey(i) === key ? { ...i, quantity: Math.max(1, Math.min(qty, i.stock)) } : i)));
  const remove = (key: string) => setItems(prev => prev.filter(i => itemKey(i) !== key));
  const clear = () => setItems([]);

  const count = items.reduce((s, i) => s + i.quantity, 0);
  const subtotal = items.reduce((s, i) => s + i.price * i.quantity, 0); // автоматичний перерахунок суми

  return <CartContext.Provider value={{ items, count, subtotal, add, setQty, remove, clear }}>{children}</CartContext.Provider>;
}
