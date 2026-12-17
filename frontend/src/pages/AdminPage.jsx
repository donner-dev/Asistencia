import { Edit2, Plus, Search, Trash2, UserPlus } from 'lucide-react';
import { useMemo, useState } from 'react';
import { FormMessage } from '../components/FormMessage';
import { HelpBanner } from '../components/HelpBanner';
import { useAppData } from '../context/AppDataContext';
import { useSubmit } from '../hooks/useSubmit';
import { CURSOS } from '../data/mockData';

const EMPTY_ALUMNO = {
  alumnoId: null,
  dni: '',
  nombre: '',
  apellido: '',
  fechaNacimiento: '2012-01-01',
  curso: 1,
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
    actualizarDocente,
    darDeBajaDocente,
    agregarAsignacion,
    showToast,
  } = useAppData();

  const [tab, setTab] = useState('alumnos');
  const [filtroCurso, setFiltroCurso] = useState('');
  const [filtroMateriaAsignacion, setFiltroMateriaAsignacion] = useState('');
  const [busqueda, setBusqueda] = useState('');

  // Modal Alumno
  const [alumnoModal, setAlumnoModal] = useState(null);

  // Form Docente
  const [nuevoDocente, setNuevoDocente] = useState({ nombre: '', apellido: '', email: '', password: '' });
  const [docenteFormOpen, setDocenteFormOpen] = useState(false);
  const [docenteEditId, setDocenteEditId] = useState(null);
  const [busquedaDocente, setBusquedaDocente] = useState('');
  const [asignacionModal, setAsignacionModal] = useState(false);
  const alumnoSubmit = useSubmit();
  const docenteSubmit = useSubmit();
  const asignacionSubmit = useSubmit();
  const [nuevaAsig, setNuevaAsig] = useState({
    curso: 1,
    materiaId: 1,
    docenteId: docentes[0]?.id || 1,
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

  const docentesFiltrados = useMemo(() => {
    const q = busquedaDocente.trim().toLowerCase();
    return docentes.filter((docente) => docente.activo).filter((docente) => {
      if (!q) return true;
      return `${docente.nombre} ${docente.apellido} ${docente.email}`.toLowerCase().includes(q);
    });
  }, [docentes, busquedaDocente]);

  const handleSaveAlumno = async (e) => {
    e.preventDefault();
    if (!alumnoModal.dni || !alumnoModal.nombre.trim() || !alumnoModal.apellido.trim()) {
      showToast('Completá DNI, nombre y apellido.', 'warn');
      return;
    }
    await alumnoSubmit.run(async () => {
      await guardarAlumno({
        ...alumnoModal,
        dni: Number(alumnoModal.dni),
        curso: Number(alumnoModal.curso),
      });
      setAlumnoModal(null);
    });
  };

  const handleAddDocente = async (e) => {
    e.preventDefault();
    if (!nuevoDocente.nombre.trim() || !nuevoDocente.apellido.trim() || !nuevoDocente.email.trim() || (!docenteEditId && !nuevoDocente.password)) {
      showToast('Completá todos los datos del docente.', 'warn');
      return;
    }
    if (nuevoDocente.password && nuevoDocente.password.length < 8) {
      showToast('La contraseña debe tener al menos 8 caracteres.', 'warn');
      return;
    }
    await docenteSubmit.run(async () => {
      if (docenteEditId) {
        await actualizarDocente(docenteEditId, {
          nombre: nuevoDocente.nombre,
          apellido: nuevoDocente.apellido,
          email: nuevoDocente.email,
          password: nuevoDocente.password || null,
        });
        showToast('Docente actualizado.');
      } else {
        await agregarDocente(nuevoDocente);
        showToast('Docente creado. Ya puede ingresar con su correo y contraseña.');
      }
      setNuevoDocente({ nombre: '', apellido: '', email: '', password: '' });
      setDocenteEditId(null);
      setDocenteFormOpen(false);
    });
  };

  const handleAddAsignacion = async (e) => {
    e.preventDefault();
    await asignacionSubmit.run(async () => {
      const result = await agregarAsignacion({
        curso: Number(nuevaAsig.curso),
        materiaId: Number(nuevaAsig.materiaId),
        docenteId: Number(nuevaAsig.docenteId),
      });
      if (result.ok) {
        showToast('Asignación creada.');
        setAsignacionModal(false);
      }
      return result;
    });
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
          Docentes ({docentes.filter((d) => d.activo).length})
        </button>
        <button
          type="button"
          className={`tab-btn ${tab === 'asignaciones' ? 'active' : ''}`}
          onClick={() => setTab('asignaciones')}
        >
          Asignaciones ({asignaciones.length})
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
          <FormMessage success={alumnoSubmit.success ? 'Alumno guardado correctamente.' : false} />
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
                {alumnosFiltrados.length === 0 && (
                  <tr>
                    <td colSpan={4} style={{ textAlign: 'center', color: 'var(--text-muted)' }}>
                      No hay alumnos activos para los filtros seleccionados.
                    </td>
                  </tr>
                )}
              </tbody>
            </table>
          </div>
        </div>
      )}

      {tab === 'docentes' && (
        <div className="admin-wide-card card">
            <div className="section-heading">
              <h2 style={{ margin: 0, fontSize: '1.1rem' }}>Docentes activos</h2>
              <button
                type="button"
                className="btn btn-primary btn-sm"
                onClick={() => {
                  setDocenteEditId(null);
                  setNuevoDocente({ nombre: '', apellido: '', email: '', password: '' });
                  setDocenteFormOpen((open) => !open);
                }}
              >
                <UserPlus size={16} /> {docenteFormOpen && !docenteEditId ? 'Cancelar' : 'Nuevo docente'}
              </button>
            </div>
            <div style={{ position: 'relative', margin: '14px 0 16px' }}>
              <Search size={16} style={{ position: 'absolute', left: 12, top: '50%', transform: 'translateY(-50%)', color: 'var(--text-light)' }} />
              <input
                type="search"
                className="input"
                style={{ paddingLeft: 36 }}
                placeholder="Buscar por nombre o correo..."
                value={busquedaDocente}
                onChange={(e) => setBusquedaDocente(e.target.value)}
              />
            </div>
            <FormMessage success={docenteSubmit.success ? 'Cambios de docente guardados correctamente.' : false} />
            {docenteFormOpen && <form onSubmit={handleAddDocente} style={{ marginBottom: 16 }}>
              <FormMessage error={docenteSubmit.error} />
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
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 8, marginTop: 8 }}>
                <input
                  type="email"
                  className="input"
                  placeholder="correo@lapalmira.edu.ar"
                  value={nuevoDocente.email}
                  onChange={(e) => setNuevoDocente({ ...nuevoDocente, email: e.target.value })}
                   required={!docenteEditId}
                />
                <input
                  type="password"
                  className="input"
                   placeholder={docenteEditId ? 'Nueva contraseña (opcional)' : 'Contraseña (mínimo 8 caracteres)'}
                  value={nuevoDocente.password}
                  onChange={(e) => setNuevoDocente({ ...nuevoDocente, password: e.target.value })}
                   minLength={docenteEditId && !nuevoDocente.password ? undefined : 8}
                  autoComplete="new-password"
                   required={!docenteEditId}
                />
              </div>
              <button type="submit" className="btn btn-primary" style={{ marginTop: 8, whiteSpace: 'nowrap' }} disabled={docenteSubmit.isSubmitting}>
                <UserPlus size={16} /> {docenteSubmit.isSubmitting ? 'Guardando...' : docenteEditId ? 'Guardar cambios' : 'Agregar docente'}
              </button>
            </form>}

            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Docente</th>
                    <th>Correo</th>
                   <th>Acciones</th>
                  </tr>
                </thead>
                <tbody>
                   {docentesFiltrados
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
                          <div style={{ display: 'flex', gap: 6 }}>
                          <button
                            type="button"
                            className="btn btn-secondary btn-sm"
                            onClick={() => {
                              setDocenteEditId(d.id);
                              setNuevoDocente({ nombre: d.nombre, apellido: d.apellido, email: d.email, password: '' });
                              setDocenteFormOpen(true);
                            }}
                          >
                            <Edit2 size={14} /> Editar
                          </button>
                          <button
                            type="button"
                            className="btn btn-danger btn-sm"
                            onClick={() => darDeBajaDocente(d.id)}
                          >
                            Baja
                          </button>
                          </div>
                        </td>
                      </tr>
                    ))}
                   {docentesFiltrados.length === 0 && (
                    <tr>
                      <td colSpan={3} style={{ textAlign: 'center', color: 'var(--text-muted)' }}>
                        No hay docentes activos.
                      </td>
                    </tr>
                  )}
                </tbody>
              </table>
            </div>
          </div>
      )}

      {tab === 'asignaciones' && (
        <div className="admin-wide-card card">
          <FormMessage success={asignacionSubmit.success ? 'Asignación creada correctamente.' : false} />
          <div className="section-heading">
            <div>
              <h2 style={{ margin: 0, fontSize: '1.1rem' }}>Asignaciones de curso, materia y docente</h2>
              <p className="page-subtitle">Filtrá las asignaciones existentes o agregá una nueva.</p>
            </div>
            <button type="button" className="btn btn-primary" onClick={() => setAsignacionModal(true)}><Plus size={18} /> Asignar</button>
          </div>
          <div className="admin-filters">
            <select className="select" value={filtroCurso} onChange={(e) => setFiltroCurso(e.target.value)}>
              <option value="">Todos los cursos</option>
              {CURSOS.map((c) => <option key={c.id} value={c.id}>{c.nombre}</option>)}
            </select>
            <select className="select" value={filtroMateriaAsignacion} onChange={(e) => setFiltroMateriaAsignacion(e.target.value)}>
              <option value="">Todas las materias</option>
              {materias.map((m) => <option key={m.id} value={m.id}>{m.nombre}</option>)}
            </select>
          </div>
          <div className="table-wrap">
            <table><thead><tr><th>Curso</th><th>Materia</th><th>Docente</th></tr></thead><tbody>
              {asignaciones.filter((a) => (!filtroCurso || a.curso === Number(filtroCurso)) && (!filtroMateriaAsignacion || a.materiaId === Number(filtroMateriaAsignacion))).map((asig) => {
                const doc = docentes.find((d) => d.id === asig.docenteId);
                const mat = materias.find((m) => m.id === asig.materiaId);
                const docenteNombreCompleto = doc
                  ? `${doc.nombre} ${doc.apellido}`
                  : [asig.docenteNombre, asig.docenteApellido].filter(Boolean).join(' ') || '—';
                return <tr key={asig.id}><td>{asig.curso}° Año</td><td>{mat?.nombre || asig.materiaNombre || '—'}</td><td>{docenteNombreCompleto}</td></tr>;
              })}
            </tbody></table>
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

      {asignacionModal && (
        <div className="modal-backdrop">
          <div className="modal-card">
            <h3 style={{ marginTop: 0 }}>Nueva asignación</h3>
            <form onSubmit={handleAddAsignacion}>
              <FormMessage error={asignacionSubmit.error} />
              <div className="field"><label>Curso</label><select className="select" value={nuevaAsig.curso} onChange={(e) => setNuevaAsig({ ...nuevaAsig, curso: e.target.value })}>{CURSOS.map((c) => <option key={c.id} value={c.id}>{c.nombre}</option>)}</select></div>
              <div className="field"><label>Materia</label><select className="select" value={nuevaAsig.materiaId} onChange={(e) => setNuevaAsig({ ...nuevaAsig, materiaId: e.target.value })}>{materias.map((m) => <option key={m.id} value={m.id}>{m.nombre}</option>)}</select></div>
              <div className="field"><label>Docente</label><select className="select" value={nuevaAsig.docenteId} onChange={(e) => setNuevaAsig({ ...nuevaAsig, docenteId: e.target.value })}>{docentes.filter((d) => d.activo).map((d) => <option key={d.id} value={d.id}>{d.apellido}, {d.nombre}</option>)}</select></div>
              <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8 }}><button type="button" className="btn btn-secondary" onClick={() => setAsignacionModal(false)}>Cancelar</button><button type="submit" className="btn btn-primary" disabled={asignacionSubmit.isSubmitting}>{asignacionSubmit.isSubmitting ? 'Guardando...' : 'Asignar'}</button></div>
            </form>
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
              <FormMessage error={alumnoSubmit.error} />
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
                <button type="submit" className="btn btn-primary" disabled={alumnoSubmit.isSubmitting}>
                  {alumnoSubmit.isSubmitting ? 'Guardando...' : 'Guardar'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
