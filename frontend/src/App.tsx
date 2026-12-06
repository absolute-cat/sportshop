import { Route, Routes } from 'react-router-dom';
import Layout from './components/Layout';
import RequireAuth from './components/RequireAuth';
import { About, Catalog, Home, NotFound, ProductPage, ProductCard } from './pages/Shop';
import { CartPage, Checkout, OrderDone } from './pages/Checkout';
import { Account, Login, Register } from './pages/Account';
import { AdminCategories, AdminLayout, AdminOrders, AdminProducts, AdminUsers, Dashboard, AdminModeration, AdminCoupons, AdminBanners, AdminBlog } from './pages/Admin';
import { SellerDashboard, SellerProducts } from './pages/Seller';

export default function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route path="/" element={<Home />} />
        <Route path="/catalog" element={<Catalog />} />
        <Route path="/product/:id" element={<ProductPage />} />
        <Route path="/cart" element={<CartPage />} />
        <Route path="/about" element={<About />} />
        <Route path="/login" element={<Login />} />
        <Route path="/register" element={<Register />} />

        <Route element={<RequireAuth />}>
          <Route path="/checkout" element={<Checkout />} />
          <Route path="/order/:id" element={<OrderDone />} />
          <Route path="/account" element={<Account />} />
        </Route>

        <Route element={<RequireAuth admin />}>
          <Route path="/admin" element={<AdminLayout />}>
            <Route index element={<Dashboard />} />
            <Route path="products" element={<AdminProducts />} />
            <Route path="categories" element={<AdminCategories />} />
            <Route path="orders" element={<AdminOrders />} />
            <Route path="users" element={<AdminUsers />} />
            <Route path="moderation" element={<AdminModeration />} />
            <Route path="coupons" element={<AdminCoupons />} />
            <Route path="banners" element={<AdminBanners />} />
            <Route path="blog" element={<AdminBlog />} />
          </Route>
        </Route>

        <Route path="/seller" element={<RequireAuth />}>
          <Route index element={<SellerDashboard />} />
          <Route path="products" element={<SellerProducts />} />
        </Route>

        <Route path="*" element={<NotFound />} />
      </Route>
    </Routes>
  );
}
