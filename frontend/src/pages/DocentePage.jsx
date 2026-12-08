import { ArrowLeft, BookOpen, CheckCircle2, Clock, UserX } from 'lucide-react';
import { useMemo, useState } from 'react';
import { HelpBanner } from '../components/HelpBanner';
import { StatusBadge } from '../components/StatusBadge';
import { useAuth } from '../context/AuthContext';
import { useAppData } from '../context/AppDataContext';
import { CURSOS, getTodayStr } from '../data/mockData';

export function DocentePage() {
  const { user } = useAuth();
  const {
    alumnos,
    materias,
    asignaciones,
    asistenciasDiarias,
    asistenciasClase,
    registrarAsistenciaAula,
    showToast,
  } = useAppData();

  const hoy = getTodayStr();
  const [asignacionActiva, setAsignacionActiva] = useState(null);
  const [retiroModal, setRetiroModal] = useState(null);
  const [motivoRetiro, setMotivoRetiro] = useState('');

  // Docente ve sus clases asignadas; Admin y Suplente ven todas
  const misAsignaciones = useMemo(() => {
    if (user.rol === 'Admin' || user.rol === 'Suplente') return asignaciones;
    if (user.docenteId) {
      return asignaciones.filter((a) => a.docenteId === user.docenteId);
    }
    return asignaciones;
  }, [asignaciones, user]);

  const getMateriaNombre = (materiaId) =>
    materias.find((m) => m.id === materiaId)?.nombre || 'Materia';

  const getCursoNombre = (cursoId) =>
    CURSOS.find((c) => c.id === cursoId)?.nombre || `${cursoId}° Año`;

  const alumnosClase = useMemo(() => {
    if (!asignacionActiva) return [];
    return alumnos.filter((a) => a.activo && a.curso === asignacionActiva.cursoId);
  }, [asignacionActiva, alumnos]);

  const getEstadoEnAula = (alumnoId) => {
    const regClase = asistenciasClase.find(
      (c) =>
        c.alumnoId === alumnoId &&
        c.asignacionMateriaId === asignacionActiva.id &&
        c.fecha === hoy
    );
    if (regClase) return { estado: regClase.estado, origen: 'aula' };

    const regEntrada = asistenciasDiarias.find(
      (d) => d.alumnoId === alumnoId && d.fecha === hoy
    );
    if (regEntrada) return { estado: regEntrada.estado, origen: 'entrada' };

    return { estado: 'Pendiente', origen: 'ninguno' };
  };

  const handleMarcar = async (alumno, estado) => {
    if (estado === 'Retirado') {
      setRetiroModal(alumno);
      setMotivoRetiro('');
      return;
    }

    const res = await registrarAsistenciaAula({
      alumnoId: alumno.alumnoId,
      asignacionMateriaId: asignacionActiva.id,
      fecha: hoy,
      estado,
    });

    if (!res.ok) {
      showToast(res.error, 'warn');
      return;
    }

    const entrada = asistenciasDiarias.find(
      (d) => d.alumnoId === alumno.alumnoId && d.fecha === hoy
    );
    if (
      estado === 'Ausente' &&
      entrada &&
      ['Presente', 'Tardanza', 'TardanzaJustificada'].includes(entrada.estado)
    ) {
      showToast(
        `⚠️ Alerta enviada a Preceptoría: ${alumno.nombre} ${alumno.apellido} entró al colegio pero no está en el aula.`,
        'warn'
      );
    } else {
      showToast(`Asistencia actualizada: ${alumno.nombre} ${alumno.apellido}.`);
    }
  };

  const confirmarRetiro = async (e) => {
    e.preventDefault();
    if (!motivoRetiro.trim()) return;
    const res = await registrarAsistenciaAula({
      alumnoId: retiroModal.alumnoId,
      asignacionMateriaId: asignacionActiva.id,
      fecha: hoy,
      estado: 'Retirado',
      observacion: motivoRetiro.trim(),
    });
    if (res.ok) {
      showToast(`Retiro registrado para ${retiroModal.nombre} ${retiroModal.apellido}.`);
      setRetiroModal(null);
    }
  };

  return (
    <div>
      <div className="page-header">
        <div>
          <h1 className="page-title">
            {user.rol === 'Suplente' ? 'Cubrir Aula (Suplencia)' : 'Asistencia en el Aula'}
          </h1>
          <p className="page-subtitle">
            Los alumnos que entraron al colegio ya vienen marcados como Presentes. Solo ajustá excepciones.
          </p>
        </div>
        <div className="badge badge-Presente" style={{ fontSize: '0.88rem', padding: '8px 14px' }}>
          Hoy: {hoy}
        </div>
      </div>

      <HelpBanner text="Elegí tu materia y curso. Si un alumno figura como Presente en la entrada pero no está en el aula, marcalo como Ausente y Preceptoría recibirá una alerta automática." />

      {!asignacionActiva ? (
        <div className="grid-3">
          {misAsignaciones.map((asig) => {
            const cantAlumnos = alumnos.filter(
              (a) => a.activo && a.curso === asig.cursoId
            ).length;
            return (
              <button
                key={asig.id}
                type="button"
                className="course-card"
                onClick={() => setAsignacionActiva(asig)}
              >
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                  <span className="badge badge-TardanzaJustificada">
                    {getCursoNombre(asig.cursoId)}
                  </span>
                  <span style={{ display: 'inline-flex', alignItems: 'center', gap: 4, fontSize: '0.82rem', color: 'var(--text-light)' }}>
                    <Clock size={14} /> {asig.horario}
                  </span>
                </div>
                <div className="course-card-title" style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                  <BookOpen size={20} color="var(--primary)" />
                  {getMateriaNombre(asig.materiaId)}
                </div>
                <div style={{ color: 'var(--text-muted)', fontSize: '0.88rem' }}>
                  {cantAlumnos} alumnos en lista
                </div>
                <div style={{ color: 'var(--primary)', fontWeight: 700, fontSize: '0.9rem' }}>
                  Pasar lista →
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
                onClick={() => setAsignacionActiva(null)}
              >
                <ArrowLeft size={16} /> Mis clases
              </button>
              <div>
                <h2 style={{ margin: 0, fontSize: '1.2rem' }}>
                  {getMateriaNombre(asignacionActiva.materiaId)} ·{' '}
                  {getCursoNombre(asignacionActiva.cursoId)}
                </h2>
                <span style={{ fontSize: '0.85rem', color: 'var(--text-light)' }}>
                  Horario: {asignacionActiva.horario}
                </span>
              </div>
            </div>
          </div>

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Alumno</th>
                  <th>DNI</th>
                  <th>Estado actual</th>
                  <th>Acciones rápidas</th>
                </tr>
              </thead>
              <tbody>
                {alumnosClase.map((al) => {
                  const info = getEstadoEnAula(al.alumnoId);
                  return (
                    <tr key={al.alumnoId}>
                      <td>
                        <strong>
                          {al.apellido}, {al.nombre}
                        </strong>
                        {info.origen === 'entrada' && (
                          <div style={{ fontSize: '0.78rem', color: 'var(--text-light)' }}>
                            Pre-cargado desde entrada
                          </div>
                        )}
                      </td>
                      <td>{al.dni}</td>
                      <td>
                        <StatusBadge estado={info.estado} />
                      </td>
                      <td>
                        <div style={{ display: 'flex', gap: 6, flexWrap: 'wrap' }}>
                          <button
                            type="button"
                            className="btn btn-ok btn-sm"
                            onClick={() => handleMarcar(al, 'Presente')}
                          >
                            <CheckCircle2 size={14} /> Presente
                          </button>
                          <button
                            type="button"
                            className="btn btn-danger btn-sm"
                            onClick={() => handleMarcar(al, 'Ausente')}
                          >
                            <UserX size={14} /> Ausente en aula
                          </button>
                          <button
                            type="button"
                            className="btn btn-warn btn-sm"
                            onClick={() => handleMarcar(al, 'Tardanza')}
                          >
                            Tardanza
                          </button>
                          <button
                            type="button"
                            className="btn btn-secondary btn-sm"
                            onClick={() => handleMarcar(al, 'Retirado')}
                          >
                            Retirado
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
            <form onSubmit={confirmarRetiro}>
              <div className="field">
                <label htmlFor="motivo-aula">Motivo del retiro (obligatorio)</label>
                <input
                  id="motivo-aula"
                  type="text"
                  className="input"
                  placeholder="Ej: Se descompuso, pasa a enfermería"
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
    </div>
  );
}
