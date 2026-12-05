import { createContext, InputHTMLAttributes, ReactNode, useCallback, useContext, useState } from 'react';
import { STATUS_LABELS, OrderStatus } from './types';

// ---------- Сповіщення ----------
type Kind = 'ok' | 'err';
const ToastCtx = createContext<(text: string, kind?: Kind) => void>(() => {});
export const useToast = () => useContext(ToastCtx);

export function ToastProvider({ children }: { children: ReactNode }) {
  const [toasts, setToasts] = useState<{ id: number; text: string; kind: Kind }[]>([]);
  const push = useCallback((text: string, kind: Kind = 'ok') => {
    const id = Date.now() + Math.random();
    setToasts(t => [...t, { id, text, kind }]);
    setTimeout(() => setToasts(t => t.filter(x => x.id !== id)), 3500);
  }, []);
  return (
    <ToastCtx.Provider value={push}>
      {children}
      <div className="toasts">{toasts.map(t => <div key={t.id} className={`toast ${t.kind}`}>{t.text}</div>)}</div>
    </ToastCtx.Provider>
  );
}

// ---------- Дрібні компоненти ----------
export const Spinner = () => <div className="muted center pad">Завантаження…</div>;
export const ErrorBox = ({ text }: { text: string }) => <div className="alert">{text}</div>;

export function Img({ src, size = 56 }: { src: string; size?: number }) {
  return /^(https?:)?\//.test(src) ? <img src={src} alt="" /> : <span style={{ fontSize: size, lineHeight: 1 }}>{src}</span>;
}

export const StatusBadge = ({ status }: { status: OrderStatus }) => <span className={`badge ${status}`}>{STATUS_LABELS[status]}</span>;

export function Modal({ title, onClose, children }: { title: string; onClose: () => void; children: ReactNode }) {
  return (
    <div className="overlay" onMouseDown={e => { if (e.target === e.currentTarget) onClose(); }}>
      <div className="modal">
        <div className="modal-head"><h3>{title}</h3><button className="icon-btn" onClick={onClose} aria-label="Закрити">✕</button></div>
        {children}
      </div>
    </div>
  );
}

// Поле з перевіркою «в реальному часі»: помилка показується після першого виходу з поля
export function Field({ label, error, ...p }: { label: string; error?: string } & InputHTMLAttributes<HTMLInputElement>) {
  const [touched, setTouched] = useState(false);
  return (
    <label className="field">
      <span>{label}</span>
      <input {...p} onBlur={e => { setTouched(true); p.onBlur?.(e); }} className={touched && error ? 'invalid' : ''} />
      {touched && error && <small className="err">{error}</small>}
    </label>
  );
}
