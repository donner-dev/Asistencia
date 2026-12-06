import {
  AlertTriangle,
  ArrowLeft,
  Bus,
  Calendar,
  CheckCheck,
  Search,
  UserCheck,
  UserX,
} from 'lucide-react';
import { useMemo, useState } from 'react';
import { HelpBanner } from '../components/HelpBanner';
import { StatusBadge } from '../components/StatusBadge';
import { useAppData } from '../context/AppDataContext';
import { CURSOS, getTodayStr } from '../data/mockData';

export function PreceptorPage() {
  const {
    alumnos,
    docentes,
    materias,
    asignaciones,
    asistenciasDiarias,
    inconsistencias,
    registrarEntrada,
    marcarCursoPresente,
    resolverInconsistencia,
    marcarClaseSinDocente,
    asignarSuplenteTemporal,
    showToast,
  } = useAppData();

  const hoy = getTodayStr();
  const [tab, setTab] = useState('cursos'); // 'cursos' | 'inconsistencias' | 'clases'
  const [cursoActivo, setCursoActivo] = useState(null);
  const [fecha, setFecha] = useState(hoy);
  const [obsRetroactiva, setObsRetroactiva] = useState('');
  const [busqueda, setBusqueda] = useState('');
  const [suplenteInput, setSuplenteInput] = useState({});

  // Modal para Retiro con motivo obligatorio
  const [retiroModal, setRetiroModal] = useState(null);
  const [motivoRetiro, setMotivoRetiro] = useState('');

  // Modal para resolver inconsistencia
  const [incModal, setIncModal] = useState(null);
  const [incObs, setIncObs] = useState('');

  const esRetroactiva = fecha < hoy;

  const alumnosPorCurso = useMemo(() => {
    const map = {};
    CURSOS.forEach((c) => {
      map[c.id] = alumnos.filter((a) => a.activo && a.curso === c.id);
    });
    return map;
  }, [alumnos]);

  const getEstadoAlumno = (alumnoId) => {
    const reg = asistenciasDiarias.find((r) => r.alumnoId === alumnoId && r.fecha === fecha);
    return reg ? reg.estado : null;
  };

  const handleMarcarTodos = async () => {
    const res = await marcarCursoPresente(cursoActivo, fecha, obsRetroactiva);
    if (!res.ok) {
      showToast(res.error, 'warn');
    }
  };

  const handleMarcarEstado = async (alumno, estado) => {
    if (estado === 'Retirado') {
      setRetiroModal(alumno);
      setMotivoRetiro('');
      return;
    }
    const res = await registrarEntrada({
      alumnoId: alumno.alumnoId,
      fecha,
      estado,
      observacion: obsRetroactiva,
    });
    if (!res.ok) {
      showToast(res.error, 'warn');
    } else if (res.estadoFinal === 'TardanzaJustificada') {
      showToast(`🚌 ${alumno.nombre} ${alumno.apellido}: Tardanza Justificada (Combi).`);
    }
  };

  const confirmarRetiro = async (e) => {
    e.preventDefault();
    if (!motivoRetiro.trim()) return;
    const res = await registrarEntrada({
      alumnoId: retiroModal.alumnoId,
      fecha,
      estado: 'Retirado',
      observacion: esRetroactiva
        ? `${obsRetroactiva} · Retiro: ${motivoRetiro.trim()}`
        : motivoRetiro.trim(),
    });
    if (res.ok) {
      showToast(`Retiro registrado para ${retiroModal.nombre} ${retiroModal.apellido}.`);
      setRetiroModal(null);
    } else {
      showToast(res.error, 'warn');
    }
  };

  const alumnosDelCurso = useMemo(() => {
    if (!cursoActivo) return [];
    const lista = alumnosPorCurso[cursoActivo] || [];
    const q = busqueda.trim().toLowerCase();
    if (!q) return lista;
    return lista.filter(
      (a) =>
        a.nombre.toLowerCase().includes(q) ||
        a.apellido.toLowerCase().includes(q) ||
        String(a.dni).includes(q)
    );
  }, [cursoActivo, alumnosPorCurso, busqueda]);

  return (
    <div>
      <div className="page-header">
        <div>
          <h1 className="page-title">Registro de Entrada Diaria</h1>
          <p className="page-subtitle">
            Marcá la asistencia de entrada de los 6 cursos en pocos clics.
          </p>
        </div>

        <div style={{ display: 'flex', alignItems: 'center', gap: 10 }}>
          <label
            htmlFor="fecha-preceptor"
            style={{
              display: 'flex',
              alignItems: 'center',
              gap: 6,
              fontSize: '0.88rem',
              fontWeight: 700,
              color: 'var(--text-muted)',
            }}
          >
            <Calendar size={16} /> Fecha:
          </label>
          <input
            id="fecha-preceptor"
            type="date"
            className="input"
            style={{ width: 'auto' }}
            max={hoy}
            value={fecha}
            onChange={(e) => setFecha(e.target.value)}
          />
        </div>
      </div>

      <HelpBanner text="Paso 1: Elegí un curso. Paso 2: Tocá 'Marcar todos Presentes' y luego ajustá solo los ausentes o quienes llegaron tarde." />

      {esRetroactiva && (
        <div
          className="card"
          style={{
            marginBottom: 18,
            borderColor: '#f59e0b',
            background: '#fffbeb',
          }}
        >
          <div style={{ display: 'flex', alignItems: 'center', gap: 8, fontWeight: 700, color: '#92400e' }}>
            <AlertTriangle size={18} />
            Carga retroactiva (fecha anterior a hoy)
          </div>
          <p style={{ margin: '4px 0 10px', fontSize: '0.88rem', color: '#78350f' }}>
            Por auditoría, es obligatorio escribir el motivo antes de guardar asistencias de días pasados.
          </p>
          <input
            type="text"
            className="input"
            placeholder="Ej: Corte de luz, cargado desde planilla de papel a las 16:00 hs"
            value={obsRetroactiva}
            onChange={(e) => setObsRetroactiva(e.target.value)}
          />
        </div>
      )}

      <div className="tabs">
        <button
          type="button"
          className={`tab-btn ${tab === 'cursos' ? 'active' : ''}`}
          onClick={() => setTab('cursos')}
        >
          Cursos (1° a 6° Año)
        </button>
        <button
          type="button"
          className={`tab-btn ${tab === 'inconsistencias' ? 'active' : ''}`}
          onClick={() => {
            setTab('inconsistencias');
            setCursoActivo(null);
          }}
        >
          Panel de Inconsistencias{' '}
          {inconsistencias.length > 0 ? `(${inconsistencias.length})` : ''}
        </button>
        <button
          type="button"
          className={`tab-btn ${tab === 'clases' ? 'active' : ''}`}
          onClick={() => {
            setTab('clases');
            setCursoActivo(null);
          }}
        >
          Clases de hoy (Suplentes / Sin docente)
        </button>
      </div>

      {tab === 'clases' ? (
        <div className="card">
          <h2 style={{ marginTop: 0, fontSize: '1.15rem' }}>
            Cobertura de clases ({fecha})
          </h2>
          <p style={{ color: 'var(--text-muted)', fontSize: '0.9rem', marginTop: 0 }}>
            Si un docente no asistió hoy, podés asignar un suplente temporal o marcar la hora como Clase sin Docente.
          </p>
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Curso</th>
                  <th>Materia</th>
                  <th>Docente titular</th>
                  <th>Horario</th>
                  <th>Suplente / Acción</th>
                </tr>
              </thead>
              <tbody>
                {asignaciones.map((asig) => {
                  const doc = docentes.find((d) => d.id === asig.docenteId);
                  const mat = materias.find((m) => m.id === asig.materiaId);
                  return (
                    <tr key={asig.id}>
                      <td><strong>{asig.cursoId}° Año</strong></td>
                      <td>{mat?.nombre || 'Materia'}</td>
                      <td>
                        {doc ? `${doc.apellido}, ${doc.nombre}` : '—'}
                        {asig.suplenteTemporal && (
                          <div style={{ fontSize: '0.8rem', color: 'var(--primary)', fontWeight: 700 }}>
                            Suplente hoy: {asig.suplenteTemporal}
                          </div>
                        )}
                      </td>
                      <td>{asig.horario}</td>
                      <td>
                        <div style={{ display: 'flex', gap: 6, flexWrap: 'wrap', alignItems: 'center' }}>
                          <input
                            type="text"
                            className="input"
                            style={{ width: 170, padding: '6px 10px', fontSize: '0.84rem' }}
                            placeholder="Nombre suplente..."
                            value={suplenteInput[asig.id] || ''}
                            onChange={(e) =>
                              setSuplenteInput((prev) => ({ ...prev, [asig.id]: e.target.value }))
                            }
                          />
                          <button
                            type="button"
                            className="btn btn-primary btn-sm"
                            onClick={() => {
                              const nombre = (suplenteInput[asig.id] || '').trim();
                              if (!nombre) {
                                showToast('Escribí el nombre del suplente.', 'warn');
                                return;
                              }
                              asignarSuplenteTemporal(asig.id, nombre);
                              setSuplenteInput((prev) => ({ ...prev, [asig.id]: '' }));
                            }}
                          >
                            Asignar suplente
                          </button>
                          <button
                            type="button"
                            className="btn btn-secondary btn-sm"
                            onClick={() => marcarClaseSinDocente(asig.id, fecha)}
                          >
                            Clase sin docente
                          </button>
                        </div>
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        </div>
      ) : tab === 'inconsistencias' ? (
        <div className="card">
          <h2 style={{ marginTop: 0, fontSize: '1.15rem' }}>
            Alertas: Alumnos que entraron al colegio pero faltaron al aula
          </h2>
          {inconsistencias.length === 0 ? (
            <p style={{ color: 'var(--text-muted)' }}>
              No hay inconsistencias pendientes. Todos los alumnos que ingresaron están en sus aulas.
            </p>
          ) : (
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Alumno</th>
                    <th>Curso</th>
                    <th>Materia</th>
                    <th>Entrada</th>
                    <th>Acción</th>
                  </tr>
                </thead>
                <tbody>
                  {inconsistencias.map((inc) => (
                    <tr key={inc.id}>
                      <td>
                        <strong>
                          {inc.alumno?.apellido}, {inc.alumno?.nombre}
                        </strong>
                        <div style={{ fontSize: '0.8rem', color: 'var(--text-light)' }}>
                          DNI {inc.alumno?.dni}
                        </div>
                      </td>
                      <td>{inc.alumno?.curso}° Año</td>
                      <td>{inc.materiaNombre}</td>
                      <td>{inc.horaEntrada || '13:05'}</td>
                      <td>
                        <button
                          type="button"
                          className="btn btn-primary btn-sm"
                          onClick={() => {
                            setIncModal(inc);
                            setIncObs('');
                          }}
                        >
                          Resolver
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      ) : !cursoActivo ? (
        <div className="grid-3">
          {CURSOS.map((curso) => {
            const lista = alumnosPorCurso[curso.id] || [];
            const registrados = lista.filter((a) => getEstadoAlumno(a.alumnoId) !== null).length;
            const enCombi = lista.filter((a) => a.modalidadTraslado === 'Combi').length;
            const completo = lista.length > 0 && registrados === lista.length;

            return (
              <button
                key={curso.id}
                type="button"
                className="course-card"
                onClick={() => {
                  setCursoActivo(curso.id);
                  setBusqueda('');
                }}
              >
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                  <span className="course-card-title">{curso.nombre}</span>
                  <span className={`badge ${completo ? 'badge-Presente' : 'badge-Pendiente'}`}>
                    {completo ? 'Cargado' : `${registrados}/${lista.length}`}
                  </span>
                </div>

                <div style={{ color: 'var(--text-muted)', fontSize: '0.9rem' }}>
                  {lista.length} alumnos activos · {enCombi} en combi
                </div>

                <div
                  style={{
                    marginTop: 4,
                    color: 'var(--primary)',
                    fontWeight: 700,
                    fontSize: '0.9rem',
                  }}
                >
                  Abrir lista →
                </div>
              </button>
            );
          })}
        </div>
      ) : (
        <div className="card">
          <div
            style={{
              display: 'flex',
              justifyContent: 'space-between',
              alignItems: 'center',
              flexWrap: 'wrap',
              gap: 12,
              marginBottom: 18,
            }}
          >
            <div style={{ display: 'flex', alignItems: 'center', gap: 12 }}>
              <button
                type="button"
                className="btn btn-secondary btn-sm"
                onClick={() => setCursoActivo(null)}
              >
                <ArrowLeft size={16} /> Volver a cursos
              </button>
              <h2 style={{ margin: 0, fontSize: '1.25rem' }}>{cursoActivo}° Año</h2>
            </div>

            <button
              type="button"
              className="btn btn-primary btn-lg"
              onClick={handleMarcarTodos}
            >
              <CheckCheck size={20} />
              Marcar todos Presentes
            </button>
          </div>

          <div style={{ position: 'relative', marginBottom: 16, maxWidth: 360 }}>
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
              placeholder="Buscar por apellido, nombre o DNI..."
              value={busqueda}
              onChange={(e) => setBusqueda(e.target.value)}
            />
          </div>

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Alumno</th>
                  <th>DNI</th>
                  <th>Traslado</th>
                  <th>Estado ({fecha})</th>
                  <th>Marcar excepción</th>
                </tr>
              </thead>
              <tbody>
                {alumnosDelCurso.map((al) => {
                  const estado = getEstadoAlumno(al.alumnoId);
                  return (
                    <tr key={al.alumnoId}>
                      <td>
                        <strong>
                          {al.apellido}, {al.nombre}
                        </strong>
                      </td>
                      <td>{al.dni}</td>
                      <td>
                        {al.modalidadTraslado === 'Combi' ? (
                          <span className="badge badge-TardanzaJustificada">
                            <Bus size={13} /> Combi
                          </span>
                        ) : (
                          <span style={{ color: 'var(--text-muted)', fontSize: '0.86rem' }}>
                            {al.modalidadTraslado}
                          </span>
                        )}
                      </td>
                      <td>
                        <StatusBadge estado={estado} />
                      </td>
                      <td>
                        <div style={{ display: 'flex', gap: 6, flexWrap: 'wrap' }}>
                          <button
                            type="button"
                            className="btn btn-ok btn-sm"
                            onClick={() => handleMarcarEstado(al, 'Presente')}
                          >
                            <UserCheck size={14} /> Presente
                          </button>
                          <button
                            type="button"
                            className="btn btn-danger btn-sm"
                            onClick={() => handleMarcarEstado(al, 'Ausente')}
                          >
                            <UserX size={14} /> Ausente
                          </button>
                          <button
                            type="button"
                            className="btn btn-warn btn-sm"
                            onClick={() => handleMarcarEstado(al, 'Tardanza')}
                            title={
                              al.modalidadTraslado === 'Combi'
                                ? 'Se justificará automáticamente por viajar en combi'
                                : 'Marcar llegada tarde'
                            }
                          >
                            Tardanza
                          </button>
                          <button
                            type="button"
                            className="btn btn-secondary btn-sm"
                            onClick={() => handleMarcarEstado(al, 'AusenteJustificado')}
                          >
                            Justificar
                          </button>
                          <button
                            type="button"
                            className="btn btn-secondary btn-sm"
                            onClick={() => handleMarcarEstado(al, 'Retirado')}
                          >
                            Retiro
                          </button>
                        </div>
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        </div>
      )}

      {retiroModal && (
        <div className="modal-backdrop">
          <div className="modal-card">
            <h3 style={{ marginTop: 0 }}>
              Registrar retiro: {retiroModal.nombre} {retiroModal.apellido}
            </h3>
            <p style={{ fontSize: '0.9rem', color: 'var(--text-muted)' }}>
              Para marcar un alumno como Retirado es obligatorio indicar el motivo.
            </p>
            <form onSubmit={confirmarRetiro}>
              <div className="field">
                <label htmlFor="motivo-retiro">Motivo del retiro</label>
                <input
                  id="motivo-retiro"
                  type="text"
                  className="input"
                  placeholder="Ej: Dolor de cabeza, retirado por madre"
                  value={motivoRetiro}
                  onChange={(e) => setMotivoRetiro(e.target.value)}
                  required
                />
              </div>
              <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8 }}>
                <button
                  type="button"
                  className="btn btn-secondary"
                  onClick={() => setRetiroModal(null)}
                >
                  Cancelar
                </button>
                <button type="submit" className="btn btn-primary">
                  Confirmar retiro
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {incModal && (
        <div className="modal-backdrop">
          <div className="modal-card">
            <h3 style={{ marginTop: 0 }}>
              Resolver inconsistencia: {incModal.alumno?.nombre} {incModal.alumno?.apellido}
            </h3>
            <p style={{ fontSize: '0.9rem', color: 'var(--text-muted)' }}>
              Entró al colegio a las {incModal.horaEntrada || '13:05'}, pero no estuvo en{' '}
              <strong>{incModal.materiaNombre}</strong>.
            </p>
            <div className="field">
              <label htmlFor="inc-obs">Observación / Motivo</label>
              <input
                id="inc-obs"
                type="text"
                className="input"
                placeholder="Ej: En enfermería / Se retiró con autorización"
                value={incObs}
                onChange={(e) => setIncObs(e.target.value)}
              />
            </div>
            <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap', justifyContent: 'flex-end' }}>
              <button
                type="button"
                className="btn btn-secondary"
                onClick={() => setIncModal(null)}
              >
                Cancelar
              </button>
              <button
                type="button"
                className="btn btn-primary"
                onClick={() => {
                  resolverInconsistencia(
                    incModal.id,
                    'AusenteJustificado',
                    incObs || 'Justificado por preceptoría'
                  );
                  setIncModal(null);
                }}
              >
                Justificar ausencia
              </button>
              <button
                type="button"
                className="btn btn-warn"
                onClick={() => {
                  resolverInconsistencia(
                    incModal.id,
                    'Retirado',
                    incObs || 'Retiro confirmado'
                  );
                  setIncModal(null);
                }}
              >
                Marcar Retirado
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
