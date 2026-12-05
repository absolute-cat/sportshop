import { Navigate, Outlet, useLocation } from 'react-router-dom';
import { useAuth } from '../auth';
import { Spinner } from '../ui';

// Закриті маршрути: лише для авторизованих; з параметром admin — лише для адміністратора
export default function RequireAuth({ admin }: { admin?: boolean }) {
  const { user, loading } = useAuth();
  const loc = useLocation();
  if (loading) return <Spinner />;
  if (!user) return <Navigate to="/login" state={{ from: loc.pathname }} replace />;
  if (admin && user.role !== 'Admin') return <Navigate to="/" replace />;
  return <Outlet />;
}
