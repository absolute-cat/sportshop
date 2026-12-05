import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { api } from '../api';
import { useCart } from '../cart';
import { Category, Paged, Product, money } from '../types';
import { ErrorBox, Img, Spinner, useToast } from '../ui';

export function ProductCard({ p }: { p: Product }) {
  const { add } = useCart();
  const nav = useNavigate();
  const toast = useToast();
  const quick = () => {
    if (p.sizes.length || p.colors.length) { nav(`/product/${p.id}`); return; } // потрібно обрати розмір / колір
    const err = add(p, 1, null, null);
    err ? toast(err, 'err') : toast('Товар додано до кошика');
  };
  return (
    <div className="card pcard">
      <Link to={`/product/${p.id}`} className="pimg"><Img src={p.image} size={64} /></Link>
      <div className="pbody">
        <div className="muted small">{p.categoryName}</div>
        <Link to={`/product/${p.id}`} className="pname">{p.name}</Link>
        <div className="small muted">★ {p.rating.toFixed(1)} · {p.reviewsCount} відгуків</div>
        <div className="prow">
          <b>{money(p.price)}</b>
          <button className="btn-sq" disabled={p.stock === 0} onClick={quick} title="До кошика" aria-label="До кошика">+</button>
        </div>
      </div>
      {p.stock === 0 && <span className="tag">Немає в наявності</span>}
    </div>
  );
}

export function Home() {
  const [cats, setCats] = useState<Category[]>([]);
  const [popular, setPopular] = useState<Product[] | null>(null);
  const [error, setError] = useState('');
  useEffect(() => {
    api.get<Category[]>('/categories').then(setCats).catch(e => setError(e.message));
    api.get<Product[]>('/products/popular').then(setPopular).catch(e => setError(e.message));
  }, []);
  const icons: Record<string, string> = { 'Взуття': '👟', 'Одяг': '👕', 'Інвентар': '🏋️', 'Аксесуари': '🎒' };

  return (
    <>
      <section className="hero">
        <div>
          <h1>Спортивні товари для активного життя</h1>
          <p>Якісний спортивний одяг, взуття, інвентар та аксесуари для тренувань і активного відпочинку.</p>
          <Link to="/catalog" className="btn accent">Перейти до каталогу</Link>
        </div>
        <div className="hero-art">👟</div>
      </section>

      {error && <ErrorBox text={error} />}

      <div className="sec-head"><h2>Категорії</h2><Link to="/catalog">Переглянути все</Link></div>
      <div className="cats">
        {cats.map(c => (
          <Link key={c.id} to={`/catalog?category=${c.id}`} className="card cat">
            <span className="cat-ico">{icons[c.name] ?? '🏅'}</span>
            <div><b>{c.name}</b><div className="muted small">{c.productCount} товарів</div></div>
          </Link>
        ))}
      </div>

      <div className="sec-head"><h2>Популярні товари</h2><Link to="/catalog">Переглянути все</Link></div>
      {!popular ? <Spinner /> : <div className="grid">{popular.map(p => <ProductCard key={p.id} p={p} />)}</div>}
    </>
  );
}

const SIZES = ['S', 'M', 'L', 'XL', '40', '41', '42', '43', '44', '45'];

export function Catalog() {
  const [sp, setSp] = useSearchParams();
  const [data, setData] = useState<Paged<Product> | null>(null);
  const [cats, setCats] = useState<Category[]>([]);
  const [brands, setBrands] = useState<string[]>([]);
  const [error, setError] = useState('');
  const [search, setSearch] = useState(sp.get('search') ?? '');
  const [min, setMin] = useState(sp.get('minPrice') ?? '');
  const [max, setMax] = useState(sp.get('maxPrice') ?? '');
  const [filtersOpen, setFiltersOpen] = useState(false);
  const qs = sp.toString();

  useEffect(() => {
    api.get<Category[]>('/categories').then(setCats).catch(() => {});
    api.get<string[]>('/products/brands').then(setBrands).catch(() => {});
  }, []);

  useEffect(() => {
    setData(null); setError('');
    setSearch(sp.get('search') ?? ''); setMin(sp.get('minPrice') ?? ''); setMax(sp.get('maxPrice') ?? '');
    api.get<Paged<Product>>('/products?' + qs).then(setData).catch(e => setError(e.message));
  }, [qs]);

  const update = (fn: (n: URLSearchParams) => void) => { const n = new URLSearchParams(sp); fn(n); n.delete('page'); setSp(n); };
  const setOne = (k: string, v: string | null) => update(n => (v ? n.set(k, v) : n.delete(k)));
  const toggle = (k: string, v: string) => update(n => {
    const cur = n.getAll(k); n.delete(k);
    (cur.includes(v) ? cur.filter(x => x !== v) : [...cur, v]).forEach(x => n.append(k, x));
  });
  const applyPrice = () => update(n => {
    min ? n.set('minPrice', min) : n.delete('minPrice');
    max ? n.set('maxPrice', max) : n.delete('maxPrice');
  });
  const goPage = (p: number) => { const n = new URLSearchParams(sp); n.set('page', String(p)); setSp(n); window.scrollTo(0, 0); };

  const pages = data ? Math.max(1, Math.ceil(data.total / data.pageSize)) : 1;
  const curPage = Number(sp.get('page') ?? 1);

  return (
    <>
      <h1>Каталог товарів</h1>
      <form className="bigsearch" onSubmit={e => { e.preventDefault(); setOne('search', search.trim() || null); }}>
        <input value={search} onChange={e => setSearch(e.target.value)} placeholder="Пошук товарів за назвою, брендом або описом…" />
        <button className="btn">Знайти</button>
      </form>

      <button className="btn ghost filters-toggle" onClick={() => setFiltersOpen(!filtersOpen)}>Фільтри</button>
      <div className="catalog">
        <aside className={'card filters' + (filtersOpen ? ' open' : '')}>
          <div className="sec-head"><b>Фільтри</b><a href="#reset" onClick={e => { e.preventDefault(); setSp(new URLSearchParams()); }}>Скинути</a></div>

          <h4>Категорія</h4>
          {cats.map(c => (
            <label key={c.id} className="check"><input type="checkbox" checked={sp.getAll('category').includes(String(c.id))} onChange={() => toggle('category', String(c.id))} />{c.name}</label>
          ))}

          <h4>Ціна, ₴</h4>
          <div className="price-row">
            <input type="number" min={0} placeholder="від" value={min} onChange={e => setMin(e.target.value)} />
            <input type="number" min={0} placeholder="до" value={max} onChange={e => setMax(e.target.value)} />
          </div>

          <h4>Бренд</h4>
          {brands.map(b => (
            <label key={b} className="check"><input type="checkbox" checked={sp.getAll('brand').includes(b)} onChange={() => toggle('brand', b)} />{b}</label>
          ))}

          <h4>Розмір</h4>
          <div className="chips">
            {SIZES.map(s => (
              <button key={s} className={'chip' + (sp.get('size') === s ? ' on' : '')} onClick={() => setOne('size', sp.get('size') === s ? null : s)}>{s}</button>
            ))}
          </div>
          <button className="btn full" onClick={applyPrice}>Застосувати фільтри</button>
        </aside>

        <section>
          <div className="toolbar">
            <span className="muted">{data ? `Знайдено ${data.total} товарів` : ''}</span>
            <label>Сортування:{' '}
              <select value={sp.get('sort') ?? ''} onChange={e => setOne('sort', e.target.value || null)}>
                <option value="">За популярністю</option>
                <option value="price_asc">Спочатку дешевші</option>
                <option value="price_desc">Спочатку дорожчі</option>
                <option value="rating">За рейтингом</option>
                <option value="new">Новинки</option>
              </select>
            </label>
          </div>
          {error && <ErrorBox text={error} />}
          {!data && !error && <Spinner />}
          {data && data.items.length === 0 && <div className="empty"><h3>Нічого не знайдено</h3><p className="muted">Змініть параметри пошуку або скиньте фільтри.</p></div>}
          {data && <div className="grid">{data.items.map(p => <ProductCard key={p.id} p={p} />)}</div>}
          {pages > 1 && (
            <div className="pager">
              {Array.from({ length: pages }, (_, i) => i + 1).map(p => (
                <button key={p} className={'chip' + (p === curPage ? ' on' : '')} onClick={() => goPage(p)}>{p}</button>
              ))}
            </div>
          )}
        </section>
      </div>
    </>
  );
}

export function ProductPage() {
  const { id } = useParams();
  const { add } = useCart();
  const toast = useToast();
  const nav = useNavigate();
  const [p, setP] = useState<Product | null>(null);
  const [error, setError] = useState('');
  const [size, setSize] = useState<string | null>(null);
  const [color, setColor] = useState<string | null>(null);
  const [qty, setQty] = useState(1);

  useEffect(() => {
    setP(null); setError('');
    api.get<Product>('/products/' + id).then(x => { setP(x); setSize(x.sizes[0] ?? null); setColor(x.colors[0] ?? null); setQty(1); })
      .catch(e => setError(e.message));
  }, [id]);

  if (error) return <><ErrorBox text={error} /><Link to="/catalog" className="btn">До каталогу</Link></>;
  if (!p) return <Spinner />;

  const specs = p.characteristics.split('\n').filter(Boolean).map(l => l.split('='));
  const addToCart = (go: boolean) => {
    const err = add(p, qty, size, color);
    if (err) { toast(err, 'err'); return; }
    toast('Товар додано до кошика');
    if (go) nav('/cart');
  };

  return (
    <div className="product">
      <div className="card product-img"><Img src={p.image} size={160} /></div>
      <div>
        <div className="muted small"><Link to="/catalog">Каталог</Link> / {p.categoryName}</div>
        <h1>{p.name}</h1>
        <div className="muted">★ {p.rating.toFixed(1)} · {p.reviewsCount} відгуків · {p.brand}</div>
        <div className="price-big">{money(p.price)}</div>
        <p>{p.description}</p>

        {p.sizes.length > 0 && <><h4>Розмір</h4><div className="chips">{p.sizes.map(s => <button key={s} className={'chip' + (s === size ? ' on' : '')} onClick={() => setSize(s)}>{s}</button>)}</div></>}
        {p.colors.length > 0 && <><h4>Колір</h4><div className="chips">{p.colors.map(c => <button key={c} className={'chip' + (c === color ? ' on' : '')} onClick={() => setColor(c)}>{c}</button>)}</div></>}

        <p className={p.stock > 0 ? 'ok' : 'err'}>{p.stock > 0 ? `✓ В наявності: ${p.stock} шт.` : 'Немає в наявності'}</p>

        <div className="buy-row">
          <div className="stepper">
            <button onClick={() => setQty(Math.max(1, qty - 1))} aria-label="Менше">−</button>
            <span>{qty}</span>
            <button onClick={() => setQty(Math.min(p.stock, qty + 1))} aria-label="Більше">+</button>
          </div>
          <button className="btn accent grow" disabled={p.stock === 0} onClick={() => addToCart(false)}>Додати до кошика</button>
          <button className="btn grow" disabled={p.stock === 0} onClick={() => addToCart(true)}>Купити зараз</button>
        </div>

        {specs.length > 0 && (
          <div className="card specs">
            <h4>Характеристики</h4>
            {specs.map(([k, v]) => <div key={k} className="spec"><span className="muted">{k}</span><b>{v}</b></div>)}
          </div>
        )}
      </div>
    </div>
  );
}

export function About() {
  return (
    <div className="narrow">
      <h1>Про нас</h1>
      <p>SPORTSHOP — інтернет-магазин спортивного одягу, взуття, інвентарю та аксесуарів. Ми допомагаємо швидко знайти потрібний товар, оформити замовлення онлайн і відстежувати його статус в особистому кабінеті.</p>
      <p>Доставка по Україні службою «Нова пошта», кур'єром або самовивіз. Оплата карткою онлайн або післяплатою.</p>
    </div>
  );
}

export function NotFound() {
  return <div className="empty"><h1>404</h1><p className="muted">Сторінку не знайдено</p><Link className="btn" to="/">На головну</Link></div>;
}
