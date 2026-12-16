import { Link } from 'react-router-dom';

export function NotFoundPage() {
  return (
    <section className="login-card" role="status">
      <h1>Página no encontrada</h1>
      <p>La dirección solicitada no existe.</p>
      <Link to="/" className="btn btn-primary">Volver al inicio</Link>
    </section>
  );
}
