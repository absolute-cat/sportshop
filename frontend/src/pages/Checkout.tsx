import { FormEvent, useEffect, useRef, useState } from 'react';
import { Link, Navigate, useNavigate, useParams } from 'react-router-dom';
import { api } from '../api';
import { useAuth } from '../auth';
import { itemKey, useCart } from '../cart';
import { DELIVERY, Order, PAYMENT, emailRe, money, phoneRe } from '../types';
import { ErrorBox, Field, Img, Spinner, StatusBadge, useToast } from '../ui';

export function CartPage() {
  const { items, setQty, remove, subtotal } = useCart();
  const { user } = useAuth();
  const nav = useNavigate();

  if (items.length === 0)
    return <div className="empty"><h2>Кошик порожній</h2><p className="muted">Додайте товари з каталогу.</p><Link className="btn" to="/catalog">До каталогу</Link></div>;

  return (
    <>
      <h1>Кошик</h1>
      <div className="cart">
        <div className="card">
          {items.map(i => {
            const k = itemKey(i);
            return (
              <div key={k} className="cart-row">
                <div className="cart-img"><Img src={i.image} size={32} /></div>
                <div className="grow">
                  <Link to={`/product/${i.productId}`}><b>{i.name}</b></Link>
                  <div className="muted small">{[i.size && `Розмір: ${i.size}`, i.color && `Колір: ${i.color}`].filter(Boolean).join(' · ')}</div>
                  <div className="muted small">{money(i.price)} за шт.</div>
                </div>
                <div className="stepper">
                  <button onClick={() => setQty(k, i.quantity - 1)} aria-label="Менше">−</button>
                  <span>{i.quantity}</span>
                  <button onClick={() => setQty(k, i.quantity + 1)} disabled={i.quantity >= i.stock} aria-label="Більше">+</button>
                </div>
                <b className="cart-sum">{money(i.price * i.quantity)}</b>
                <button className="icon-btn" onClick={() => remove(k)} aria-label="Видалити">✕</button>
              </div>
            );
          })}
        </div>
        <aside className="card summary">
          <h3>Підсумок</h3>
          <div className="srow"><span>Товари</span><span>{money(subtotal)}</span></div>
          <div className="srow"><span>Доставка</span><span className="muted">розраховується на наступному кроці</span></div>
          <div className="srow total"><span>Разом</span><b>{money(subtotal)}</b></div>
          <button className="btn accent full" onClick={() => nav(user ? '/checkout' : '/login', { state: { from: '/checkout' } })}>Оформити замовлення</button>
          <Link to="/catalog" className="btn ghost full">Продовжити покупки</Link>
        </aside>
      </div>
    </>
  );
}

export function Checkout() {
  const { items, subtotal, clear } = useCart();
  const { user } = useAuth();
  const nav = useNavigate();
  const toast = useToast();
  const done = useRef(false);
  const [busy, setBusy] = useState(false);
  const [f, setF] = useState({
    firstName: user?.firstName ?? '', lastName: user?.lastName ?? '', phone: user?.phone ?? '', email: user?.email ?? '',
    delivery: 'nova', city: '', address: '', payment: 'card'
  });
  const set = (k: keyof typeof f, v: string) => setF(prev => ({ ...prev, [k]: v }));

  const del = DELIVERY.find(d => d.id === f.delivery)!;
  const needAddr = f.delivery !== 'pickup';
  const errs = {
    firstName: f.firstName.trim() ? '' : "Вкажіть ім'я",
    lastName: f.lastName.trim() ? '' : 'Вкажіть прізвище',
    phone: phoneRe.test(f.phone.trim()) ? '' : 'Некоректний телефон, наприклад +380671234567',
    email: emailRe.test(f.email.trim()) ? '' : 'Некоректний email',
    city: !needAddr || f.city.trim() ? '' : 'Вкажіть місто',
    address: !needAddr || f.address.trim() ? '' : 'Вкажіть відділення або адресу'
  };
  const valid = Object.values(errs).every(e => !e);

  if (items.length === 0 && !done.current) return <Navigate to="/cart" replace />;

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    if (!valid || busy) return;
    setBusy(true);
    try {
      const o = await api.post<Order>('/orders', {
        firstName: f.firstName, lastName: f.lastName, phone: f.phone, email: f.email,
        deliveryMethod: f.delivery, city: needAddr ? f.city : '', address: needAddr ? f.address : '', paymentMethod: f.payment,
        items: items.map(i => ({ productId: i.productId, quantity: i.quantity, size: i.size, color: i.color }))
      });
      done.current = true;
      clear();
      nav(`/order/${o.id}`, { replace: true });
    } catch (err) {
      toast((err as Error).message, 'err');
    } finally {
      setBusy(false);
    }
  };

  return (
    <>
      <h1>Оформлення замовлення</h1>
      <form className="cart" onSubmit={submit} noValidate>
        <div>
          <fieldset className="card">
            <legend>1. Контактні дані</legend>
            <div className="two">
              <Field label="Ім'я" value={f.firstName} error={errs.firstName} onChange={e => set('firstName', e.target.value)} />
              <Field label="Прізвище" value={f.lastName} error={errs.lastName} onChange={e => set('lastName', e.target.value)} />
              <Field label="Телефон" value={f.phone} error={errs.phone} placeholder="+380 XX XXX XX XX" onChange={e => set('phone', e.target.value)} />
              <Field label="Email" type="email" value={f.email} error={errs.email} onChange={e => set('email', e.target.value)} />
            </div>
          </fieldset>

          <fieldset className="card">
            <legend>2. Доставка</legend>
            {DELIVERY.map(d => (
              <label key={d.id} className={'radio' + (f.delivery === d.id ? ' on' : '')}>
                <input type="radio" name="delivery" checked={f.delivery === d.id} onChange={() => set('delivery', d.id)} />
                <span className="grow">{d.label}</span><span className="muted">{d.cost ? money(d.cost) : 'безкоштовно'}</span>
              </label>
            ))}
            {needAddr && (
              <div className="two">
                <Field label="Місто" value={f.city} error={errs.city} onChange={e => set('city', e.target.value)} />
                <Field label={f.delivery === 'nova' ? 'Відділення' : 'Адреса'} value={f.address} error={errs.address}
                  placeholder={f.delivery === 'nova' ? 'Відділення №1' : 'вул., буд., кв.'} onChange={e => set('address', e.target.value)} />
              </div>
            )}
          </fieldset>

          <fieldset className="card">
            <legend>3. Спосіб оплати</legend>
            {PAYMENT.map(p => (
              <label key={p.id} className={'radio' + (f.payment === p.id ? ' on' : '')}>
                <input type="radio" name="payment" checked={f.payment === p.id} onChange={() => set('payment', p.id)} />
                <span className="grow">{p.label}</span>
              </label>
            ))}
          </fieldset>
        </div>

        <aside className="card summary">
          <h3>Ваше замовлення</h3>
          {items.map(i => <div key={itemKey(i)} className="srow small"><span>{i.name} × {i.quantity}</span><span>{money(i.price * i.quantity)}</span></div>)}
          <div className="srow"><span>Товари</span><span>{money(subtotal)}</span></div>
          <div className="srow"><span>Доставка</span><span>{del.cost ? money(del.cost) : '0 ₴'}</span></div>
          <div className="srow total"><span>Разом</span><b>{money(subtotal + del.cost)}</b></div>
          <button className="btn accent full" disabled={!valid || busy}>{busy ? 'Оформлюємо…' : 'Підтвердити замовлення'}</button>
          {!valid && <p className="muted small">Заповніть усі обов'язкові поля, щоб підтвердити замовлення.</p>}
        </aside>
      </form>
    </>
  );
}

export function OrderDone() {
  const { id } = useParams();
  const [o, setO] = useState<Order | null>(null);
  const [error, setError] = useState('');
  useEffect(() => { api.get<Order>('/orders/' + id).then(setO).catch(e => setError(e.message)); }, [id]);

  if (error) return <ErrorBox text={error} />;
  if (!o) return <Spinner />;
  return (
    <div className="narrow">
      <div className="card done">
        <div className="done-ico">✓</div>
        <h1>Замовлення №{o.id} оформлено</h1>
        <p className="muted">Статус: <StatusBadge status={o.status} /></p>
        {o.items.map((i, k) => <div key={k} className="srow"><span>{i.productName} × {i.quantity}{i.size ? ` (${i.size})` : ''}</span><span>{money(i.unitPrice * i.quantity)}</span></div>)}
        <div className="srow"><span>Доставка</span><span>{money(o.deliveryCost)}</span></div>
        <div className="srow total"><span>Разом</span><b>{money(o.total)}</b></div>
        <div className="row-gap"><Link to="/account" className="btn">Мої замовлення</Link><Link to="/catalog" className="btn ghost">Продовжити покупки</Link></div>
      </div>
    </div>
  );
}
