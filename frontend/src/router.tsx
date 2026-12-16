import { Navigate, Outlet, createBrowserRouter, useNavigate } from 'react-router-dom';
import { Layout } from './components/Layout';
import { ProtectedRoute } from './components/ProtectedRoute';
import { useAuth } from './context/AuthContext';
import { AdminPage } from './pages/AdminPage';
import { AlumnoDetallePage } from './pages/AlumnoDetallePage';
import { AlumnosPage } from './pages/AlumnosPage';
import { DocentePage } from './pages/DocentePage';
import { LoginPage } from './pages/LoginPage';
import { NotFoundPage } from './pages/NotFoundPage';
import { PageLoader } from './components/PageLoader';
import { PreceptorPage } from './pages/PreceptorPage';
import { RegisterPage } from './pages/RegisterPage';
import { ReportesPage } from './pages/ReportesPage';

function defaultPathForRole(rol: string | undefined) {
  return rol === 'Docente' || rol === 'Suplente' ? '/docente' : '/preceptor';
}

function HomeRedirect() {
  const { user, loading } = useAuth();
  if (loading) return <PageLoader />;
  return <Navigate to={defaultPathForRole(user?.rol)} replace />;
}

function RegisterRoute() {
  const navigate = useNavigate();
  return <RegisterPage onSwitchToLogin={() => navigate('/login')} />;
}

function AlumnosAccess() {
  const { user } = useAuth();
  return user?.rol === 'Admin' || user?.rol === 'Preceptor'
    ? <Outlet />
    : <Navigate to="/" replace />;
}

export const router = createBrowserRouter([
  { path: '/login', element: <LoginPage /> },
  { path: '/register', element: <RegisterRoute /> },
  {
    path: '/',
    element: <ProtectedRoute />,
    children: [
      {
        element: <Layout />,
        children: [
          { index: true, element: <HomeRedirect /> },
          { path: 'admin', element: <AdminPage /> },
          { path: 'docente', element: <DocentePage /> },
          { path: 'preceptor', element: <PreceptorPage /> },
          { path: 'reportes', element: <ReportesPage /> },
          {
            path: 'alumnos',
            element: <AlumnosAccess />,
            children: [
              { index: true, element: <AlumnosPage /> },
              { path: ':id', element: <AlumnoDetallePage /> },
            ],
          },
          { path: '*', element: <NotFoundPage /> },
        ],
      },
    ],
  },
]);
