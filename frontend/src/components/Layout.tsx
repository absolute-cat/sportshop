import { useEffect, useState } from 'react';
import { Link, NavLink, Outlet, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../auth';
import { useCart } from '../cart';

export default function Layout() {
  const { user } = useAuth();
  const { count } = useCart();
  const nav = useNavigate();
  const { pathname } = useLocation();
  const [q, setQ] = useState('');
  const [open, setOpen] = useState(false);

  useEffect(() => { window.scrollTo(0, 0); setOpen(false); }, [pathname]);

  return (
    <>
      <header className="header">
        <div className="container header-in">
          <Link to="/" className="logo">SPORT<span>SHOP</span></Link>
          <nav className={'nav' + (open ? ' open' : '')}>
            <NavLink to="/" end>Головна</NavLink>
            <NavLink to="/catalog">Каталог</NavLink>
            <NavLink to="/about">Про нас</NavLink>
            {user?.role === 'Admin' && <NavLink to="/admin">Адмін-панель</NavLink>}
          </nav>
          <form className="hsearch" onSubmit={e => { e.preventDefault(); nav('/catalog?search=' + encodeURIComponent(q.trim())); }}>
            <input value={q} onChange={e => setQ(e.target.value)} placeholder="Пошук товарів…" aria-label="Пошук" />
          </form>
          <Link to="/cart" className="icon-btn cart-btn" aria-label="Кошик">🛒{count > 0 && <b className="cnt">{count}</b>}</Link>
          {user
            ? <Link to="/account" className="icon-btn" aria-label="Особистий кабінет" title={user.firstName}>👤</Link>
            : <Link to="/login" className="btn small">Увійти</Link>}
          <button className="icon-btn burger" onClick={() => setOpen(!open)} aria-label="Меню">☰</button>
        </div>
      </header>
      <main className="container main"><Outlet /></main>
      <footer className="footer"><div className="container">© 2026 SPORTSHOP — магазин спортивних товарів</div></footer>
    </>
  );
}
