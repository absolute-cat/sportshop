import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { api } from '../api';
import { useCart } from '../cart';

export function CartPage() {
  const [items, setItems] = useState<any[]>([]);
  const { refresh } = useCart();
  const load = () => api('/cart').then(setItems);
  useEffect(() => { load(); }, []);
  const update = async (id: number, q: number) => { await api(`/cart/${id}`, { method: 'PUT', body: JSON.stringify(q) }); load(); refresh(); };
  const remove = async (id: number) => { await api(`/cart/${id}`, { method: 'DELETE' }); load(); refresh(); };
  const total = items.reduce((s, i) => s + i.unitPrice * i.quantity, 0);
  return (
    <div className="container section">
      <h2>Кошик</h2>
      {items.length === 0 ? <div className="empty">Кошик порожній</div> : (
        <>
          <table className="table">
            <thead><tr><th>Товар</th><th>Ціна</th><th>Кількість</th><th>Сума</th><th></th></tr></thead>
            <tbody>
              {items.map(i => (
                <tr key={i.id}>
                  <td>{i.productName} {i.variantInfo && <span style={{ color: 'var(--muted)' }}>({i.variantInfo})</span>}</td>
                  <td>{i.unitPrice} ₴</td>
                  <td><input type="number" min={1} value={i.quantity} onChange={e => update(i.id, +e.target.value)} style={{ width: 60 }} /></td>
                  <td>{(i.unitPrice * i.quantity).toFixed(2)} ₴</td>
                  <td><button className="btn danger" onClick={() => remove(i.id)}>✕</button></td>
                </tr>
              ))}
            </tbody>
          </table>
          <div style={{ textAlign: 'right', marginTop: 20, fontSize: 20, fontWeight: 700 }}>Разом: {total.toFixed(2)} ₴</div>
          <div style={{ textAlign: 'right', marginTop: 10 }}><Link to="/checkout" className="btn">Оформити замовлення</Link></div>
        </>
      )}
    </div>
  );
}

export function Checkout() {
  const nav = useNavigate();
  const { refresh } = useCart();
  const [form, setForm] = useState({ firstName: '', lastName: '', phone: '', email: '', deliveryMethod: 'novaposhta', city: '', address: '', paymentMethod: 'cod', couponCode: '' });
  const submit = async () => {
    const order = await api('/orders', { method: 'POST', body: JSON.stringify(form) });
    await api('/cart', { method: 'DELETE' }).catch(() => {});
    refresh();
    nav(`/order/${order.id}`);
  };
  return (
    <div className="container section" style={{ maxWidth: 600 }}>
      <h2>Оформлення замовлення</h2>
      {['firstName', 'lastName', 'phone', 'email'].map(k => (
        <div className="form-row" key={k}><label>{k}</label><input className="input" value={(form as any)[k]} onChange={e => setForm({ ...form, [k]: e.target.value })} /></div>
      ))}
      <div className="form-row"><label>Доставка</label>
        <select className="input" value={form.deliveryMethod} onChange={e => setForm({ ...form, deliveryMethod: e.target.value })}>
          <option value="novaposhta">Нова пошта</option><option value="courier">Кур'єр</option><option value="pickup">Самовивіз</option>
        </select>
      </div>
      <div className="form-row"><label>Місто</label><input className="input" value={form.city} onChange={e => setForm({ ...form, city: e.target.value })} /></div>
      <div className="form-row"><label>Адреса / відділення</label><input className="input" value={form.address} onChange={e => setForm({ ...form, address: e.target.value })} /></div>
      <div className="form-row"><label>Оплата</label>
        <select className="input" value={form.paymentMethod} onChange={e => setForm({ ...form, paymentMethod: e.target.value })}>
          <option value="cod">При отриманні</option><option value="card">Карткою (демо)</option>
        </select>
      </div>
      <div className="form-row"><label>Промокод</label><input className="input" value={form.couponCode} onChange={e => setForm({ ...form, couponCode: e.target.value })} /></div>
      <button className="btn" onClick={submit}>Підтвердити замовлення</button>
    </div>
  );
}

export function OrderDone() {
  const { id } = useParams();
  const [o, setO] = useState<any>(null);
  useEffect(() => { api(`/orders/${id}`).then(setO); }, [id]);
  if (!o) return <div className="loading">...</div>;
  return <div className="container section"><h2>Замовлення #{o.id} оформлено!</h2><p>Статус: {o.status}</p><p>Сума: {o.total} ₴</p><Link to="/catalog" className="btn">Продовжити покупки</Link></div>;
}
