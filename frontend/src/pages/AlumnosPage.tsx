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
        <h1>Alumnos</h1>
        <p>Listado de alumnos registrados.</p>
      </header>
      <div className="field">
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
                {alumno.apellido}, {alumno.nombre} · DNI {alumno.dni}
              </Link>
            </li>
          ))}
        </ul>
      ) : (
        <p role="status">{query ? 'No se encontraron alumnos con esa búsqueda.' : 'No hay alumnos para mostrar.'}</p>
      )}
    </section>
  );
}
