import { useEffect, useState } from 'react';
import { Layout } from './components/Layout';
import { AppDataProvider } from './context/AppDataContext';
import { AuthProvider, useAuth } from './context/AuthContext';
import { ThemeProvider } from './context/ThemeContext';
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
  const { user } = useAuth();
  const [activeView, setActiveView] = useState(() =>
    user ? defaultViewForRole(user.rol) : 'preceptor'
  );

  useEffect(() => {
    if (user) {
      setActiveView(defaultViewForRole(user.rol));
    }
  }, [user]);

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
    <ThemeProvider>
      <AuthProvider>
        <AppDataProvider>
          <AuthenticatedApp />
        </AppDataProvider>
      </AuthProvider>
    </ThemeProvider>
  );
}
