import { Navigate, Outlet, createBrowserRouter, useNavigate } from 'react-router-dom';
import { Layout } from './components/Layout';
import { ProtectedRoute } from './components/ProtectedRoute';
import { RoleAccess } from './components/RoleAccess';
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
  return (
    <RoleAccess roles={['Admin', 'Preceptor']}>
      <Outlet />
    </RoleAccess>
  );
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
          { path: 'admin', element: <RoleAccess roles={['Admin']}><AdminPage /></RoleAccess> },
          { path: 'docente', element: <RoleAccess roles={['Docente', 'Suplente']}><DocentePage /></RoleAccess> },
          { path: 'preceptor', element: <RoleAccess roles={['Admin', 'Preceptor']}><PreceptorPage /></RoleAccess> },
          { path: 'reportes', element: <RoleAccess roles={['Admin', 'Preceptor']}><ReportesPage /></RoleAccess> },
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
