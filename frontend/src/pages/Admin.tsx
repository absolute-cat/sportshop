import { FormEvent, useCallback, useEffect, useState } from 'react';
import { NavLink, Outlet } from 'react-router-dom';
import { api } from '../api';
import { AdminUser, Category, DELIVERY, Order, Paged, Product, STATUSES, STATUS_LABELS, OrderStatus, Stats, fmtDate, money } from '../types';
import { ErrorBox, Img, Modal, Spinner, StatusBadge, useToast } from '../ui';

export function AdminLayout() {
  return (
    <div className="admin">
      <aside className="card side">
        <NavLink to="/admin" end>Dashboard</NavLink>
        <NavLink to="/admin/products">Товари</NavLink>
        <NavLink to="/admin/categories">Категорії</NavLink>
        <NavLink to="/admin/orders">Замовлення</NavLink>
        <NavLink to="/admin/users">Користувачі</NavLink>
      </aside>
      <section><Outlet /></section>
    </div>
  );
}

// ---------- Dashboard ----------
export function Dashboard() {
  const [s, setS] = useState<Stats | null>(null);
  const [error, setError] = useState('');
  useEffect(() => { api.get<Stats>('/admin/stats').then(setS).catch(e => setError(e.message)); }, []);
  if (error) return <ErrorBox text={error} />;
  if (!s) return <Spinner />;
  const max = Math.max(...s.last7Days.map(d => d.revenue), 1);

  return (
    <>
      <h1>Dashboard</h1>
      <div className="stats">
        <div className="card pad"><div className="muted small">Замовлень</div><div className="stat">{s.ordersCount}</div></div>
        <div className="card pad"><div className="muted small">Виручка</div><div className="stat">{money(s.revenue)}</div></div>
        <div className="card pad"><div className="muted small">Користувачів</div><div className="stat">{s.usersCount}</div></div>
        <div className="card pad"><div className="muted small">Товарів у каталозі</div><div className="stat">{s.productsCount}</div></div>
        <div className="card pad"><div className="muted small">Продано одиниць</div><div className="stat">{s.itemsSold}</div></div>
      </div>

      <div className="card pad">
        <h3>Продажі за останні 7 днів</h3>
        <div className="bars">
          {s.last7Days.map(d => (
            <div key={d.date} className="bar-col" title={`${d.orders} замовл. · ${money(d.revenue)}`}>
              <div className="bar-val small muted">{d.revenue ? money(d.revenue) : ''}</div>
              <div className="bar" style={{ height: `${(d.revenue / max) * 100}%` }} />
              <div className="small muted">{d.date}</div>
            </div>
          ))}
        </div>
      </div>

      <h3>Останні замовлення</h3>
      <div className="card table-wrap">
        <table>
          <thead><tr><th>№</th><th>Клієнт</th><th>Дата</th><th>Сума</th><th>Статус</th></tr></thead>
          <tbody>
            {s.recentOrders.map(o => <tr key={o.id}><td>#{o.id}</td><td>{o.firstName} {o.lastName}</td><td>{fmtDate(o.createdAt)}</td><td>{money(o.total)}</td><td><StatusBadge status={o.status} /></td></tr>)}
            {s.recentOrders.length === 0 && <tr><td colSpan={5} className="muted center">Замовлень ще немає</td></tr>}
          </tbody>
        </table>
      </div>
    </>
  );
}

// ---------- Товари ----------
function ProductForm({ p, cats, onClose, onSaved }: { p: Product | null; cats: Category[]; onClose: () => void; onSaved: () => void }) {
  const toast = useToast();
  const [f, setF] = useState({
    name: p?.name ?? '', brand: p?.brand ?? '', categoryId: p?.categoryId ?? cats[0]?.id ?? 0,
    price: String(p?.price ?? ''), stock: String(p?.stock ?? '0'), image: p?.image ?? '📦',
    sizes: p?.sizes.join(', ') ?? '', colors: p?.colors.join(', ') ?? '',
    characteristics: p?.characteristics ?? '', description: p?.description ?? '', isPopular: p?.isPopular ?? false
  });
  const [busy, setBusy] = useState(false);
  const set = (k: keyof typeof f, v: string | number | boolean) => setF(prev => ({ ...prev, [k]: v }));
  const errs = {
    name: f.name.trim() ? '' : 'Вкажіть назву',
    price: Number(f.price) > 0 ? '' : 'Ціна має бути більшою за 0',
    stock: Number.isInteger(Number(f.stock)) && Number(f.stock) >= 0 ? '' : 'Кількість — ціле число від 0',
    category: f.categoryId ? '' : 'Оберіть категорію'
  };
  const valid = Object.values(errs).every(e => !e);

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    if (!valid) return;
    setBusy(true);
    const body = { ...f, price: Number(f.price), stock: Number(f.stock), categoryId: Number(f.categoryId) };
    try {
      if (p) await api.put(`/admin/products/${p.id}`, body); else await api.post('/admin/products', body);
      toast(p ? 'Товар оновлено' : 'Товар додано');
      onSaved();
    } catch (err) { toast((err as Error).message, 'err'); setBusy(false); }
  };

  return (
    <Modal title={p ? 'Редагування товару' : 'Новий товар'} onClose={onClose}>
      <form onSubmit={submit} noValidate>
        <div className="two">
          <label className="field"><span>Назва</span><input value={f.name} onChange={e => set('name', e.target.value)} />{errs.name && <small className="err">{errs.name}</small>}</label>
          <label className="field"><span>Бренд</span><input value={f.brand} onChange={e => set('brand', e.target.value)} /></label>
          <label className="field"><span>Категорія</span>
            <select value={f.categoryId} onChange={e => set('categoryId', Number(e.target.value))}>{cats.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}</select>
          </label>
          <label className="field"><span>Зображення (емодзі або URL)</span><input value={f.image} onChange={e => set('image', e.target.value)} /></label>
          <label className="field"><span>Ціна, ₴</span><input type="number" min="0" step="0.01" value={f.price} onChange={e => set('price', e.target.value)} />{errs.price && <small className="err">{errs.price}</small>}</label>
          <label className="field"><span>Кількість на складі</span><input type="number" min="0" value={f.stock} onChange={e => set('stock', e.target.value)} />{errs.stock && <small className="err">{errs.stock}</small>}</label>
          <label className="field"><span>Розміри (через кому)</span><input value={f.sizes} onChange={e => set('sizes', e.target.value)} placeholder="S, M, L" /></label>
          <label className="field"><span>Кольори (через кому)</span><input value={f.colors} onChange={e => set('colors', e.target.value)} placeholder="Чорний, Білий" /></label>
        </div>
        <label className="field"><span>Опис</span><textarea rows={3} value={f.description} onChange={e => set('description', e.target.value)} /></label>
        <label className="field"><span>Характеристики (кожна з нового рядка: Назва=Значення)</span><textarea rows={3} value={f.characteristics} onChange={e => set('characteristics', e.target.value)} /></label>
        <label className="check"><input type="checkbox" checked={f.isPopular} onChange={e => set('isPopular', e.target.checked)} />Показувати серед популярних</label>
        <div className="row-gap"><button className="btn accent" disabled={!valid || busy}>Зберегти</button><button type="button" className="btn ghost" onClick={onClose}>Скасувати</button></div>
      </form>
    </Modal>
  );
}

export function AdminProducts() {
  const toast = useToast();
  const [data, setData] = useState<Paged<Product> | null>(null);
  const [cats, setCats] = useState<Category[]>([]);
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState('');
  const [edit, setEdit] = useState<Product | 'new' | null>(null);

  const load = useCallback(() => {
    api.get<Paged<Product>>(`/products?pageSize=20&page=${page}&sort=new&search=${encodeURIComponent(search)}`)
      .then(setData).catch(e => toast(e.message, 'err'));
  }, [page, search]);
  useEffect(load, [load]);
  useEffect(() => { api.get<Category[]>('/categories').then(setCats).catch(() => {}); }, []);

  const remove = async (p: Product) => {
    if (!window.confirm(`Видалити товар «${p.name}»? Цю дію не можна скасувати.`)) return;
    try { await api.del(`/admin/products/${p.id}`); toast('Товар видалено'); load(); }
    catch (e) { toast((e as Error).message, 'err'); }
  };
  const pages = data ? Math.max(1, Math.ceil(data.total / data.pageSize)) : 1;

  return (
    <>
      <div className="sec-head"><h1>Товари</h1><button className="btn accent" onClick={() => setEdit('new')} disabled={cats.length === 0}>+ Додати товар</button></div>
      <input className="bigsearch-input" placeholder="Пошук за назвою…" value={search} onChange={e => { setSearch(e.target.value); setPage(1); }} />
      {!data ? <Spinner /> : (
        <div className="card table-wrap">
          <table>
            <thead><tr><th></th><th>Назва</th><th>Категорія</th><th>Ціна</th><th>Склад</th><th></th></tr></thead>
            <tbody>
              {data.items.map(p => (
                <tr key={p.id}>
                  <td className="tbl-img"><Img src={p.image} size={24} /></td>
                  <td><b>{p.name}</b><div className="muted small">{p.brand}</div></td>
                  <td>{p.categoryName}</td><td>{money(p.price)}</td>
                  <td className={p.stock === 0 ? 'err' : ''}>{p.stock}</td>
                  <td className="actions"><button className="btn small ghost" onClick={() => setEdit(p)}>Редагувати</button><button className="btn small danger-btn" onClick={() => remove(p)}>Видалити</button></td>
                </tr>
              ))}
              {data.items.length === 0 && <tr><td colSpan={6} className="muted center">Товарів не знайдено</td></tr>}
            </tbody>
          </table>
        </div>
      )}
      {pages > 1 && <div className="pager">{Array.from({ length: pages }, (_, i) => i + 1).map(n => <button key={n} className={'chip' + (n === page ? ' on' : '')} onClick={() => setPage(n)}>{n}</button>)}</div>}
      {edit && <ProductForm p={edit === 'new' ? null : edit} cats={cats} onClose={() => setEdit(null)} onSaved={() => { setEdit(null); load(); }} />}
    </>
  );
}

// ---------- Категорії ----------
export function AdminCategories() {
  const toast = useToast();
  const [cats, setCats] = useState<Category[] | null>(null);
  const [name, setName] = useState('');
  const [editId, setEditId] = useState<number | null>(null);
  const [editName, setEditName] = useState('');
  const load = () => api.get<Category[]>('/categories').then(setCats).catch(e => toast(e.message, 'err'));
  useEffect(() => { load(); }, []);

  const add = async (e: FormEvent) => {
    e.preventDefault();
    try { await api.post('/admin/categories', { name }); setName(''); toast('Категорію створено'); load(); }
    catch (err) { toast((err as Error).message, 'err'); }
  };
  const save = async (c: Category) => {
    try { await api.put(`/admin/categories/${c.id}`, { name: editName }); setEditId(null); toast('Категорію оновлено'); load(); }
    catch (err) { toast((err as Error).message, 'err'); }
  };
  const remove = async (c: Category) => {
    if (!window.confirm(`Видалити категорію «${c.name}»?`)) return;
    try { await api.del(`/admin/categories/${c.id}`); toast('Категорію видалено'); load(); }
    catch (err) { toast((err as Error).message, 'err'); }
  };

  return (
    <>
      <h1>Категорії</h1>
      <form className="row-gap" onSubmit={add}>
        <input className="grow bigsearch-input" placeholder="Назва нової категорії" value={name} onChange={e => setName(e.target.value)} />
        <button className="btn accent" disabled={!name.trim()}>Додати</button>
      </form>
      {!cats ? <Spinner /> : (
        <div className="card table-wrap">
          <table>
            <thead><tr><th>Назва</th><th>Товарів</th><th></th></tr></thead>
            <tbody>
              {cats.map(c => (
                <tr key={c.id}>
                  <td>{editId === c.id ? <input value={editName} onChange={e => setEditName(e.target.value)} autoFocus /> : <b>{c.name}</b>}</td>
                  <td>{c.productCount}</td>
                  <td className="actions">
                    {editId === c.id
                      ? <><button className="btn small accent" disabled={!editName.trim()} onClick={() => save(c)}>Зберегти</button><button className="btn small ghost" onClick={() => setEditId(null)}>Скасувати</button></>
                      : <><button className="btn small ghost" onClick={() => { setEditId(c.id); setEditName(c.name); }}>Редагувати</button><button className="btn small danger-btn" onClick={() => remove(c)}>Видалити</button></>}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </>
  );
}

// ---------- Замовлення ----------
export function AdminOrders() {
  const toast = useToast();
  const [orders, setOrders] = useState<Order[] | null>(null);
  const [filter, setFilter] = useState('');
  const load = useCallback(() => {
    setOrders(null);
    api.get<Order[]>('/admin/orders' + (filter ? `?status=${filter}` : '')).then(setOrders).catch(e => toast(e.message, 'err'));
  }, [filter]);
  useEffect(load, [load]);

  const changeStatus = async (o: Order, status: OrderStatus) => {
    if (status === 'Cancelled' && !window.confirm(`Скасувати замовлення №${o.id}? Товари повернуться на склад.`)) return;
    try {
      const upd = await api.put<Order>(`/admin/orders/${o.id}/status`, { status });
      setOrders(list => list?.map(x => (x.id === o.id ? upd : x)) ?? null);
      toast('Статус змінено');
    } catch (err) { toast((err as Error).message, 'err'); }
  };

  return (
    <>
      <div className="sec-head">
        <h1>Замовлення</h1>
        <select value={filter} onChange={e => setFilter(e.target.value)}>
          <option value="">Усі статуси</option>
          {STATUSES.map(s => <option key={s} value={s}>{STATUS_LABELS[s]}</option>)}
        </select>
      </div>
      {!orders ? <Spinner /> : orders.length === 0 ? <div className="empty muted">Замовлень немає</div> : orders.map(o => (
        <details key={o.id} className="card order">
          <summary>
            <b>№{o.id}</b><span>{o.firstName} {o.lastName}</span><span className="muted">{fmtDate(o.createdAt)}</span><b>{money(o.total)}</b><StatusBadge status={o.status} />
          </summary>
          <div className="order-body">
            {o.items.map((i, k) => <div key={k} className="srow"><span>{i.productName} × {i.quantity}{i.size ? `, ${i.size}` : ''}{i.color ? `, ${i.color}` : ''}</span><span>{money(i.unitPrice * i.quantity)}</span></div>)}
            <div className="muted small">Тел.: {o.phone} · {o.email}</div>
            <div className="muted small">Доставка: {DELIVERY.find(d => d.id === o.deliveryMethod)?.label}{o.city ? `, ${o.city}, ${o.address}` : ''} · Оплата: {o.paymentMethod === 'card' ? 'карткою' : 'післяплата'}</div>
            <label className="status-sel">Змінити статус:{' '}
              <select value={o.status} disabled={o.status === 'Cancelled'} onChange={e => changeStatus(o, e.target.value as OrderStatus)}>
                {STATUSES.map(s => <option key={s} value={s}>{STATUS_LABELS[s]}</option>)}
              </select>
            </label>
          </div>
        </details>
      ))}
    </>
  );
}

// ---------- Користувачі ----------
export function AdminUsers() {
  const [users, setUsers] = useState<AdminUser[] | null>(null);
  const [error, setError] = useState('');
  useEffect(() => { api.get<AdminUser[]>('/admin/users').then(setUsers).catch(e => setError(e.message)); }, []);
  if (error) return <ErrorBox text={error} />;
  if (!users) return <Spinner />;
  return (
    <>
      <h1>Користувачі</h1>
      <div className="card table-wrap">
        <table>
          <thead><tr><th>Ім'я</th><th>Email</th><th>Телефон</th><th>Роль</th><th>Реєстрація</th><th>Замовлень</th></tr></thead>
          <tbody>
            {users.map(u => <tr key={u.id}><td>{u.firstName} {u.lastName}</td><td>{u.email}</td><td>{u.phone}</td><td>{u.role === 'Admin' ? 'Адміністратор' : 'Користувач'}</td><td>{fmtDate(u.createdAt)}</td><td>{u.ordersCount}</td></tr>)}
          </tbody>
        </table>
      </div>
    </>
  );
}
