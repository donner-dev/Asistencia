import { ArrowLeft, BookOpen, CheckCircle2, UserX } from 'lucide-react';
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

  const getCursoNombre = (curso) =>
    CURSOS.find((c) => c.id === curso)?.nombre || `${curso}° Año`;

  const alumnosClase = useMemo(() => {
    if (!asignacionActiva) return [];
    return alumnos.filter((a) => a.activo && a.curso === asignacionActiva.curso);
  }, [asignacionActiva, alumnos]);

  const getEstadoEnAula = (alumnoId) => {
    const regClase = asistenciasClase.find(
      (c) =>
        c.alumnoId === alumnoId &&
        c.asignacionMateriaId === (asignacionActiva.asignacionMateriaId || asignacionActiva.id) &&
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
    const res = await registrarAsistenciaAula({
      alumnoId: alumno.alumnoId,
      asignacionMateriaId: asignacionActiva.asignacionMateriaId || asignacionActiva.id,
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
              (a) => a.activo && a.curso === asig.curso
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
                    {getCursoNombre(asig.curso)}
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
                  {getCursoNombre(asignacionActiva.curso)}
                </h2>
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
    </div>
  );
}
