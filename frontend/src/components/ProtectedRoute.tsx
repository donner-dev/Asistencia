import { Navigate, Outlet, useLocation } from 'react-router-dom';
import { AppDataProvider } from '../context/AppDataContext';
import { useAuth } from '../context/AuthContext';
import { PageLoader } from './PageLoader';

export function ProtectedRoute() {
  const { user, loading } = useAuth();
  const location = useLocation();

  if (loading) return <PageLoader />;
  if (!user) {
    const returnUrl = `${location.pathname}${location.search}${location.hash}`;
    return <Navigate to={`/login?returnUrl=${encodeURIComponent(returnUrl)}`} replace />;
  }

  return (
    <AppDataProvider key={user.usuarioId}>
      <Outlet />
    </AppDataProvider>
  );
}
