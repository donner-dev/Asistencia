import { Edit2, Plus, Search, Trash2, UserPlus } from 'lucide-react';
import { useMemo, useState } from 'react';
import { HelpBanner } from '../components/HelpBanner';
import { useAppData } from '../context/AppDataContext';
import { CURSOS } from '../data/mockData';

const EMPTY_ALUMNO = {
  alumnoId: null,
  dni: '',
  nombre: '',
  apellido: '',
  fechaNacimiento: '2012-01-01',
  curso: 1,
  modalidadTraslado: 'Caminando',
};

export function AdminPage() {
  const {
    alumnos,
    docentes,
    materias,
    asignaciones,
    guardarAlumno,
    darDeBajaAlumno,
    agregarDocente,
    darDeBajaDocente,
    agregarAsignacion,
    showToast,
  } = useAppData();

  const [tab, setTab] = useState('alumnos');
  const [filtroCurso, setFiltroCurso] = useState('');
  const [busqueda, setBusqueda] = useState('');

  // Modal Alumno
  const [alumnoModal, setAlumnoModal] = useState(null);

  // Form Docente
  const [nuevoDocente, setNuevoDocente] = useState({ nombre: '', apellido: '', email: '' });
  // Form Asignación
  const [nuevaAsig, setNuevaAsig] = useState({
    cursoId: 1,
    materiaId: 1,
    docenteId: docentes[0]?.id || 1,
    horario: '13:15 - 14:35',
  });

  const alumnosFiltrados = useMemo(() => {
    return alumnos
      .filter((a) => a.activo)
      .filter((a) => (filtroCurso ? a.curso === Number(filtroCurso) : true))
      .filter((a) => {
        const q = busqueda.trim().toLowerCase();
        if (!q) return true;
        return (
          a.nombre.toLowerCase().includes(q) ||
          a.apellido.toLowerCase().includes(q) ||
          String(a.dni).includes(q)
        );
      });
  }, [alumnos, filtroCurso, busqueda]);

  const handleSaveAlumno = async (e) => {
    e.preventDefault();
    if (!alumnoModal.dni || !alumnoModal.nombre.trim() || !alumnoModal.apellido.trim()) {
      showToast('Completá DNI, nombre y apellido.', 'warn');
      return;
    }
    await guardarAlumno({
      ...alumnoModal,
      dni: Number(alumnoModal.dni),
      curso: Number(alumnoModal.curso),
    });
    setAlumnoModal(null);
  };

  const handleAddDocente = (e) => {
    e.preventDefault();
    if (!nuevoDocente.nombre.trim() || !nuevoDocente.apellido.trim() || !nuevoDocente.email.trim()) {
      showToast('Completá todos los datos del docente.', 'warn');
      return;
    }
    agregarDocente(nuevoDocente);
    setNuevoDocente({ nombre: '', apellido: '', email: '' });
  };

  const handleAddAsignacion = (e) => {
    e.preventDefault();
    const res = agregarAsignacion({
      cursoId: Number(nuevaAsig.cursoId),
      materiaId: Number(nuevaAsig.materiaId),
      docenteId: Number(nuevaAsig.docenteId),
      horario: nuevaAsig.horario.trim() || '13:15 - 14:35',
    });
    if (!res.ok) showToast(res.error, 'warn');
  };

  return (
    <div>
      <div className="page-header">
        <div>
          <h1 className="page-title">Gestión Escolar</h1>
          <p className="page-subtitle">
            Administrá alumnos, docentes y asignación de materias por curso.
          </p>
        </div>
      </div>

      <HelpBanner text="Los alumnos y docentes nunca se borran definitivamente: al darlos de baja se ocultarán de las listas pero se conservará todo su historial de asistencias." />

      <div className="tabs">
        <button
          type="button"
          className={`tab-btn ${tab === 'alumnos' ? 'active' : ''}`}
          onClick={() => setTab('alumnos')}
        >
          Alumnos ({alumnos.filter((a) => a.activo).length})
        </button>
        <button
          type="button"
          className={`tab-btn ${tab === 'docentes' ? 'active' : ''}`}
          onClick={() => setTab('docentes')}
        >
          Docentes y Asignaciones
        </button>
        <button
          type="button"
          className={`tab-btn ${tab === 'materias' ? 'active' : ''}`}
          onClick={() => setTab('materias')}
        >
          Materias ({materias.length})
        </button>
      </div>

      {tab === 'alumnos' && (
        <div className="card">
          <div
            style={{
              display: 'flex',
              justifyContent: 'space-between',
              alignItems: 'center',
              flexWrap: 'wrap',
              gap: 12,
              marginBottom: 16,
            }}
          >
            <div style={{ display: 'flex', gap: 10, flexWrap: 'wrap', flex: 1 }}>
              <div style={{ position: 'relative', minWidth: 230, flex: 1, maxWidth: 320 }}>
                <Search
                  size={16}
                  style={{
                    position: 'absolute',
                    left: 12,
                    top: '50%',
                    transform: 'translateY(-50%)',
                    color: 'var(--text-light)',
                  }}
                />
                <input
                  type="text"
                  className="input"
                  style={{ paddingLeft: 36 }}
                  placeholder="Buscar por DNI o apellido..."
                  value={busqueda}
                  onChange={(e) => setBusqueda(e.target.value)}
                />
              </div>

              <select
                className="select"
                style={{ width: 'auto' }}
                value={filtroCurso}
                onChange={(e) => setFiltroCurso(e.target.value)}
              >
                <option value="">Todos los cursos</option>
                {CURSOS.map((c) => (
                  <option key={c.id} value={c.id}>
                    {c.nombre}
                  </option>
                ))}
              </select>
            </div>

            <button
              type="button"
              className="btn btn-primary"
              onClick={() => setAlumnoModal({ ...EMPTY_ALUMNO })}
            >
              <Plus size={18} /> Nuevo alumno
            </button>
          </div>

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>DNI</th>
                  <th>Apellido y Nombre</th>
                  <th>Curso</th>
                  <th>Traslado</th>
                  <th>Acciones</th>
                </tr>
              </thead>
              <tbody>
                {alumnosFiltrados.map((al) => (
                  <tr key={al.alumnoId}>
                    <td>{al.dni}</td>
                    <td>
                      <strong>
                        {al.apellido}, {al.nombre}
                      </strong>
                    </td>
                    <td>{al.curso}° Año</td>
                    <td>{al.modalidadTraslado}</td>
                    <td>
                      <div style={{ display: 'flex', gap: 6 }}>
                        <button
                          type="button"
                          className="btn btn-secondary btn-sm"
                          onClick={() => setAlumnoModal({ ...al })}
                        >
                          <Edit2 size={14} /> Editar
                        </button>
                        <button
                          type="button"
                          className="btn btn-danger btn-sm"
                          onClick={() => {
                            if (
                              window.confirm(
                                `¿Dar de baja a ${al.nombre} ${al.apellido}? Su historial se conservará.`
                              )
                            ) {
                              darDeBajaAlumno(al.alumnoId);
                            }
                          }}
                        >
                          <Trash2 size={14} /> Baja
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}

      {tab === 'docentes' && (
        <div className="grid-2">
          <div className="card">
            <h2 style={{ marginTop: 0, fontSize: '1.1rem' }}>Docentes activos</h2>
            <form onSubmit={handleAddDocente} style={{ marginBottom: 16 }}>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 8 }}>
                <input
                  className="input"
                  placeholder="Nombre"
                  value={nuevoDocente.nombre}
                  onChange={(e) => setNuevoDocente({ ...nuevoDocente, nombre: e.target.value })}
                />
                <input
                  className="input"
                  placeholder="Apellido"
                  value={nuevoDocente.apellido}
                  onChange={(e) => setNuevoDocente({ ...nuevoDocente, apellido: e.target.value })}
                />
              </div>
              <div style={{ display: 'flex', gap: 8, marginTop: 8 }}>
                <input
                  type="email"
                  className="input"
                  placeholder="correo@lapalmira.edu.ar"
                  value={nuevoDocente.email}
                  onChange={(e) => setNuevoDocente({ ...nuevoDocente, email: e.target.value })}
                />
                <button type="submit" className="btn btn-primary" style={{ whiteSpace: 'nowrap' }}>
                  <UserPlus size={16} /> Agregar
                </button>
              </div>
            </form>

            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Docente</th>
                    <th>Correo</th>
                    <th></th>
                  </tr>
                </thead>
                <tbody>
                  {docentes
                    .filter((d) => d.activo)
                    .map((d) => (
                      <tr key={d.id}>
                        <td>
                          <strong>
                            {d.apellido}, {d.nombre}
                          </strong>
                        </td>
                        <td style={{ fontSize: '0.84rem', color: 'var(--text-muted)' }}>
                          {d.email}
                        </td>
                        <td>
                          <button
                            type="button"
                            className="btn btn-danger btn-sm"
                            onClick={() => darDeBajaDocente(d.id)}
                          >
                            Baja
                          </button>
                        </td>
                      </tr>
                    ))}
                </tbody>
              </table>
            </div>
          </div>

          <div className="card">
            <h2 style={{ marginTop: 0, fontSize: '1.1rem' }}>Asignación Curso + Materia + Docente</h2>
            <form onSubmit={handleAddAsignacion} style={{ marginBottom: 16 }}>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 8 }}>
                <select
                  className="select"
                  value={nuevaAsig.cursoId}
                  onChange={(e) => setNuevaAsig({ ...nuevaAsig, cursoId: e.target.value })}
                >
                  {CURSOS.map((c) => (
                    <option key={c.id} value={c.id}>
                      {c.nombre}
                    </option>
                  ))}
                </select>
                <select
                  className="select"
                  value={nuevaAsig.materiaId}
                  onChange={(e) => setNuevaAsig({ ...nuevaAsig, materiaId: e.target.value })}
                >
                  {materias.map((m) => (
                    <option key={m.id} value={m.id}>
                      {m.nombre}
                    </option>
                  ))}
                </select>
              </div>
              <div style={{ display: 'flex', gap: 8, marginTop: 8 }}>
                <select
                  className="select"
                  value={nuevaAsig.docenteId}
                  onChange={(e) => setNuevaAsig({ ...nuevaAsig, docenteId: e.target.value })}
                >
                  {docentes
                    .filter((d) => d.activo)
                    .map((d) => (
                      <option key={d.id} value={d.id}>
                        {d.apellido}, {d.nombre}
                      </option>
                    ))}
                </select>
                <input
                  className="input"
                  style={{ maxWidth: 140 }}
                  placeholder="13:15 - 14:35"
                  value={nuevaAsig.horario}
                  onChange={(e) => setNuevaAsig({ ...nuevaAsig, horario: e.target.value })}
                />
                <button type="submit" className="btn btn-primary" style={{ whiteSpace: 'nowrap' }}>
                  Asignar
                </button>
              </div>
            </form>

            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Curso</th>
                    <th>Materia</th>
                    <th>Docente</th>
                    <th>Horario</th>
                  </tr>
                </thead>
                <tbody>
                  {asignaciones.map((asig) => {
                    const doc = docentes.find((d) => d.id === asig.docenteId);
                    const mat = materias.find((m) => m.id === asig.materiaId);
                    return (
                      <tr key={asig.id}>
                        <td>{asig.cursoId}° Año</td>
                        <td>{mat?.nombre}</td>
                        <td>{doc ? `${doc.apellido}, ${doc.nombre}` : '—'}</td>
                        <td style={{ fontSize: '0.84rem' }}>{asig.horario}</td>
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            </div>
          </div>
        </div>
      )}

      {tab === 'materias' && (
        <div className="card">
          <h2 style={{ marginTop: 0, fontSize: '1.1rem' }}>Materias habilitadas</h2>
          <div className="grid-3">
            {materias.map((m) => (
              <div
                key={m.id}
                style={{
                  padding: '12px 16px',
                  border: '1px solid var(--border)',
                  borderRadius: 'var(--radius-sm)',
                  fontWeight: 600,
                }}
              >
                {m.nombre}
              </div>
            ))}
          </div>
        </div>
      )}

      {alumnoModal && (
        <div className="modal-backdrop">
          <div className="modal-card">
            <h3 style={{ marginTop: 0 }}>
              {alumnoModal.alumnoId ? 'Editar alumno' : 'Nuevo alumno'}
            </h3>
            <form onSubmit={handleSaveAlumno}>
              <div className="field">
                <label>DNI (sin puntos)</label>
                <input
                  type="number"
                  className="input"
                  value={alumnoModal.dni}
                  onChange={(e) => setAlumnoModal({ ...alumnoModal, dni: e.target.value })}
                  required
                />
              </div>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 10 }}>
                <div className="field">
                  <label>Nombre</label>
                  <input
                    type="text"
                    className="input"
                    value={alumnoModal.nombre}
                    onChange={(e) => setAlumnoModal({ ...alumnoModal, nombre: e.target.value })}
                    required
                  />
                </div>
                <div className="field">
                  <label>Apellido</label>
                  <input
                    type="text"
                    className="input"
                    value={alumnoModal.apellido}
                    onChange={(e) => setAlumnoModal({ ...alumnoModal, apellido: e.target.value })}
                    required
                  />
                </div>
              </div>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 10 }}>
                <div className="field">
                  <label>Curso</label>
                  <select
                    className="select"
                    value={alumnoModal.curso}
                    onChange={(e) => setAlumnoModal({ ...alumnoModal, curso: e.target.value })}
                  >
                    {CURSOS.map((c) => (
                      <option key={c.id} value={c.id}>
                        {c.nombre}
                      </option>
                    ))}
                  </select>
                </div>
                <div className="field">
                  <label>Modalidad de traslado</label>
                  <select
                    className="select"
                    value={alumnoModal.modalidadTraslado}
                    onChange={(e) =>
                      setAlumnoModal({ ...alumnoModal, modalidadTraslado: e.target.value })
                    }
                  >
                    <option value="Caminando">Caminando</option>
                    <option value="Combi">Combi</option>
                    <option value="Particular">Particular</option>
                  </select>
                </div>
              </div>
              <div className="field">
                <label>Fecha de nacimiento</label>
                <input
                  type="date"
                  className="input"
                  value={alumnoModal.fechaNacimiento}
                  onChange={(e) =>
                    setAlumnoModal({ ...alumnoModal, fechaNacimiento: e.target.value })
                  }
                />
              </div>
              <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8 }}>
                <button
                  type="button"
                  className="btn btn-secondary"
                  onClick={() => setAlumnoModal(null)}
                >
                  Cancelar
                </button>
                <button type="submit" className="btn btn-primary">
                  Guardar
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
