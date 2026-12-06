import { useEffect, useState } from 'react';
import { Link, Outlet, useParams, useNavigate } from 'react-router-dom';
import { api } from '../api';

export function AdminLayout() {
  return (
    <div className="admin-layout">
      <aside className="sidebar">
        <h3>Адмін-панель</h3>
        <nav style={{ display: 'flex', flexDirection: 'column', gap: 8 }}>
          <Link to="/admin">Dashboard</Link>
          <Link to="/admin/products">Товари</Link>
          <Link to="/admin/moderation">Модерація</Link>
          <Link to="/admin/orders">Замовлення</Link>
          <Link to="/admin/users">Користувачі</Link>
          <Link to="/admin/coupons">Промокоди</Link>
          <Link to="/admin/banners">Банери</Link>
          <Link to="/admin/blog">Блог</Link>
        </nav>
      </aside>
      <div className="admin-content"><Outlet /></div>
    </div>
  );
}

export function Dashboard() {
  const [s, setS] = useState<any>(null);
  useEffect(() => { api('/admin/stats').then(setS); }, []);
  if (!s) return <div className="loading">...</div>;
  return (
    <div>
      <h2>Dashboard</h2>
      <div className="grid cols-4">
        <div className="card"><div>Замовлення</div><h3>{s.totalOrders}</h3></div>
        <div className="card"><div>Оборот</div><h3>{s.totalRevenue} ₴</h3></div>
        <div className="card"><div>Покупці</div><h3>{s.totalCustomers}</h3></div>
        <div className="card"><div>Товари</div><h3>{s.totalProducts}</h3></div>
        <div className="card"><div>Продавці</div><h3>{s.totalSellers}</h3></div>
        <div className="card"><div>На модерації</div><h3>{s.pendingModeration}</h3></div>
        <div className="card"><div>Мало на складі</div><h3>{s.lowStock}</h3></div>
      </div>
    </div>
  );
}

export function AdminProducts() {
  const [list, setList] = useState<any[]>([]);
  const load = () => api('/admin/products').then(setList);
  useEffect(() => { load(); }, []);
  const del = async (id: number) => { await api(`/admin/products/${id}`, { method: 'DELETE' }); load(); };
  return (
    <div>
      <h2>Товари</h2>
      <table className="table">
        <thead><tr><th>ID</th><th>Назва</th><th>Ціна</th><th>Статус</th><th></th></tr></thead>
        <tbody>
          {list.map(p => (
            <tr key={p.id}><td>{p.id}</td><td>{p.name}</td><td>{p.price} ₴</td><td>{p.status}</td><td><button className="btn danger" onClick={() => del(p.id)}>Видалити</button></td></tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export function AdminCategories() {
  const [list, setList] = useState<any[]>([]);
  const [name, setName] = useState('');
  const load = () => api('/categories').then(setList);
  useEffect(() => { load(); }, []);
  const create = async () => { await api('/categories', { method: 'POST', body: JSON.stringify({ name }) }); setName(''); load(); };
  return (
    <div>
      <h2>Категорії</h2>
      <div style={{ display: 'flex', gap: 10, marginBottom: 20 }}>
        <input className="input" value={name} onChange={e => setName(e.target.value)} placeholder="Назва" />
        <button className="btn" onClick={create}>Додати</button>
      </div>
      <ul>{list.map(c => <li key={c.id}>{c.name} ({c.productCount})</li>)}</ul>
    </div>
  );
}

export function AdminOrders() {
  const [list, setList] = useState<any[]>([]);
  const load = () => api('/admin/orders').then(setList);
  useEffect(() => { load(); }, []);
  const change = async (id: number, status: string) => { await api(`/admin/orders/${id}/status`, { method: 'PUT', body: JSON.stringify({ status }) }); load(); };
  return (
    <div>
      <h2>Замовлення</h2>
      <table className="table">
        <thead><tr><th>#</th><th>Клієнт</th><th>Сума</th><th>Статус</th><th>Дія</th></tr></thead>
        <tbody>
          {list.map(o => (
            <tr key={o.id}>
              <td>{o.id}</td><td>{o.firstName} {o.lastName}</td><td>{o.total} ₴</td><td>{o.status}</td>
              <td>
                <select value={o.status} onChange={e => change(o.id, e.target.value)}>
                  {['New', 'Confirmed', 'Processing', 'Shipped', 'Delivered', 'Completed', 'Cancelled'].map(s => <option key={s} value={s}>{s}</option>)}
                </select>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export function AdminUsers() {
  const [list, setList] = useState<any[]>([]);
  const [form, setForm] = useState({ email: '', password: 'Seller123!', firstName: '', lastName: '' });
  const load = () => api('/admin/users').then(setList);
  useEffect(() => { load(); }, []);
  const createSeller = async () => { await api('/admin/users/seller', { method: 'POST', body: JSON.stringify(form) }); load(); };
  const toggle = async (id: number) => { await api(`/admin/users/${id}/toggle`, { method: 'PUT' }); load(); };
  return (
    <div>
      <h2>Користувачі</h2>
      <h3>Створити продавця</h3>
      <div style={{ display: 'flex', gap: 10, marginBottom: 20 }}>
        <input className="input" placeholder="Email" value={form.email} onChange={e => setForm({ ...form, email: e.target.value })} />
        <input className="input" placeholder="Ім'я" value={form.firstName} onChange={e => setForm({ ...form, firstName: e.target.value })} />
        <input className="input" placeholder="Прізвище" value={form.lastName} onChange={e => setForm({ ...form, lastName: e.target.value })} />
        <button className="btn" onClick={createSeller}>Створити</button>
      </div>
      <table className="table">
        <thead><tr><th>ID</th><th>Email</th><th>Ім'я</th><th>Роль</th><th>Активний</th><th></th></tr></thead>
        <tbody>
          {list.map(u => (
            <tr key={u.id}><td>{u.id}</td><td>{u.email}</td><td>{u.firstName} {u.lastName}</td><td>{u.role}</td><td>{u.isActive ? 'Так' : 'Ні'}</td><td><button className="btn secondary" onClick={() => toggle(u.id)}>{u.isActive ? 'Блокувати' : 'Розблокувати'}</button></td></tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export function AdminModeration() {
  const [list, setList] = useState<any[]>([]);
  const load = () => api('/admin/moderation').then(setList);
  useEffect(() => { load(); }, []);
  const act = async (id: number, action: string) => { await api(`/admin/products/${id}/moderate`, { method: 'PUT', body: JSON.stringify({ action }) }); load(); };
  return (
    <div>
      <h2>Модерація товарів</h2>
      <table className="table">
        <thead><tr><th>ID</th><th>Назва</th><th>Ціна</th><th></th></tr></thead>
        <tbody>
          {list.map(p => (
            <tr key={p.id}><td>{p.id}</td><td>{p.name}</td><td>{p.price} ₴</td>
              <td>
                <button className="btn" onClick={() => act(p.id, 'approve')}>Схвалити</button>
                <button className="btn danger" style={{ marginLeft: 8 }} onClick={() => act(p.id, 'reject')}>Відхилити</button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
      {list.length === 0 && <div className="empty">Немає товарів на модерації</div>}
    </div>
  );
}

export function AdminCoupons() {
  const [list, setList] = useState<any[]>([]);
  const load = () => api('/admin/coupons').then(setList);
  useEffect(() => { load(); }, []);
  return <div><h2>Промокоди</h2>{list.map(c => <div key={c.id} className="card">{c.code} — {c.value}{c.type === 'Percent' ? '%' : '₴'}</div>)}</div>;
}

export function AdminBanners() {
  const [list, setList] = useState<any[]>([]);
  const load = () => api('/admin/banners').then(setList);
  useEffect(() => { load(); }, []);
  return <div><h2>Банери</h2>{list.map(b => <div key={b.id} className="card">{b.title}</div>)}</div>;
}

export function AdminBlog() {
  const [list, setList] = useState<any[]>([]);
  const load = () => api('/admin/blog').then(setList);
  useEffect(() => { load(); }, []);
  return <div><h2>Блог</h2>{list.map(b => <div key={b.id} className="card">{b.title}</div>)}</div>;
}
