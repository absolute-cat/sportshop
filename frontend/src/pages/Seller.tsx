import { useEffect, useState } from 'react';
import { api } from '../api';

export function SellerDashboard() {
  const [s, setS] = useState<any>(null);
  useEffect(() => { api('/seller/stats').then(setS); }, []);
  return <div><h2>Dashboard продавця</h2>{s && <div className="card">Товарів: {s.products}, Дохід: {s.revenue} ₴</div>}</div>;
}

export function SellerProducts() {
  const [list, setList] = useState<any[]>([]);
  const load = () => api('/seller/products').then(setList);
  useEffect(() => { load(); }, []);
  return (
    <div>
      <h2>Мої товари</h2>
      <table className="table">
        <thead><tr><th>ID</th><th>Назва</th><th>Ціна</th><th>Статус</th></tr></thead>
        <tbody>{list.map(p => <tr key={p.id}><td>{p.id}</td><td>{p.name}</td><td>{p.price} ₴</td><td>{p.status}</td></tr>)}</tbody>
      </table>
    </div>
  );
}
