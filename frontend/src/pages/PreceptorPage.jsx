import {
  AlertTriangle,
  ArrowLeft,
  Calendar,
  CheckCheck,
  Search,
  UserCheck,
  UserX,
} from 'lucide-react';
import { useEffect, useMemo, useState } from 'react';
import { FormMessage } from '../components/FormMessage';
import { HelpBanner } from '../components/HelpBanner';
import { StatusBadge } from '../components/StatusBadge';
import { useAuth } from '../context/AuthContext';
import { useAppData } from '../context/AppDataContext';
import { useSubmit } from '../hooks/useSubmit';
import { CURSOS, getTodayStr } from '../data/mockData';

export function PreceptorPage() {
  const { user } = useAuth();
  const {
    alumnos,
    asistenciasDiarias,
    cargarEntradasCurso,
    inconsistencias,
    fechaAsistenciaSeleccionada: fecha,
    setFechaAsistenciaSeleccionada: setFecha,
    registrarEntrada,
    registrarRetiro,
    marcarCursoPresente,
    resolverInconsistencia,
    showToast,
  } = useAppData();

  const hoy = getTodayStr();
  const [tab, setTab] = useState('cursos');
  const [cursoActivo, setCursoActivo] = useState(null);
  const [obsRetroactiva, setObsRetroactiva] = useState('');
  const [busqueda, setBusqueda] = useState('');

  // Modal para Retiro con motivo obligatorio
  const [retiroModal, setRetiroModal] = useState(null);
  const [motivoRetiro, setMotivoRetiro] = useState('');
  const retiroSubmit = useSubmit();

  // Modal para resolver inconsistencia
  const [incModal, setIncModal] = useState(null);
  const [incObs, setIncObs] = useState('');
  const [resolviendoInc, setResolviendoInc] = useState(false);

  const esRetroactiva = fecha < hoy;

  useEffect(() => {
    if (!cursoActivo) return;
    cargarEntradasCurso(cursoActivo, fecha).catch((error) => {
      showToast(`No se pudo cargar la asistencia del curso: ${error.message}`, 'warn');
    });
  }, [cursoActivo, fecha, cargarEntradasCurso, showToast]);

  useEffect(() => {
    if (cursoActivo) return;
    let active = true;
    Promise.allSettled(CURSOS.map((curso) => cargarEntradasCurso(curso.id, fecha)))
      .then((results) => {
        if (!active) return;
        const errors = [...new Set(results
          .filter((result) => result.status === 'rejected')
          .map((result) => result.reason.message))];
        if (errors.length) {
          showToast(`No se pudo cargar la asistencia de algunos cursos: ${errors.join('; ')}`, 'warn');
        }
      });
    return () => { active = false; };
  }, [fecha, cursoActivo, cargarEntradasCurso, showToast]);

  const alumnosPorCurso = useMemo(() => {
    const map = {};
    CURSOS.forEach((c) => {
      map[c.id] = alumnos.filter((a) => a.activo && a.curso === c.id);
    });
    return map;
  }, [alumnos]);

  const getEstadoAlumno = (alumnoId) => {
    const reg = asistenciasDiarias.find((r) => r.alumnoId === alumnoId && r.fecha === fecha);
    if (reg?.horaRetiro) return 'Retirado';
    return reg?.estado || null;
  };

  const handleMarcarTodos = async () => {
    if (esRetroactiva && !obsRetroactiva.trim()) {
      showToast('Para una carga retroactiva, escribí el motivo antes de marcar presentes.', 'warn');
      return;
    }
    try {
      const res = await marcarCursoPresente(cursoActivo, fecha, obsRetroactiva);
      if (!res.ok) showToast(res.error, 'warn');
    } catch (error) {
      showToast(`No se pudo marcar presentes: ${error.message}`, 'warn');
    }
  };

  const handleMarcarEstado = async (alumno, estado) => {
    if (estado === 'Retirado') {
      if (user.rol !== 'Preceptor') {
        showToast('Solo el rol Preceptor puede registrar retiros.', 'warn');
        return;
      }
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

  const handleResolverInconsistencia = async (estado, observacion) => {
    if (!incModal || resolviendoInc) return;
    setResolviendoInc(true);
    try {
      const result = await resolverInconsistencia(incModal, estado, observacion);
      if (result?.ok) setIncModal(null);
    } catch (error) {
      showToast(`No se pudo resolver la inconsistencia: ${error.message}`, 'warn');
    } finally {
      setResolviendoInc(false);
    }
  };

  const confirmarRetiro = async (e) => {
    e.preventDefault();
    if (!motivoRetiro.trim()) return;
    await retiroSubmit.run(async () => {
      const result = await registrarRetiro({
        alumnoId: retiroModal.alumnoId,
        fecha,
        horaRetiro: new Date().toTimeString().slice(0, 8),
        motivo: motivoRetiro.trim(),
      });
      if (result.ok) {
        showToast(`Retiro registrado para ${retiroModal.nombre} ${retiroModal.apellido}.`);
        setRetiroModal(null);
      }
      return result;
    });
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

      <FormMessage success={retiroSubmit.success ? 'Retiro registrado correctamente.' : false} />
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
      </div>

      {tab === 'inconsistencias' ? (
        <div className="card">
            <h2 style={{ marginTop: 0, fontSize: '1.15rem' }}>
            Inconsistencias de asistencia
          </h2>
          {inconsistencias.length === 0 ? (
            <p style={{ color: 'var(--text-muted)' }}>
              No hay inconsistencias pendientes.
            </p>
          ) : (
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Alumno</th>
                    <th>Curso</th>
                    <th>Materia</th>
                    <th>Tipo de inconsistencia</th>
                    <th>Acción</th>
                  </tr>
                </thead>
                <tbody>
                  {inconsistencias.map((inc) => (
                    <tr key={inc.id}>
                      <td>
                        {(() => {
                          const alumno = alumnos.find((item) => item.alumnoId === inc.alumnoId);
                          return <><strong>{alumno?.apellido || inc.apellido}, {alumno?.nombre || inc.nombre}</strong><div style={{ fontSize: '0.8rem', color: 'var(--text-light)' }}>DNI {alumno?.dni || inc.dni}</div></>;
                        })()}
                      </td>
                      <td>{alumnos.find((item) => item.alumnoId === inc.alumnoId)?.curso || '—'}° Año</td>
                      <td>{inc.materiaNombre || 'Materia no identificada'}</td>
                      <td>{inc.inconsistencia}</td>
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
                  {lista.length} alumnos activos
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
                            title="Marcar llegada tarde"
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
                          {user.rol === 'Preceptor' && (
                            <button
                              type="button"
                              className="btn btn-secondary btn-sm"
                              onClick={() => handleMarcarEstado(al, 'Retirado')}
                            >
                              Retiro
                            </button>
                          )}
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
              <FormMessage error={retiroSubmit.error} />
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
                <button type="submit" className="btn btn-primary" disabled={retiroSubmit.isSubmitting}>
                  {retiroSubmit.isSubmitting ? 'Guardando...' : 'Confirmar retiro'}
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
              Resolver inconsistencia: {alumnos.find((a) => a.alumnoId === incModal.alumnoId)?.nombre || ''} {alumnos.find((a) => a.alumnoId === incModal.alumnoId)?.apellido || ''}
            </h3>
            <p style={{ fontSize: '0.9rem', color: 'var(--text-muted)' }}>
              {incModal.inconsistencia || 'Se detectó una diferencia entre la entrada y la clase.'}{' '}
              <strong>{incModal.materiaNombre ? `Materia: ${incModal.materiaNombre}` : 'Materia no identificada'}</strong>.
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
                disabled={resolviendoInc}
                onClick={() => handleResolverInconsistencia('Ausente', incObs || 'Confirmado ausente por preceptoría')}
              >
                Marcar Ausente
              </button>
              <button
                type="button"
                className="btn btn-primary"
                disabled={resolviendoInc}
                onClick={() => handleResolverInconsistencia('AusenteJustificado', incObs || 'Justificado por preceptoría')}
              >
                Justificar ausencia
              </button>
              {user.rol === 'Preceptor' && (
                <button
                  type="button"
                  className="btn btn-warn"
                  disabled={resolviendoInc}
                  onClick={() => handleResolverInconsistencia('Retirado', incObs || 'Retiro confirmado')}
                >
                  Retiro
                </button>
              )}
              <button
                type="button"
                className="btn btn-secondary"
                disabled={resolviendoInc}
                onClick={() => setIncModal(null)}
              >
                Cancelar
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
