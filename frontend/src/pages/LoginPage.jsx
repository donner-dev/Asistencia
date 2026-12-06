import { GraduationCap, LogIn, ShieldCheck } from 'lucide-react';
import { useState } from 'react';
import { useAuth } from '../context/AuthContext';
import { api } from '../services/api';

export function LoginPage() {
  const { loginWithBackend, loginDemo } = useAuth();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    if (!email.trim() || !password.trim()) {
      setError('Por favor escribí tu correo y contraseña.');
      return;
    }

    setLoading(true);
    try {
      await loginWithBackend(email.trim(), password);
    } catch (err) {
      setError(
        err.message ||
          `No se pudo conectar con el servidor (${api.baseUrl}). Podés usar el Modo Demostración abajo.`
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="login-page">
      <div className="login-card">
        <div style={{ display: 'flex', alignItems: 'center', gap: 12, marginBottom: 18 }}>
          <div className="brand-icon" style={{ width: 48, height: 48 }}>
            <GraduationCap size={28} />
          </div>
          <div>
            <h1 style={{ margin: 0, fontSize: '1.35rem' }}>Asistencia Escolar</h1>
            <div style={{ color: 'var(--text-muted)', fontSize: '0.88rem' }}>
              Colegio Secundario La Palmira
            </div>
          </div>
        </div>

        <p style={{ color: 'var(--text-muted)', fontSize: '0.92rem', marginTop: 0 }}>
          Ingresá con tu correo y contraseña para registrar asistencias o ver reportes.
        </p>

        <form onSubmit={handleSubmit}>
          <div className="field">
            <label htmlFor="email">Correo electrónico</label>
            <input
              id="email"
              type="email"
              className="input"
              placeholder="tu.nombre@lapalmira.edu.ar"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
            />
          </div>

          <div className="field">
            <label htmlFor="password">Contraseña</label>
            <input
              id="password"
              type="password"
              className="input"
              placeholder="Escribí tu contraseña"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
            />
          </div>

          {error && (
            <div
              style={{
                background: 'var(--danger-bg)',
                color: 'var(--danger)',
                padding: '10px 12px',
                borderRadius: 'var(--radius-sm)',
                fontSize: '0.88rem',
                fontWeight: 600,
                marginBottom: 14,
              }}
            >
              {error}
            </div>
          )}

          <button
            type="submit"
            className="btn btn-primary btn-lg"
            style={{ width: '100%' }}
            disabled={loading}
          >
            <LogIn size={18} />
            {loading ? 'Ingresando...' : 'Ingresar'}
          </button>
        </form>

        <div
          style={{
            marginTop: 22,
            paddingTop: 18,
            borderTop: '1px solid var(--border)',
          }}
        >
          <div
            style={{
              display: 'flex',
              alignItems: 'center',
              gap: 6,
              fontSize: '0.84rem',
              fontWeight: 700,
              color: 'var(--text-muted)',
            }}
          >
            <ShieldCheck size={16} color="var(--primary)" />
            Probar sin servidor (Modo Demostración)
          </div>
          <p style={{ fontSize: '0.82rem', color: 'var(--text-light)', margin: '4px 0 10px' }}>
            Elegí un perfil para recorrer todas las pantallas con datos de ejemplo:
          </p>
          <div className="demo-grid">
            <button
              type="button"
              className="btn btn-secondary btn-sm"
              onClick={() => loginDemo('Preceptor')}
            >
              Preceptor
            </button>
            <button
              type="button"
              className="btn btn-secondary btn-sm"
              onClick={() => loginDemo('Docente')}
            >
              Docente
            </button>
            <button
              type="button"
              className="btn btn-secondary btn-sm"
              onClick={() => loginDemo('Admin')}
            >
              Dirección (Admin)
            </button>
            <button
              type="button"
              className="btn btn-secondary btn-sm"
              onClick={() => loginDemo('Suplente')}
            >
              Suplente
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
