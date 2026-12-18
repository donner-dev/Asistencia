import {
  BarChart3,
  BookOpen,
  ClipboardCheck,
  LogOut,
  Moon,
  RefreshCw,
  Settings,
  Sun,
  UsersRound,
  Wifi,
  WifiOff,
} from 'lucide-react';
import { useEffect, useState } from 'react';
import { NavLink, Outlet } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useAppData } from '../context/AppDataContext';
import logo from '../assets/logo.png';

export function Layout() {
  const { user, logout } = useAuth();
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
    conflictos,
    descartarConflicto,
    descartarConflictos,
  } = useAppData();
  const [now, setNow] = useState(() => new Date());
  const [conflictModal, setConflictModal] = useState(false);
  const [isDarkMode, setIsDarkMode] = useState(() => document.documentElement.classList.contains('dark'));

  useEffect(() => {
    document.documentElement.classList.toggle('dark', isDarkMode);
    window.localStorage.setItem('theme', isDarkMode ? 'dark' : 'light');
  }, [isDarkMode]);

  useEffect(() => {
    const timer = window.setInterval(() => setNow(new Date()), 60000);
    return () => window.clearInterval(timer);
  }, []);

  const dateText = now.toLocaleDateString('es-AR', { weekday: 'long', day: '2-digit', month: '2-digit', year: 'numeric' });
  const timeText = now.toLocaleTimeString('es-AR', { hour: '2-digit', minute: '2-digit' });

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
  if (user.rol === 'Preceptor' || user.rol === 'Admin') {
    navItems.push({
      id: 'alumnos',
      label: 'Alumnos',
      icon: UsersRound,
    });
  }

  const handleSync = async () => {
    try {
      const result = await syncPending();
      if (result.skipped && !result.failed) return;
      if (result.failed || result.errors.length) {
        showToast(`No se pudieron sincronizar ${result.failed} cambio(s): ${result.errors[0]}`, 'warn');
      } else if (result.synced) {
        showToast(`Se sincronizaron ${result.synced} cambio(s).`);
      } else if (result.deferred) {
        showToast(`${result.deferred} cambio(s) esperan el próximo reintento automático.`);
      } else {
        showToast('No hay cambios pendientes para sincronizar.');
      }
    } catch (error) {
      showToast(`No se pudo completar la sincronización: ${error.message}`, 'warn');
    }
  };

  const handleDiscardAllConflicts = async () => {
    if (!window.confirm('Se eliminarán de este dispositivo los conflictos no sincronizados de tu cuenta. ¿Continuar?')) return;
    try {
      const discarded = await descartarConflictos();
      showToast(`${discarded} conflicto(s) descartado(s).`);
    } catch (error) {
      showToast(`No se pudieron limpiar los conflictos: ${error.message}`, 'warn');
    }
  };

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand">
          <div className="brand-icon">
            <img src={logo} alt="" className="h-full w-full rounded-full object-cover" />
          </div>
          <div>
            <div className="brand-title font-display">La Palmira</div>
            <div className="brand-sub">Asistencia Escolar</div>
          </div>
        </div>

        <div className="sidebar-account">
          <div className="user-card items-center text-center">
            <span className="user-name text-center text-[1.38rem]">{user.nombre} {user.apellido}</span>
            <span className="role-pill self-center">{user.rol}</span>
            {user.isDemo && <span className="account-note">Modo demostración</span>}
          </div>
          <button type="button" className="btn btn-secondary w-full" onClick={logout}>
            <LogOut size={16} /> Cerrar sesión
          </button>
        </div>

        <nav className="nav-list">
          {navItems.map((item) => {
            const Icon = item.icon;
            return (
              <NavLink
                key={item.id}
                to={`/${item.id}`}
                className={({ isActive }) => `nav-item no-underline ${isActive ? 'active' : ''}`}
              >
                <Icon size={19} />
                <span>{item.label}</span>
                {item.badge ? <span className="nav-badge">{item.badge}</span> : null}
              </NavLink>
            );
          })}
        </nav>

        <div className="sidebar-footer">
          <div className="status-group sidebar-status-group">
            <span className={`conn-pill ${isOnline ? 'online' : 'offline'}`}>
              {isOnline ? <Wifi size={15} /> : <WifiOff size={15} />}
              {isOnline ? 'Conectado' : `Sin conexión · Guardado local${pendingCount > 0 ? ` (${pendingCount})` : ''}`}
            </span>

            {pendingCount > 0 && (
              <button type="button" className="btn btn-primary btn-sm sidebar-action" onClick={handleSync} disabled={isSyncing || !isOnline}>
                <RefreshCw size={14} />
                {isSyncing ? 'Sincronizando...' : `Sincronizar (${pendingCount})`}
              </button>
            )}
            {conflictos.length > 0 && (
              <button
                type="button"
                className="sidebar-conflict"
                onClick={() => setConflictModal(true)}
              >
                {conflictos.length} conflicto(s) para revisar
              </button>
            )}
            <button type="button" className="btn btn-secondary btn-sm sidebar-action" onClick={() => setSimulatedOffline((v) => !v)}>
              {simulatedOffline ? 'Volver a conectar' : 'Probar sin internet'}
            </button>
            <button
              type="button"
              className="btn btn-secondary btn-sm sidebar-action"
              onClick={() => setIsDarkMode((enabled) => !enabled)}
              aria-label={isDarkMode ? 'Activar modo claro' : 'Activar modo oscuro'}
              aria-pressed={isDarkMode}
            >
              {isDarkMode ? <Sun size={16} /> : <Moon size={16} />}
              {isDarkMode ? 'Modo claro' : 'Modo oscuro'}
            </button>
          </div>
        </div>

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
          </div>
        </header>

        <main className="content flex-1"><Outlet /></main>
        <footer className="app-footer mt-auto w-full px-4 py-3 text-center text-sm">La Palmira · Asistencia Escolar · © {new Date().getFullYear()}</footer>
      </div>

      {conflictModal && (
        <div className="modal-backdrop" role="dialog" aria-modal="true" aria-label="Conflictos de sincronización">
          <div className="modal-card conflict-modal-card">
            <h3 style={{ marginTop: 0 }}>Conflictos de sincronización</h3>
            {conflictos.length === 0 && <p>No quedan conflictos pendientes.</p>}
            {conflictos.map((conflicto) => (
              <div className="conflict-item" key={conflicto.operacionId}>
                <strong>{conflicto.entidad}</strong>
                <div>{conflicto.claveUnica || conflicto.operacionId}</div>
                <p style={{ color: 'var(--danger)', marginBottom: 6 }}>{conflicto.ultimoError || 'El servidor rechazó el cambio.'}</p>
                <small>Revisá el dato original. Si el servidor ya aplicó el cambio, descartá este conflicto.</small>
              </div>
            ))}
            <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8, marginTop: 12, flexWrap: 'wrap' }}>
              {conflictos.map((conflicto) => (
                <button
                  key={`descartar-${conflicto.operacionId}`}
                  type="button"
                  className="btn btn-danger btn-sm"
                  onClick={() => descartarConflicto(conflicto.operacionId).catch((error) => showToast(`No se pudo descartar el conflicto: ${error.message}`, 'warn'))}
                >
                  Descartar {conflicto.entidad}
                </button>
              ))}
              {conflictos.length > 0 && (
                <button
                  type="button"
                  className="btn btn-danger btn-sm"
                  onClick={handleDiscardAllConflicts}
                >
                  Descartar todos los conflictos
                </button>
              )}
              <button type="button" className="btn btn-secondary" onClick={() => setConflictModal(false)}>Cerrar</button>
            </div>
          </div>
        </div>
      )}
      {toast && <div className="toast">{toast.message}</div>}
    </div>
  );
}
