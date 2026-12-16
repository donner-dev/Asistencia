import { useState, type FormEvent } from 'react';
import { useAuth } from '../context/AuthContext';

type RegisterPageProps = {
  onSwitchToLogin: () => void;
};

type FieldErrors = {
  nombre?: string;
  apellido?: string;
  email?: string;
  password?: string;
  confirmPassword?: string;
};

function readFieldErrors(errors: Record<string, string[] | string> = {}) {
  return Object.entries(errors).reduce<FieldErrors>((result, [field, messages]) => {
    const key = field.toLowerCase();
    if (['nombre', 'apellido', 'email', 'password'].includes(key)) {
      result[key as keyof FieldErrors] = Array.isArray(messages) ? messages.join(' ') : String(messages);
    }
    return result;
  }, {});
}

const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

export function RegisterPage({ onSwitchToLogin }: RegisterPageProps) {
  const { register } = useAuth();
  const [nombre, setNombre] = useState('');
  const [apellido, setApellido] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [loading, setLoading] = useState(false);
  const [errors, setErrors] = useState<FieldErrors>({});
  const [serverError, setServerError] = useState('');
  const [success, setSuccess] = useState(false);

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setErrors({});
    setServerError('');

    const validationErrors: FieldErrors = {};
    if (!nombre.trim()) validationErrors.nombre = 'El nombre es obligatorio.';
    if (!apellido.trim()) validationErrors.apellido = 'El apellido es obligatorio.';
    if (!email.trim()) validationErrors.email = 'El correo electrónico es obligatorio.';
    else if (!emailPattern.test(email.trim())) validationErrors.email = 'Ingresá un correo electrónico válido.';
    if (!password) validationErrors.password = 'La contraseña es obligatoria.';
    else if (password.length < 8) validationErrors.password = 'La contraseña debe tener al menos 8 caracteres.';
    if (!confirmPassword) validationErrors.confirmPassword = 'Confirmá tu contraseña.';
    else if (password !== confirmPassword) validationErrors.confirmPassword = 'Las contraseñas no coinciden.';

    if (Object.keys(validationErrors).length) {
      setErrors(validationErrors);
      return;
    }

    setLoading(true);
    try {
      await register({ nombre: nombre.trim(), apellido: apellido.trim(), email: email.trim(), password });
      setSuccess(true);
    } catch (error) {
      setErrors(readFieldErrors(error.errors));
      setServerError(error.message || 'No se pudo crear la cuenta. Intentá nuevamente.');
    } finally {
      setLoading(false);
    }
  };

  const fieldError = (name: keyof FieldErrors) => errors[name] && (
    <div id={`register-${name}-error`} style={{ color: 'var(--danger)', fontSize: '0.85rem' }}>
      {errors[name]}
    </div>
  );

  return (
    <div className="login-page">
      <div className="login-card">
        <h1 style={{ marginTop: 0 }}>Crear una cuenta</h1>
        <p style={{ color: 'var(--text-muted)', fontSize: '0.92rem' }}>
          Registrate para solicitar acceso a Asistencia Escolar.
        </p>
        {success ? (
          <>
            <div role="status" style={{ color: 'var(--success, #166534)', marginBottom: 16 }}>
              La cuenta se creó correctamente. Ya podés iniciar sesión.
            </div>
            <button type="button" className="btn btn-primary btn-lg" style={{ width: '100%' }} onClick={onSwitchToLogin}>
              Volver al inicio de sesión
            </button>
          </>
        ) : (
          <form onSubmit={handleSubmit} noValidate>
            <div className="field">
              <label htmlFor="register-nombre">Nombre</label>
              <input id="register-nombre" className="input" value={nombre} onChange={(event) => setNombre(event.target.value)} required aria-invalid={Boolean(errors.nombre)} aria-describedby={errors.nombre ? 'register-nombre-error' : undefined} />
              {fieldError('nombre')}
            </div>
            <div className="field">
              <label htmlFor="register-apellido">Apellido</label>
              <input id="register-apellido" className="input" value={apellido} onChange={(event) => setApellido(event.target.value)} required aria-invalid={Boolean(errors.apellido)} aria-describedby={errors.apellido ? 'register-apellido-error' : undefined} />
              {fieldError('apellido')}
            </div>
            <div className="field">
              <label htmlFor="register-email">Correo electrónico</label>
              <input id="register-email" type="email" className="input" value={email} onChange={(event) => setEmail(event.target.value)} required aria-invalid={Boolean(errors.email)} aria-describedby={errors.email ? 'register-email-error' : undefined} />
              {fieldError('email')}
            </div>
            <div className="field">
              <label htmlFor="register-password">Contraseña</label>
              <input id="register-password" type="password" className="input" value={password} onChange={(event) => setPassword(event.target.value)} required aria-invalid={Boolean(errors.password)} aria-describedby={errors.password ? 'register-password-error' : undefined} />
              {fieldError('password')}
            </div>
            <div className="field">
              <label htmlFor="register-confirm-password">Confirmar contraseña</label>
              <input id="register-confirm-password" type="password" className="input" value={confirmPassword} onChange={(event) => setConfirmPassword(event.target.value)} required aria-invalid={Boolean(errors.confirmPassword)} aria-describedby={errors.confirmPassword ? 'register-confirmPassword-error' : undefined} />
              {fieldError('confirmPassword')}
            </div>
            {serverError && (
              <div role="alert" style={{ background: 'var(--danger-bg)', color: 'var(--danger)', padding: '10px 12px', borderRadius: 'var(--radius-sm)', marginBottom: 14 }}>
                {serverError}
              </div>
            )}
            <button type="submit" className="btn btn-primary btn-lg" style={{ width: '100%' }} disabled={loading}>
              {loading ? 'Registrando...' : 'Registrarse'}
            </button>
            <button type="button" className="btn btn-secondary" style={{ width: '100%', marginTop: 12 }} onClick={onSwitchToLogin} disabled={loading}>
              Ya tengo una cuenta
            </button>
          </form>
        )}
      </div>
    </div>
  );
}
