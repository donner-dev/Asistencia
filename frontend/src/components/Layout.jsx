import {
  BarChart3,
  BookOpen,
  ClipboardCheck,
  GraduationCap,
  LogOut,
  RefreshCw,
  Settings,
  Wifi,
  WifiOff,
} from 'lucide-react';
import { useAuth } from '../context/AuthContext';
import { useAppData } from '../context/AppDataContext';

export function Layout({ activeView, onChangeView, children }) {
  const { user, logout } = useAuth();
  const {
    isOnline,
    simulatedOffline,
    setSimulatedOffline,
    pendingCount,
    syncPending,
    inconsistencias,
    toast,
  } = useAppData();

  const navItems = [];
  if (user.rol === 'Preceptor' || user.rol === 'Admin') {
    navItems.push({
      id: 'preceptor',
      label: 'Entrada (Preceptor)',
      icon: ClipboardCheck,
      badge: inconsistencias.length > 0 ? inconsistencias.length : null,
    });
  }
  if (user.rol === 'Docente' || user.rol === 'Suplente' || user.rol === 'Admin') {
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

        <div className="sidebar-footer">
          <div className="user-card">
            <span className="user-name">
              {user.nombre} {user.apellido}
            </span>
            <span className="role-pill">{user.rol}</span>
            {user.isDemo && (
              <span style={{ fontSize: '0.75rem', color: 'var(--text-light)' }}>
                Modo demostración
              </span>
            )}
          </div>
          <button
            type="button"
            className="btn btn-secondary"
            style={{ width: '100%' }}
            onClick={logout}
          >
            <LogOut size={16} />
            Cerrar sesión
          </button>
        </div>
      </aside>

      <div className="main-area">
        <header className="topbar">
          <div style={{ fontSize: '0.9rem', color: 'var(--text-muted)', fontWeight: 600 }}>
            Colegio Secundario La Palmira · Itatí, Corrientes
          </div>

          <div className="status-group">
            <span className={`conn-pill ${isOnline ? 'online' : 'offline'}`}>
              {isOnline ? <Wifi size={15} /> : <WifiOff size={15} />}
              {isOnline
                ? 'Conectado'
                : `Sin conexión · Guardado local${pendingCount > 0 ? ` (${pendingCount})` : ''}`}
            </span>

            {pendingCount > 0 && (
              <button type="button" className="btn btn-primary btn-sm" onClick={syncPending}>
                <RefreshCw size={14} />
                Sincronizar ({pendingCount})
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
          </div>
        </header>

        <main className="content">{children}</main>
      </div>

      {toast && <div className="toast">{toast.message}</div>}
    </div>
  );
}
