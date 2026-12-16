import { useEffect, useState } from 'react';
import { Layout } from './components/Layout';
import { AppDataProvider } from './context/AppDataContext';
import { AuthProvider, useAuth } from './context/AuthContext';
import { AdminPage } from './pages/AdminPage';
import { DocentePage } from './pages/DocentePage';
import { LoginPage } from './pages/LoginPage';
import { PreceptorPage } from './pages/PreceptorPage';
import { ReportesPage } from './pages/ReportesPage';

function defaultViewForRole(rol) {
  if (rol === 'Docente' || rol === 'Suplente') return 'docente';
  return 'preceptor';
}

function AuthenticatedApp() {
  const { user, loading } = useAuth();
  const [activeView, setActiveView] = useState(() =>
    user ? defaultViewForRole(user.rol) : 'preceptor'
  );

  useEffect(() => {
    if (user) {
      setActiveView(defaultViewForRole(user.rol));
    }
  }, [user]);

  if (loading) {
    return <div className="login-page" aria-live="polite">Verificando sesión...</div>;
  }

  if (!user) {
    return <LoginPage />;
  }

  return (
    <Layout activeView={activeView} onChangeView={setActiveView}>
      {activeView === 'preceptor' && <PreceptorPage />}
      {activeView === 'docente' && <DocentePage />}
      {activeView === 'reportes' && <ReportesPage />}
      {activeView === 'admin' && <AdminPage />}
    </Layout>
  );
}

export default function App() {
  return (
    <AuthProvider>
      <AppDataProvider>
        <AuthenticatedApp />
      </AppDataProvider>
    </AuthProvider>
  );
}
