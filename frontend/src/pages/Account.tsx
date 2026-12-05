import { FormEvent, useEffect, useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { api } from '../api';
import { useAuth } from '../auth';
import { DELIVERY, Order, PAYMENT, User, emailRe, fmtDate, money, phoneRe } from '../types';
import { Field, Spinner, StatusBadge, useToast } from '../ui';

export function Login() {
  const { login } = useAuth();
  const nav = useNavigate();
  const loc = useLocation();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  const errs = { email: !email ? 'Вкажіть email' : emailRe.test(email) ? '' : 'Некоректний email', password: password ? '' : 'Вкажіть пароль' };
  const valid = !errs.email && !errs.password;

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    if (!valid) return;
    setBusy(true); setError('');
    try { await login(email, password); nav((loc.state as { from?: string } | null)?.from ?? '/', { replace: true }); }
    catch (err) { setError((err as Error).message); }
    finally { setBusy(false); }
  };

  return (
    <form className="card auth" onSubmit={submit} noValidate>
      <h2>Вхід до облікового запису</h2>
      <p className="muted">Увійдіть, щоб відстежувати замовлення та керувати профілем.</p>
      <Field label="Email" type="email" value={email} error={errs.email} onChange={e => setEmail(e.target.value)} autoComplete="email" />
      <Field label="Пароль" type="password" value={password} error={errs.password} onChange={e => setPassword(e.target.value)} autoComplete="current-password" />
      {error && <div className="alert">{error}</div>}
      <button className="btn accent full" disabled={!valid || busy}>{busy ? 'Входимо…' : 'Увійти'}</button>
      <p className="muted center">Немає облікового запису? <Link to="/register" state={loc.state}>Зареєструватися</Link></p>
    </form>
  );
}

export function Register() {
  const { register } = useAuth();
  const nav = useNavigate();
  const loc = useLocation();
  const [f, setF] = useState({ firstName: '', lastName: '', email: '', phone: '', password: '', confirm: '' });
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  const set = (k: keyof typeof f, v: string) => setF(p => ({ ...p, [k]: v }));
  const errs = {
    firstName: f.firstName.trim() ? '' : "Вкажіть ім'я",
    lastName: f.lastName.trim() ? '' : 'Вкажіть прізвище',
    email: emailRe.test(f.email) ? '' : 'Некоректний email',
    phone: !f.phone || phoneRe.test(f.phone) ? '' : 'Некоректний телефон',
    password: f.password.length >= 6 ? '' : 'Пароль має містити щонайменше 6 символів',
    confirm: f.confirm === f.password ? '' : 'Паролі не збігаються'
  };
  const valid = Object.values(errs).every(e => !e);

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    if (!valid) return;
    setBusy(true); setError('');
    try {
      await register({ email: f.email, password: f.password, firstName: f.firstName, lastName: f.lastName, phone: f.phone });
      nav((loc.state as { from?: string } | null)?.from ?? '/', { replace: true });
    } catch (err) { setError((err as Error).message); }
    finally { setBusy(false); }
  };

  return (
    <form className="card auth" onSubmit={submit} noValidate>
      <h2>Реєстрація</h2>
      <div className="two">
        <Field label="Ім'я" value={f.firstName} error={errs.firstName} onChange={e => set('firstName', e.target.value)} />
        <Field label="Прізвище" value={f.lastName} error={errs.lastName} onChange={e => set('lastName', e.target.value)} />
      </div>
      <Field label="Email" type="email" value={f.email} error={errs.email} onChange={e => set('email', e.target.value)} autoComplete="email" />
      <Field label="Телефон (необов'язково)" value={f.phone} error={errs.phone} onChange={e => set('phone', e.target.value)} placeholder="+380 XX XXX XX XX" />
      <Field label="Пароль" type="password" value={f.password} error={errs.password} onChange={e => set('password', e.target.value)} autoComplete="new-password" />
      <Field label="Повторіть пароль" type="password" value={f.confirm} error={errs.confirm} onChange={e => set('confirm', e.target.value)} autoComplete="new-password" />
      {error && <div className="alert">{error}</div>}
      <button className="btn accent full" disabled={!valid || busy}>{busy ? 'Реєструємо…' : 'Зареєструватися'}</button>
      <p className="muted center">Вже є обліковий запис? <Link to="/login" state={loc.state}>Увійти</Link></p>
    </form>
  );
}

function OrdersList({ orders }: { orders: Order[] }) {
  if (orders.length === 0) return <div className="empty"><p className="muted">У вас ще немає замовлень.</p><Link className="btn" to="/catalog">До каталогу</Link></div>;
  return (
    <div>
      {orders.map(o => (
        <details key={o.id} className="card order">
          <summary>
            <b>№{o.id}</b><span className="muted">{fmtDate(o.createdAt)}</span><b>{money(o.total)}</b><StatusBadge status={o.status} />
          </summary>
          <div className="order-body">
            {o.items.map((i, k) => <div key={k} className="srow"><span>{i.productName} × {i.quantity}{i.size ? `, ${i.size}` : ''}{i.color ? `, ${i.color}` : ''}</span><span>{money(i.unitPrice * i.quantity)}</span></div>)}
            <div className="srow"><span>Доставка: {DELIVERY.find(d => d.id === o.deliveryMethod)?.label}{o.city ? `, ${o.city}, ${o.address}` : ''}</span><span>{money(o.deliveryCost)}</span></div>
            <div className="muted small">Оплата: {PAYMENT.find(p => p.id === o.paymentMethod)?.label}</div>
          </div>
        </details>
      ))}
    </div>
  );
}

export function Account() {
  const { user, setUser, logout } = useAuth();
  const nav = useNavigate();
  const toast = useToast();
  const [tab, setTab] = useState<'profile' | 'orders' | 'security'>('profile');
  const [orders, setOrders] = useState<Order[] | null>(null);
  const [p, setP] = useState({ firstName: user?.firstName ?? '', lastName: user?.lastName ?? '', phone: user?.phone ?? '' });
  const [pw, setPw] = useState({ current: '', next: '', confirm: '' });

  useEffect(() => { api.get<Order[]>('/orders/my').then(setOrders).catch(e => toast(e.message, 'err')); }, []);
  if (!user) return null;

  const pErr = { firstName: p.firstName.trim() ? '' : "Вкажіть ім'я", lastName: p.lastName.trim() ? '' : 'Вкажіть прізвище', phone: !p.phone || phoneRe.test(p.phone) ? '' : 'Некоректний телефон' };
  const pwErr = { current: pw.current ? '' : 'Вкажіть поточний пароль', next: pw.next.length >= 6 ? '' : 'Мінімум 6 символів', confirm: pw.confirm === pw.next ? '' : 'Паролі не збігаються' };

  const saveProfile = async (e: FormEvent) => {
    e.preventDefault();
    try { setUser(await api.put<User>('/profile', p)); toast('Дані профілю збережено'); }
    catch (err) { toast((err as Error).message, 'err'); }
  };
  const savePassword = async (e: FormEvent) => {
    e.preventDefault();
    try { await api.post('/profile/change-password', { currentPassword: pw.current, newPassword: pw.next }); setPw({ current: '', next: '', confirm: '' }); toast('Пароль змінено'); }
    catch (err) { toast((err as Error).message, 'err'); }
  };

  return (
    <>
      <h1>Особистий кабінет</h1>
      <div className="account">
        <aside className="card side">
          <div className="who"><div className="avatar">{user.firstName[0]}{user.lastName[0]}</div><div><b>{user.firstName} {user.lastName}</b><div className="muted small">{user.email}</div></div></div>
          <button className={tab === 'profile' ? 'on' : ''} onClick={() => setTab('profile')}>Профіль</button>
          <button className={tab === 'orders' ? 'on' : ''} onClick={() => setTab('orders')}>Мої замовлення {orders ? `(${orders.length})` : ''}</button>
          <button className={tab === 'security' ? 'on' : ''} onClick={() => setTab('security')}>Зміна пароля</button>
          <button className="danger" onClick={() => { logout(); nav('/'); }}>Вийти</button>
        </aside>

        <section>
          {tab === 'profile' && (
            <>
              <div className="card pad"><h3>Вітаємо, {user.firstName}!</h3><p className="muted">Тут ви можете переглядати свої замовлення та редагувати персональні дані.</p></div>
              <h3>Останні замовлення</h3>
              {orders ? <OrdersList orders={orders.slice(0, 3)} /> : <Spinner />}
              <form className="card pad" onSubmit={saveProfile} noValidate>
                <h3>Персональні дані</h3>
                <div className="two">
                  <Field label="Ім'я" value={p.firstName} error={pErr.firstName} onChange={e => setP({ ...p, firstName: e.target.value })} />
                  <Field label="Прізвище" value={p.lastName} error={pErr.lastName} onChange={e => setP({ ...p, lastName: e.target.value })} />
                  <Field label="Телефон" value={p.phone} error={pErr.phone} onChange={e => setP({ ...p, phone: e.target.value })} />
                  <Field label="Email" value={user.email} disabled readOnly />
                </div>
                <button className="btn" disabled={Object.values(pErr).some(Boolean)}>Зберегти зміни</button>
              </form>
            </>
          )}
          {tab === 'orders' && (orders ? <OrdersList orders={orders} /> : <Spinner />)}
          {tab === 'security' && (
            <form className="card pad" onSubmit={savePassword} noValidate>
              <h3>Зміна пароля</h3>
              <Field label="Поточний пароль" type="password" value={pw.current} error={pwErr.current} onChange={e => setPw({ ...pw, current: e.target.value })} />
              <Field label="Новий пароль" type="password" value={pw.next} error={pwErr.next} onChange={e => setPw({ ...pw, next: e.target.value })} />
              <Field label="Повторіть новий пароль" type="password" value={pw.confirm} error={pwErr.confirm} onChange={e => setPw({ ...pw, confirm: e.target.value })} />
              <button className="btn" disabled={Object.values(pwErr).some(Boolean)}>Змінити пароль</button>
            </form>
          )}
        </section>
      </div>
    </>
  );
}
