import {
  BarChart3,
  BookOpen,
  ClipboardCheck,
  GraduationCap,
  LogOut,
  Moon,
  RefreshCw,
  Settings,
  Sun,
  Wifi,
  WifiOff,
} from 'lucide-react';
import { useEffect, useState } from 'react';
import { useAuth } from '../context/AuthContext';
import { useAppData } from '../context/AppDataContext';
import { useTheme } from '../context/ThemeContext';

export function Layout({ activeView, onChangeView, children }) {
  const { user, logout } = useAuth();
  const { theme, toggleTheme } = useTheme();
  const {
    isOnline,
    simulatedOffline,
    setSimulatedOffline,
    pendingCount,
    isSyncing,
    syncPending,
    inconsistencias,
    showToast,
    toast,
  } = useAppData();
  const [now, setNow] = useState(() => new Date());

  useEffect(() => {
    const timer = window.setInterval(() => setNow(new Date()), 1000);
    return () => window.clearInterval(timer);
  }, []);

  const dateText = now.toLocaleDateString('es-AR', { weekday: 'long', day: '2-digit', month: '2-digit', year: 'numeric' });
  const timeText = now.toLocaleTimeString('es-AR', { hour: '2-digit', minute: '2-digit', second: '2-digit' });

  const navItems = [];
  if (user.rol === 'Preceptor' || user.rol === 'Admin') {
    navItems.push({
      id: 'preceptor',
      label: 'Entrada (Preceptor)',
      icon: ClipboardCheck,
      badge: inconsistencias.length > 0 ? inconsistencias.length : null,
    });
  }
  if (user.rol === 'Docente' || user.rol === 'Suplente') {
    navItems.push({
      id: 'docente',
      label: user.rol === 'Suplente' ? 'Cubrir Aula' : 'Mis Clases',
      icon: BookOpen,
    });
  }
  if (user.rol === 'Preceptor' || user.rol === 'Admin') {
    navItems.push({
      id: 'reportes',
      label: 'Reportes y Alertas',
      icon: BarChart3,
    });
  }
  if (user.rol === 'Admin') {
    navItems.push({
      id: 'admin',
      label: 'Gestión Escolar',
      icon: Settings,
    });
  }

  const handleSync = async () => {
    const result = await syncPending();
    if (result.skipped && !result.failed) return;
    if (result.failed || result.errors.length) {
      showToast(`No se pudieron sincronizar ${result.failed} cambio(s): ${result.errors[0]}`, 'warn');
    } else if (result.synced) {
      showToast(`Se sincronizaron ${result.synced} cambio(s).`);
    } else {
      showToast('No hay cambios pendientes para sincronizar.');
    }
  };

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand">
          <div className="brand-icon">
            <GraduationCap size={24} />
          </div>
          <div>
            <div className="brand-title">La Palmira</div>
            <div className="brand-sub">Asistencia Escolar</div>
          </div>
        </div>

        <div className="sidebar-account">
          <div className="user-card">
            <span className="user-name">{user.nombre} {user.apellido}</span>
            <span className="role-pill">{user.rol}</span>
            {user.isDemo && <span className="account-note">Modo demostración</span>}
          </div>
          <button type="button" className="btn btn-secondary" style={{ width: '100%' }} onClick={logout}>
            <LogOut size={16} /> Cerrar sesión
          </button>
        </div>

        <nav className="nav-list">
          {navItems.map((item) => {
            const Icon = item.icon;
            return (
              <button
                key={item.id}
                type="button"
                className={`nav-item ${activeView === item.id ? 'active' : ''}`}
                onClick={() => onChangeView(item.id)}
              >
                <Icon size={19} />
                <span>{item.label}</span>
                {item.badge ? <span className="nav-badge">{item.badge}</span> : null}
              </button>
            );
          })}
        </nav>

      </aside>

      <div className="main-area">
        <header className="topbar">
          <div style={{ fontSize: '0.9rem', color: 'var(--text-muted)', fontWeight: 600 }}>
            Colegio Secundario La Palmira · Itatí, Corrientes
          </div>

          <div className="topbar-right">
            <div className="current-date" aria-live="polite">
              <span>{dateText}</span>
              <strong>{timeText}</strong>
            </div>
            <div className="status-group">
            <span className={`conn-pill ${isOnline ? 'online' : 'offline'}`}>
              {isOnline ? <Wifi size={15} /> : <WifiOff size={15} />}
              {isOnline
                ? 'Conectado'
                : `Sin conexión · Guardado local${pendingCount > 0 ? ` (${pendingCount})` : ''}`}
            </span>

            {pendingCount > 0 && (
              <button
                type="button"
                className="btn btn-primary btn-sm"
                onClick={handleSync}
                disabled={isSyncing || !isOnline}
              >
                <RefreshCw size={14} />
                {isSyncing ? 'Sincronizando...' : `Sincronizar (${pendingCount})`}
              </button>
            )}

            <button
              type="button"
              className="btn btn-secondary btn-sm"
              onClick={() => setSimulatedOffline((v) => !v)}
              title="Permite probar cómo funciona la app cuando se corta internet"
            >
              {simulatedOffline ? 'Volver a conectar' : 'Probar sin internet'}
            </button>

            <button
              type="button"
              className="btn btn-secondary btn-sm"
              onClick={toggleTheme}
              title={theme === 'dark' ? 'Cambiar a modo claro' : 'Cambiar a modo oscuro'}
              aria-label={theme === 'dark' ? 'Cambiar a modo claro' : 'Cambiar a modo oscuro'}
            >
              {theme === 'dark' ? <Sun size={15} /> : <Moon size={15} />}
              {theme === 'dark' ? 'Modo claro' : 'Modo oscuro'}
            </button>
            </div>
          </div>
        </header>

        <main className="content">{children}</main>
      </div>

      {toast && <div className="toast">{toast.message}</div>}
    </div>
  );
}
