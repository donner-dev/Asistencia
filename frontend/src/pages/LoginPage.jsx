import { Eye, EyeOff, LogIn } from 'lucide-react';
import { useState } from 'react';
import { Link, useNavigate, useSearchParams } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import logo from '../assets/logo.png';
import splash from '../assets/splash.png';

function readFieldErrors(errors) {
  if (!errors || typeof errors !== 'object' || Array.isArray(errors)) return {};

  return Object.entries(errors).reduce((result, [field, messages]) => {
    const key = field.toLowerCase();
    if (['email', 'password'].includes(key)) {
      result[key] = Array.isArray(messages) ? messages.join(' ') : String(messages);
    }
    return result;
  }, {});
}

export function LoginPage() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [loading, setLoading] = useState(false);
  const [errors, setErrors] = useState({});
  const [serverError, setServerError] = useState('');

  const handleSubmit = async (event) => {
    event.preventDefault();
    setErrors({});
    setServerError('');
    const validationErrors = {};
    if (!email.trim()) validationErrors.email = 'El correo electrónico es obligatorio.';
    else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.trim())) validationErrors.email = 'Ingresá un correo electrónico válido.';
    if (!password) validationErrors.password = 'La contraseña es obligatoria.';
    else if (password.length < 8) validationErrors.password = 'La contraseña debe tener al menos 8 caracteres.';
    if (Object.keys(validationErrors).length) {
      setErrors(validationErrors);
      return;
    }

    setLoading(true);
    try {
      await login(email.trim(), password);
      const returnUrl = searchParams.get('returnUrl');
      navigate(returnUrl && returnUrl.startsWith('/') && !returnUrl.startsWith('//') ? returnUrl : '/', { replace: true });
    } catch (error) {
      setErrors(readFieldErrors(error.errors));
      setServerError(error?.message || 'No se pudo iniciar sesión. Intentá nuevamente.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="login-page relative isolate bg-transparent p-4 sm:p-6">
      <div
        aria-hidden="true"
        className="absolute inset-0 -z-10 bg-cover bg-center bg-no-repeat"
        style={{ backgroundImage: `linear-gradient(rgba(15, 23, 42, 0.5), rgba(15, 23, 42, 0.5)), url(${splash})` }}
      />
      <div className="login-card relative z-10">
        <div style={{ display: 'flex', alignItems: 'center', gap: 12, marginBottom: 18 }}>
          <div className="brand-icon" style={{ width: 48, height: 48 }}>
            <img src={logo} alt="" className="h-full w-full rounded-full object-cover" />
          </div>
          <div>
            <h1 style={{ margin: 0, fontSize: '1.35rem' }}>Asistencia Escolar</h1>
            <div style={{ color: 'var(--text-muted)', fontSize: '0.88rem' }}>
              Colegio Secundario La Palmira
            </div>
          </div>
        </div>
        <p style={{ color: 'var(--text-muted)', fontSize: '0.92rem', marginTop: 0 }}>
          Ingresá con tu cuenta.
        </p>
        <form onSubmit={handleSubmit} noValidate>
          <div className="field">
            <label htmlFor="login-email">Correo electrónico</label>
            <input
              id="login-email"
              type="email"
              className="input"
              value={email}
              onChange={(event) => setEmail(event.target.value)}
              required
              aria-invalid={Boolean(errors.email)}
              aria-describedby={errors.email ? 'login-email-error' : undefined}
            />
            {errors.email && <div id="login-email-error" style={{ color: 'var(--danger)', fontSize: '0.85rem' }}>{errors.email}</div>}
          </div>
          <div className="field">
            <label htmlFor="login-password">Contraseña</label>
            <div className="password-input">
              <input
                id="login-password"
                type={showPassword ? 'text' : 'password'}
                className="input"
                value={password}
                onChange={(event) => setPassword(event.target.value)}
                required
                aria-invalid={Boolean(errors.password)}
                aria-describedby={errors.password ? 'login-password-error' : undefined}
              />
              <button
                type="button"
                className="password-toggle"
                onClick={() => setShowPassword((visible) => !visible)}
                aria-label={showPassword ? 'Ocultar contraseña' : 'Mostrar contraseña'}
                aria-pressed={showPassword}
              >
                {showPassword ? <EyeOff size={18} /> : <Eye size={18} />}
              </button>
            </div>
            {errors.password && <div id="login-password-error" style={{ color: 'var(--danger)', fontSize: '0.85rem' }}>{errors.password}</div>}
          </div>
          {serverError && <div role="alert" style={{ background: 'var(--danger-bg)', color: 'var(--danger)', padding: '10px 12px', borderRadius: 'var(--radius-sm)', marginBottom: 14 }}>{serverError}</div>}
          <button type="submit" className="btn btn-primary btn-lg" style={{ width: '100%' }} disabled={loading}>
            <LogIn size={18} /> {loading ? 'Ingresando...' : 'Ingresar'}
          </button>
        </form>
        <Link to="/register" className="btn btn-secondary" style={{ width: '100%', marginTop: 12, textAlign: 'center', textDecoration: 'none' }}>
          Crear una cuenta
        </Link>
      </div>
    </div>
  );
}
