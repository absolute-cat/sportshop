import { useEffect, useState } from 'react';
import { Link, useParams, useSearchParams } from 'react-router-dom';
import { api } from '../api';
import { useAuth } from '../auth';
import { useCart } from '../cart';

export function Home() {
  const [banners, setBanners] = useState<any[]>([]);
  const [popular, setPopular] = useState<any[]>([]);
  const [newItems, setNewItems] = useState<any[]>([]);
  const [hits, setHits] = useState<any[]>([]);
  const [posts, setPosts] = useState<any[]>([]);
  useEffect(() => {
    api('/banners').then(setBanners).catch(() => {});
    api('/products/popular').then(setPopular).catch(() => {});
    api('/products/new').then(setNewItems).catch(() => {});
    api('/products/hits').then(setHits).catch(() => {});
    api('/blog').then(setPosts).catch(() => {});
  }, []);
  return (
    <>
      <section className="hero">
        <div className="container">
          <h1>SPORTSHOP</h1>
          <p>Все для спорту в одному місці — харчування, одяг, взуття, інвентар</p>
          <Link to="/catalog" className="btn" style={{ marginTop: 20, display: 'inline-block' }}>Перейти до каталогу</Link>
        </div>
      </section>
      {banners.length > 0 && (
        <section className="section container">
          <div className="grid cols-2">
            {banners.map(b => (
              <div key={b.id} className="card" style={{ padding: 0, overflow: 'hidden' }}>
                <img src={b.imageUrl} alt={b.title} style={{ width: '100%', height: 200, objectFit: 'cover' }} />
                <div style={{ padding: 16 }}>
                  <h3>{b.title}</h3>
                  <p style={{ color: 'var(--muted)' }}>{b.subtitle}</p>
                  <Link to={b.linkUrl || '/catalog'} className="btn">Детальніше</Link>
                </div>
              </div>
            ))}
          </div>
        </section>
      )}
      <ProductSection title="Популярні товари" items={popular} />
      <ProductSection title="Новинки" items={newItems} />
      <ProductSection title="Хіти продажів" items={hits} />
      <section className="section container">
        <h2>Останні статті блогу</h2>
        <div className="grid cols-3">
          {posts.slice(0, 3).map(p => (
            <Link to={`/blog/${p.id}`} key={p.id} className="card">
              <img src={p.imageUrl} alt={p.title} style={{ width: '100%', height: 160, objectFit: 'cover', borderRadius: 8 }} />
              <h3>{p.title}</h3>
              <p style={{ color: 'var(--muted)' }}>{p.summary}</p>
            </Link>
          ))}
        </div>
      </section>
      <section className="section container">
        <div className="grid cols-4">
          {['Швидка доставка', 'Гарантія якості', 'Зручна оплата', 'Підтримка 24/7'].map(t => (
            <div key={t} className="card" style={{ textAlign: 'center' }}>{t}</div>
          ))}
        </div>
      </section>
    </>
  );
}

function ProductSection({ title, items }: { title: string; items: any[] }) {
  if (!items?.length) return null;
  return (
    <section className="section container">
      <h2>{title}</h2>
      <div className="grid cols-4">
        {items.map(p => <ProductCard key={p.id} p={p} />)}
      </div>
    </section>
  );
}

export function ProductCard({ p }: { p: any }) {
  const price = p.salePrice ?? p.price;
  return (
    <Link to={`/product/${p.id}`} className="product-card">
      <img src={p.imageUrl || 'https://via.placeholder.com/300'} alt={p.name} />
      <div className="info">
        {p.isHit && <span className="badge new">Хіт</span>}
        {p.salePrice && <span className="badge sale">-{Math.round((1 - p.salePrice / p.price) * 100)}%</span>}
        <div className="name">{p.name}</div>
        <div style={{ color: 'var(--muted)', fontSize: 13 }}>{p.brandName}</div>
        <div>
          <span className="price">{price} ₴</span>
          {p.salePrice && <span className="old-price">{p.price} ₴</span>}
        </div>
        <div className="stars">{'★'.repeat(Math.round(p.rating))} <span style={{ color: 'var(--muted)' }}>({p.reviewsCount})</span></div>
      </div>
    </Link>
  );
}

export function Catalog() {
  const [sp] = useSearchParams();
  const [products, setProducts] = useState<any>(null);
  const [categories, setCategories] = useState<any[]>([]);
  const [brands, setBrands] = useState<any[]>([]);
  const [filters, setFilters] = useState({ search: sp.get('search') || '', category: sp.get('category') || '', brand: '', minPrice: '', maxPrice: '', sort: 'newest', page: 1 });
  useEffect(() => { api('/categories').then(setCategories); api('/brands').then(setBrands); }, []);
  useEffect(() => {
    const params = new URLSearchParams();
    if (filters.search) params.set('search', filters.search);
    if (filters.category) params.set('category', filters.category);
    if (filters.brand) params.set('brand', filters.brand);
    if (filters.minPrice) params.set('minPrice', filters.minPrice);
    if (filters.maxPrice) params.set('maxPrice', filters.maxPrice);
    params.set('sort', filters.sort);
    params.set('page', String(filters.page));
    api('/products?' + params.toString()).then(setProducts);
  }, [filters]);
  return (
    <div className="container section">
      <h2>Каталог</h2>
      <div style={{ display: 'flex', gap: 20, flexWrap: 'wrap' }}>
        <aside style={{ width: 260 }}>
          <div className="card">
            <div className="form-row"><label>Пошук</label><input className="input" value={filters.search} onChange={e => setFilters({ ...filters, search: e.target.value, page: 1 })} /></div>
            <div className="form-row"><label>Категорія</label>
              <select className="input" value={filters.category} onChange={e => setFilters({ ...filters, category: e.target.value, page: 1 })}>
                <option value="">Всі</option>
                {categories.map((c: any) => <option key={c.id} value={c.id}>{c.name}</option>)}
              </select>
            </div>
            <div className="form-row"><label>Бренд</label>
              <select className="input" value={filters.brand} onChange={e => setFilters({ ...filters, brand: e.target.value, page: 1 })}>
                <option value="">Всі</option>
                {brands.map((b: any) => <option key={b.id} value={b.id}>{b.name}</option>)}
              </select>
            </div>
            <div className="form-row"><label>Ціна від</label><input className="input" type="number" value={filters.minPrice} onChange={e => setFilters({ ...filters, minPrice: e.target.value, page: 1 })} /></div>
            <div className="form-row"><label>Ціна до</label><input className="input" type="number" value={filters.maxPrice} onChange={e => setFilters({ ...filters, maxPrice: e.target.value, page: 1 })} /></div>
            <div className="form-row"><label>Сортування</label>
              <select className="input" value={filters.sort} onChange={e => setFilters({ ...filters, sort: e.target.value })}>
                <option value="newest">Новизна</option>
                <option value="price_asc">Ціна ↑</option>
                <option value="price_desc">Ціна ↓</option>
                <option value="rating">Рейтинг</option>
                <option value="popular">Популярність</option>
              </select>
            </div>
          </div>
        </aside>
        <div style={{ flex: 1 }}>
          {!products ? <div className="loading">Завантаження...</div> : (
            <>
              <div className="grid cols-3">
                {products.items.map((p: any) => <ProductCard key={p.id} p={p} />)}
              </div>
              <div style={{ marginTop: 20, display: 'flex', gap: 8, justifyContent: 'center' }}>
                {Array.from({ length: Math.ceil(products.total / products.pageSize) }, (_, i) => i + 1).map(n => (
                  <button key={n} className={'btn ' + (n === filters.page ? '' : 'secondary')} onClick={() => setFilters({ ...filters, page: n })}>{n}</button>
                ))}
              </div>
            </>
          )}
        </div>
      </div>
    </div>
  );
}

export function ProductPage() {
  const { id } = useParams();
  const [p, setP] = useState<any>(null);
  const [variant, setVariant] = useState<any>(null);
  const [qty, setQty] = useState(1);
  const { user } = useAuth();
  const { refresh } = useCart();
  useEffect(() => { api(`/products/${id}`).then(d => { setP(d); setVariant(d.variants?.[0]); }); }, [id]);
  if (!p) return <div className="loading">Завантаження...</div>;
  const price = variant?.salePrice ?? variant?.price ?? p.salePrice ?? p.price;
  const addToCart = async () => {
    await api('/cart', { method: 'POST', body: JSON.stringify({ productId: p.id, variantId: variant?.id, quantity: qty }) });
    refresh();
    alert('Додано до кошика');
  };
  const addToWishlist = async () => { await api(`/wishlist/${p.id}`, { method: 'POST' }); alert('Додано до обраного'); };
  return (
    <div className="container section">
      <div className="grid cols-2">
        <div>
          <img src={p.images?.[0]?.url || 'https://via.placeholder.com/500'} alt={p.name} style={{ width: '100%', borderRadius: 12 }} />
          <div style={{ display: 'flex', gap: 8, marginTop: 10 }}>
            {p.images?.map((i: any) => <img key={i.id} src={i.url} style={{ width: 70, height: 70, objectFit: 'cover', borderRadius: 8 }} />)}
          </div>
        </div>
        <div>
          <h1>{p.name}</h1>
          <div style={{ color: 'var(--muted)' }}>{p.brandName}</div>
          <div className="stars" style={{ margin: '8px 0' }}>{'★'.repeat(Math.round(p.rating))} ({p.reviewsCount})</div>
          <div style={{ fontSize: 32, color: 'var(--accent)', fontWeight: 700, margin: '12px 0' }}>
            {price} ₴ {variant?.salePrice && <span className="old-price">{variant.price} ₴</span>}
          </div>
          {p.variants?.length > 1 && (
            <div className="form-row">
              <label>Варіант</label>
              <select className="input" value={variant?.id} onChange={e => setVariant(p.variants.find((v: any) => v.id === +e.target.value))}>
                {p.variants.map((v: any) => <option key={v.id} value={v.id}>{v.attributes.map((a: any) => a.value).join(' / ')} — {v.price} ₴ ({v.stock} шт.)</option>)}
              </select>
            </div>
          )}
          <div className="form-row"><label>Кількість</label><input className="input" type="number" min={1} value={qty} onChange={e => setQty(+e.target.value)} style={{ width: 100 }} /></div>
          <div style={{ display: 'flex', gap: 10 }}>
            <button className="btn" onClick={addToCart} disabled={!variant || variant.stock <= 0}>{variant?.stock > 0 ? 'Додати до кошика' : 'Немає в наявності'}</button>
            <button className="btn secondary" onClick={addToWishlist}>♥ Обране</button>
          </div>
          <div style={{ marginTop: 24 }}>
            <h3>Опис</h3>
            <p>{p.description}</p>
            <h3>Характеристики</h3>
            <ul>{p.attributes?.map((a: any) => <li key={a.attributeDefinitionId}>{a.attributeName}: {a.value}</li>)}</ul>
          </div>
        </div>
      </div>
    </div>
  );
}

export function About() { return <div className="container section"><h2>Про SPORTSHOP</h2><p>Сучасний інтернет-магазин спортивних товарів.</p></div>; }
export function NotFound() { return <div className="container section"><h2>Сторінку не знайдено</h2><Link to="/" className="btn">На головну</Link></div>; }
