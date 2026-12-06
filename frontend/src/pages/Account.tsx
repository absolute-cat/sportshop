import { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { api } from '../api';
import { useAuth } from '../auth';

export function Account() {
  const { user, logout } = useAuth();
  const [orders, setOrders] = useState<any[]>([]);
  const [tab, setTab] = useState('profile');
  useEffect(() => { api('/orders/my').then(setOrders).catch(() => {}); }, []);
  return (
    <div className="container section">
      <h2>Особистий кабінет</h2>
      <div style={{ display: 'flex', gap: 10, marginBottom: 20 }}>
        {['profile', 'orders', 'wishlist'].map(t => <button key={t} className={'btn ' + (tab === t ? '' : 'secondary')} onClick={() => setTab(t)}>{t}</button>)}
      </div>
      {tab === 'profile' && (
        <div className="card">
          <p><b>Email:</b> {user?.email}</p>
          <p><b>Ім'я:</b> {user?.firstName} {user?.lastName}</p>
          <button className="btn danger" onClick={logout}>Вихід</button>
        </div>
      )}
      {tab === 'orders' && (
        <div>
          {orders.map(o => (
            <div key={o.id} className="card" style={{ marginBottom: 10 }}>
              <b>Замовлення #{o.id}</b> — {o.status} — {o.total} ₴ — {new Date(o.createdAt).toLocaleDateString('uk-UA')}
            </div>
          ))}
          {orders.length === 0 && <div className="empty">Немає замовлень</div>}
        </div>
      )}
      {tab === 'wishlist' && <WishlistTab />}
    </div>
  );
}

function WishlistTab() {
  const [items, setItems] = useState<any[]>([]);
  useEffect(() => { api('/wishlist').then(setItems); }, []);
  return (
    <div className="grid cols-4">
      {items.map(w => (
        <div key={w.id} className="product-card">
          <img src={w.imageUrl} alt={w.productName} />
          <div className="info"><div className="name">{w.productName}</div><div className="price">{w.salePrice ?? w.price} ₴</div></div>
        </div>
      ))}
    </div>
  );
}

export function Login() {
  const [email, setEmail] = useState(''); const [password, setPassword] = useState('');
  const { login } = useAuth(); const nav = useNavigate();
  const submit = async () => {
    const r = await api('/auth/login', { method: 'POST', body: JSON.stringify({ email, password }) });
    login({ id: r.userId, email, firstName: r.firstName, lastName: r.lastName, role: r.role, token: r.token });
    nav('/');
  };
  return (
    <div className="container section" style={{ maxWidth: 400 }}>
      <h2>Вхід</h2>
      <div className="form-row"><input className="input" placeholder="Email" value={email} onChange={e => setEmail(e.target.value)} /></div>
      <div className="form-row"><input className="input" type="password" placeholder="Пароль" value={password} onChange={e => setPassword(e.target.value)} /></div>
      <button className="btn" onClick={submit}>Увійти</button>
      <p style={{ marginTop: 10 }}><Link to="/register">Реєстрація</Link></p>
    </div>
  );
}

export function Register() {
  const [form, setForm] = useState({ email: '', password: '', firstName: '', lastName: '', phone: '' });
  const { login } = useAuth(); const nav = useNavigate();
  const submit = async () => {
    const r = await api('/auth/register', { method: 'POST', body: JSON.stringify(form) });
    login({ id: r.userId, email: form.email, firstName: r.firstName, lastName: r.lastName, role: r.role, token: r.token });
    nav('/');
  };
  return (
    <div className="container section" style={{ maxWidth: 400 }}>
      <h2>Реєстрація</h2>
      {['firstName', 'lastName', 'email', 'phone', 'password'].map(k => (
        <div className="form-row" key={k}><input className="input" placeholder={k} type={k === 'password' ? 'password' : 'text'} value={(form as any)[k]} onChange={e => setForm({ ...form, [k]: e.target.value })} /></div>
      ))}
      <button className="btn" onClick={submit}>Зареєструватися</button>
    </div>
  );
}
