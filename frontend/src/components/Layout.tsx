import { Link, Outlet, useNavigate } from 'react-router-dom';
import { useAuth } from '../auth';
import { useCart } from '../cart';

export default function Layout() {
  const { user, logout } = useAuth();
  const { count } = useCart();
  const nav = useNavigate();
  return (
    <>
      <header className="header">
        <div className="container header-inner">
          <Link to="/" className="logo">SPORTSHOP</Link>
          <nav className="nav">
            <Link to="/catalog">Каталог</Link>
            <Link to="/about">Про нас</Link>
          </nav>
          <input className="input search" placeholder="Пошук товарів..." onKeyDown={e => { if (e.key === 'Enter') nav('/catalog?search=' + encodeURIComponent((e.target as HTMLInputElement).value)); }} />
          <Link to="/wishlist">♥</Link>
          <Link to="/cart">Кошик <span className="cart-badge">{count}</span></Link>
          {user ? (
            <>
              <Link to="/account">{user.firstName}</Link>
              {user.role !== 'Customer' && <Link to={user.role === 'Admin' ? '/admin' : '/seller'}>Панель</Link>}
              <button className="btn secondary" onClick={logout}>Вихід</button>
            </>
          ) : (
            <Link to="/login" className="btn">Увійти</Link>
          )}
        </div>
      </header>
      <main><Outlet /></main>
      <footer className="footer">
        <div className="container">
          <p>© 2026 SPORTSHOP. Всі права захищені.</p>
          <p>Контакти: info@sportshop.com | +380 44 123 45 67</p>
        </div>
      </footer>
    </>
  );
}
