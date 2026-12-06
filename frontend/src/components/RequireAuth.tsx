import { Navigate, Outlet } from 'react-router-dom';
import { useAuth } from '../auth';

export default function RequireAuth({ admin }: { admin?: boolean }) {
  const { user } = useAuth();
  if (!user) return <Navigate to="/login" replace />;
  if (admin && user.role !== 'Admin') return <Navigate to="/" replace />;
  return <Outlet />;
}
