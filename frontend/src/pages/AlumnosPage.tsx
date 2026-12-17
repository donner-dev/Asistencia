import { useState } from 'react';
import { Link } from 'react-router-dom';
import { useAppData } from '../context/AppDataContext';

export function AlumnosPage() {
  const { alumnos } = useAppData();
  const [search, setSearch] = useState('');
  const query = search.trim().toLocaleLowerCase('es-AR');
  const filteredAlumnos = alumnos.filter((alumno) => {
    const nombreCompleto = `${alumno.nombre} ${alumno.apellido}`.toLocaleLowerCase('es-AR');
    return nombreCompleto.includes(query) || String(alumno.dni).includes(query);
  });

  return (
    <section>
      <header className="page-header">
        <div>
          <h1 className="page-title">Alumnos</h1>
          <p className="page-subtitle">Listado de alumnos registrados.</p>
        </div>
      </header>
      <div className="card alumnos-card">
        <div className="field alumnos-search-field">
          <label htmlFor="alumnos-search">Buscar por nombre o DNI</label>
          <input
            id="alumnos-search"
            className="input"
            type="search"
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            placeholder="Nombre, apellido o DNI"
          />
        </div>
        {filteredAlumnos.length > 0 ? (
          <ul className="alumnos-list">
            {filteredAlumnos.map((alumno) => (
              <li key={alumno.alumnoId}>
                <Link to={`/alumnos/${alumno.alumnoId}`}>
                  <strong>{alumno.apellido}, {alumno.nombre}</strong>
                  <span>DNI {alumno.dni}</span>
                </Link>
              </li>
            ))}
          </ul>
        ) : (
          <p className="alumnos-empty" role="status">{query ? 'No se encontraron alumnos con esa búsqueda.' : 'No hay alumnos para mostrar.'}</p>
        )}
      </div>
    </section>
  );
}
