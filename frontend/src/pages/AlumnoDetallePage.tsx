import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { api } from '../services/api';

type Alumno = {
  alumnoId: number;
  dni: number;
  nombre: string;
  apellido: string;
  fechaNacimiento: string;
  curso: number;
};

export function AlumnoDetallePage() {
  const { id } = useParams();
  const [alumno, setAlumno] = useState<Alumno | null>(null);
  const [loading, setLoading] = useState(true);
  const [notFound, setNotFound] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    let active = true;
    setAlumno(null);
    setLoading(true);
    setNotFound(false);
    setError('');

    api.getAlumno(id)
      .then((result) => {
        if (active) setAlumno(result);
      })
      .catch((requestError) => {
        if (!active) return;
        if (requestError.status === 404) setNotFound(true);
        else setError(requestError.message || 'No se pudo cargar el alumno.');
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => { active = false; };
  }, [id]);

  return (
    <section>
      <p><Link to="/alumnos">Volver al listado</Link></p>
      {loading && <p role="status" aria-live="polite">Cargando alumno...</p>}
      {notFound && <p role="status">Alumno no encontrado.</p>}
      {error && <p role="alert">{error}</p>}
      {alumno && (
        <article>
          <h1>{alumno.nombre} {alumno.apellido}</h1>
          <dl>
            <dt>DNI</dt><dd>{alumno.dni}</dd>
            <dt>Fecha de nacimiento</dt><dd>{alumno.fechaNacimiento}</dd>
            <dt>Curso</dt><dd>{alumno.curso}°</dd>
          </dl>
        </article>
      )}
    </section>
  );
}
