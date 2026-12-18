import { AlertTriangle, BarChart3, Calendar, Search, UserCheck } from 'lucide-react';
import { useEffect, useMemo, useState } from 'react';
import { HelpBanner } from '../components/HelpBanner';
import { StatusBadge } from '../components/StatusBadge';
import { useAppData } from '../context/AppDataContext';
import { useAuth } from '../context/AuthContext';
import { api } from '../services/api';
import { CURSOS, getTodayStr } from '../data/mockData';

const ESTADOS_QUE_CUENTAN_PRESENTE = ['Presente', 'Tardanza', 'TardanzaJustificada', 'Retirado'];

export function ReportesPage() {
  const { alumnos, showToast } = useAppData();
  const { user } = useAuth();
  const [resumenBackend, setResumenBackend] = useState(null);
  const [registrosServidor, setRegistrosServidor] = useState(null);
  const [yearInforme, setYearInforme] = useState(null);
  const [errorReporte, setErrorReporte] = useState(null);
  const [tab, setTab] = useState('riesgo'); // 'riesgo' | 'mensual' | 'dia' | 'historial'
  const [yearFilter, setYearFilter] = useState(String(new Date().getFullYear()));
  const [fechaDia, setFechaDia] = useState(getTodayStr());
  const [cursoDia, setCursoDia] = useState('1');
  const [busquedaAlumno, setBusquedaAlumno] = useState('');
  const [alumnoSeleccionado, setAlumnoSeleccionado] = useState(null);

  useEffect(() => {
    if (!user) return undefined;
    let activo = true;
    api.getReporteResumen(`${yearFilter}-01-01`, `${yearFilter}-12-31`)
      .then((resumen) => {
        if (!activo) return;
        const registros = resumen.registrosDiarios ?? resumen.RegistrosDiarios ?? [];
        setResumenBackend(resumen);
        setRegistrosServidor(registros.map((registro) => ({
          id: registro.registroId ?? registro.RegistroId,
          alumnoId: registro.alumnoId ?? registro.AlumnoId,
          fecha: registro.fecha ?? registro.Fecha,
          estado: registro.estado ?? registro.Estado,
          horaIngreso: registro.horaIngreso ?? registro.HoraIngreso ?? null,
          horaRetiro: registro.horaRetiro ?? registro.HoraRetiro ?? null,
          motivoRetiro: registro.motivoRetiro ?? registro.MotivoRetiro ?? null,
          observacion: registro.observacion ?? registro.Observacion ?? '',
        })));
        setYearInforme(yearFilter);
        setErrorReporte(null);
      })
      .catch((error) => {
        if (!activo) return;
        setErrorReporte({
          year: yearFilter,
          message: `No se pudo cargar el historial anual desde el servidor: ${error.message}`,
        });
        showToast(`No se pudieron cargar los datos históricos: ${error.message}`, 'warn');
      });
    return () => { activo = false; };
  }, [user, yearFilter, showToast]);

  const asistenciasDelAnio = useMemo(
    () => (yearInforme === yearFilter ? registrosServidor || [] : [])
      .filter((record) => record.fecha?.slice(0, 4) === yearFilter),
    [registrosServidor, yearInforme, yearFilter]
  );

  // Cálculo estadístico por alumno
  const estadisticasAlumnos = useMemo(() => {
    return alumnos
      .filter((a) => a.activo)
      .map((al) => {
        const regs = asistenciasDelAnio.filter((r) => r.alumnoId === al.alumnoId);
        const total = regs.length;
        const ausencias = regs.filter((r) => r.estado === 'Ausente').length;
        const presentes = regs.filter((r) => ESTADOS_QUE_CUENTAN_PRESENTE.includes(r.estado)).length;
        const pctInasistencia = total > 0 ? Math.round((ausencias / total) * 100) : 0;
        const pctAsistencia = total > 0 ? Math.round((presentes / total) * 100) : 100;
        return {
          ...al,
          total,
          ausencias,
          presentes,
          pctInasistencia,
          pctAsistencia,
          enRiesgo: pctInasistencia > 15,
        };
      });
  }, [alumnos, asistenciasDelAnio]);

  const alumnosEnRiesgo = useMemo(
    () =>
      estadisticasAlumnos
        .filter((a) => a.enRiesgo)
        .sort((a, b) => b.pctInasistencia - a.pctInasistencia),
    [estadisticasAlumnos]
  );

  const resumenCursos = useMemo(() => {
    return CURSOS.map((c) => {
      const delCurso = estadisticasAlumnos.filter((a) => a.curso === c.id);
      const promedio =
        delCurso.length > 0
          ? Math.round(delCurso.reduce((acc, a) => acc + a.pctAsistencia, 0) / delCurso.length)
          : 0;
      const enRiesgo = delCurso.filter((a) => a.enRiesgo).length;
      return {
        ...c,
        cantidad: delCurso.length,
        promedio,
        enRiesgo,
      };
    });
  }, [estadisticasAlumnos]);

  const promedioGeneral = useMemo(() => {
    if (estadisticasAlumnos.length === 0) return 0;
    return Math.round(
      estadisticasAlumnos.reduce((acc, a) => acc + a.pctAsistencia, 0) /
        estadisticasAlumnos.length
    );
  }, [estadisticasAlumnos]);

  const listaDia = useMemo(() => {
    return alumnos
      .filter((a) => a.activo && a.curso === Number(cursoDia))
      .map((al) => {
        const reg = registrosServidor?.find(
          (r) => r.alumnoId === al.alumnoId && r.fecha === fechaDia
        );
        return {
          ...al,
          estado: reg ? reg.estado : 'Pendiente',
          horaIngreso: reg?.horaIngreso || '—',
          horaRetiro: reg?.horaRetiro || '—',
          observacion: reg?.observacion || reg?.motivoRetiro || '—',
          cargadoPor: reg?.cargadoPor || '—',
        };
      });
  }, [alumnos, registrosServidor, cursoDia, fechaDia]);

  const resultadosHistorial = useMemo(() => {
    const q = busquedaAlumno.trim().toLowerCase();
    if (!q) return alumnos.filter((a) => a.activo).slice(0, 8);
    return alumnos
      .filter((a) => a.activo)
      .filter(
        (a) =>
          a.nombre.toLowerCase().includes(q) ||
          a.apellido.toLowerCase().includes(q) ||
          String(a.dni).includes(q)
      );
  }, [alumnos, busquedaAlumno]);

  const historialDelSeleccionado = useMemo(() => {
    if (!alumnoSeleccionado) return [];
    return asistenciasDelAnio
      .filter((r) => r.alumnoId === alumnoSeleccionado.alumnoId)
      .sort((a, b) => (a.fecha < b.fecha ? 1 : -1));
  }, [alumnoSeleccionado, asistenciasDelAnio]);

  if (errorReporte?.year === yearFilter) {
    return (
      <div>
        <div className="page-header">
          <div>
            <h1 className="page-title">Reportes y Análisis de Asistencia</h1>
            <p className="page-subtitle">Análisis de todas las asistencias del año lectivo seleccionado.</p>
          </div>
        </div>
        <div className="card" role="alert" style={{ color: 'var(--danger)' }}>{errorReporte.message}</div>
      </div>
    );
  }

  if (yearInforme !== yearFilter || !registrosServidor) {
    return (
      <div>
        <div className="page-header">
          <div>
            <h1 className="page-title">Reportes y Análisis de Asistencia</h1>
            <p className="page-subtitle">Análisis de todas las asistencias del año lectivo seleccionado.</p>
          </div>
        </div>
        <div className="card" role="status">Cargando el historial anual…</div>
      </div>
    );
  }

  return (
    <div>
      <div className="page-header">
        <div>
          <h1 className="page-title">Reportes y Análisis de Asistencia</h1>
          <p className="page-subtitle">
            Detectá alumnos en riesgo de deserción (&gt;15% de inasistencias) y consultá el historial completo.
          </p>
        </div>

      {resumenBackend && (
        <div className="card" style={{ marginBottom: 16 }}>
          <strong>Resumen histórico del servidor</strong>
          <span style={{ marginLeft: 12, color: 'var(--text-muted)' }}>
            Presentes: {resumenBackend.presentes ?? resumenBackend.Presentes} ·
            Ausentes injustificados: {resumenBackend.ausentesInjustificados ?? resumenBackend.AusentesInjustificados} ·
            Justificados: {resumenBackend.ausentesJustificados ?? resumenBackend.AusentesJustificados} ·
            Tardanzas: {resumenBackend.tardanzas ?? resumenBackend.Tardanzas} ·
            Retiros: {resumenBackend.retiros ?? resumenBackend.Retiros} ·
            Inconsistencias pendientes: {resumenBackend.inconsistenciasPendientes ?? resumenBackend.InconsistenciasPendientes}
          </span>
        </div>
      )}

        <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
          <label htmlFor="anio-lectivo" style={{ fontSize: '0.88rem', fontWeight: 700, color: 'var(--text-muted)' }}>
            Año lectivo:
          </label>
          <select
            id="anio-lectivo"
            className="select"
            style={{ width: 'auto' }}
            value={yearFilter}
            onChange={(e) => setYearFilter(e.target.value)}
          >
            <option value="2026">2026</option>
            <option value="2025">2025</option>
          </select>
        </div>
      </div>

      <HelpBanner text="Estos indicadores se calculan automáticamente con los registros de asistencia cargados. Si un alumno supera el 15% de faltas, aparece destacado en la pestaña 'Alumnos en riesgo'." />

      <div className="kpi-grid">
        <div className="kpi-card">
          <div className="kpi-label">Asistencia promedio escolar</div>
          <div className="kpi-value" style={{ color: 'var(--primary)' }}>
            {promedioGeneral}%
          </div>
        </div>
        <div className="kpi-card">
          <div className="kpi-label">Alumnos activos</div>
          <div className="kpi-value">{estadisticasAlumnos.length}</div>
        </div>
        <div className="kpi-card">
          <div className="kpi-label">Alumnos en riesgo (&gt;15% faltas)</div>
          <div className="kpi-value" style={{ color: alumnosEnRiesgo.length > 0 ? 'var(--danger)' : 'var(--ok)' }}>
            {alumnosEnRiesgo.length}
          </div>
        </div>
        <div className="kpi-card">
          <div className="kpi-label">Registros analizados</div>
          <div className="kpi-value">{asistenciasDelAnio.length}</div>
        </div>
      </div>

      <div className="tabs">
        <button
          type="button"
          className={`tab-btn ${tab === 'riesgo' ? 'active' : ''}`}
          onClick={() => setTab('riesgo')}
        >
          Alumnos en riesgo ({alumnosEnRiesgo.length})
        </button>
        <button
          type="button"
          className={`tab-btn ${tab === 'mensual' ? 'active' : ''}`}
          onClick={() => setTab('mensual')}
        >
          Porcentaje por curso
        </button>
        <button
          type="button"
          className={`tab-btn ${tab === 'dia' ? 'active' : ''}`}
          onClick={() => setTab('dia')}
        >
          Lista del día por curso
        </button>
        <button
          type="button"
          className={`tab-btn ${tab === 'historial' ? 'active' : ''}`}
          onClick={() => setTab('historial')}
        >
          Historial por alumno
        </button>
      </div>

      {tab === 'riesgo' && (
        <div className="card">
          <h2 style={{ marginTop: 0, fontSize: '1.15rem', display: 'flex', alignItems: 'center', gap: 8 }}>
            <AlertTriangle size={20} color="var(--danger)" />
            Alerta temprana: Alumnos con más del 15% de inasistencias
          </h2>
          {alumnosEnRiesgo.length === 0 ? (
            <p style={{ color: 'var(--ok)', fontWeight: 600 }}>
              Ningún alumno supera el 15% de inasistencias en este período.
            </p>
          ) : (
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Alumno</th>
                    <th>DNI</th>
                    <th>Curso</th>
                    <th>Faltas / Clases</th>
                    <th>% Inasistencia</th>
                    <th>Acción</th>
                  </tr>
                </thead>
                <tbody>
                  {alumnosEnRiesgo.map((al) => (
                    <tr key={al.alumnoId}>
                      <td>
                        <strong>
                          {al.apellido}, {al.nombre}
                        </strong>
                      </td>
                      <td>{al.dni}</td>
                      <td>{al.curso}° Año</td>
                      <td>
                        {al.ausencias} de {al.total} días
                      </td>
                      <td>
                        <span className="badge badge-Ausente">{al.pctInasistencia}% faltas</span>
                      </td>
                      <td>
                        <button
                          type="button"
                          className="btn btn-secondary btn-sm"
                          onClick={() => {
                            setAlumnoSeleccionado(al);
                            setTab('historial');
                          }}
                        >
                          Ver historial
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      )}

      {tab === 'mensual' && (
        <div className="card">
          <h2 style={{ marginTop: 0, fontSize: '1.15rem', display: 'flex', alignItems: 'center', gap: 8 }}>
            <BarChart3 size={20} color="var(--primary)" />
            Porcentaje de asistencia por curso
          </h2>
          <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
            {resumenCursos.map((c) => (
              <div key={c.id}>
                <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 6 }}>
                  <strong>
                    {c.nombre} ({c.cantidad} alumnos)
                  </strong>
                  <span style={{ fontWeight: 700 }}>
                    {c.promedio}% asistencia
                    {c.enRiesgo > 0 && (
                      <span style={{ color: 'var(--danger)', marginLeft: 10, fontSize: '0.84rem' }}>
                        · {c.enRiesgo} en riesgo
                      </span>
                    )}
                  </span>
                </div>
                <div className="progress-track">
                  <div
                    className="progress-fill"
                    style={{
                      width: `${c.promedio}%`,
                      background: c.promedio >= 85 ? 'var(--primary)' : '#d97706',
                    }}
                  />
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {tab === 'dia' && (
        <div className="card">
          <div style={{ display: 'flex', gap: 12, flexWrap: 'wrap', marginBottom: 16 }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
              <Calendar size={16} />
              <input
                type="date"
                className="input"
                style={{ width: 'auto' }}
                value={fechaDia}
                onChange={(e) => setFechaDia(e.target.value)}
              />
            </div>
            <select
              className="select"
              style={{ width: 'auto' }}
              value={cursoDia}
              onChange={(e) => setCursoDia(e.target.value)}
            >
              {CURSOS.map((c) => (
                <option key={c.id} value={c.id}>
                  {c.nombre}
                </option>
              ))}
            </select>
          </div>

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Alumno</th>
                  <th>DNI</th>
                  <th>Estado</th>
                  <th>Hora suceso</th>
                  <th>Hora retiro</th>
                  <th>Observación</th>
                  <th>Cargado por</th>
                </tr>
              </thead>
              <tbody>
                {listaDia.map((row) => (
                  <tr key={row.alumnoId}>
                    <td>
                      <strong>
                        {row.apellido}, {row.nombre}
                      </strong>
                    </td>
                    <td>{row.dni}</td>
                    <td>
                      <StatusBadge estado={row.estado} />
                    </td>
                    <td>{row.horaIngreso}</td>
                    <td>{row.horaRetiro}</td>
                    <td style={{ color: 'var(--text-muted)' }}>{row.observacion}</td>
                    <td style={{ fontSize: '0.82rem', color: 'var(--text-light)' }}>{row.cargadoPor}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}

      {tab === 'historial' && (
        <div className="grid-2">
          <div className="card">
            <h2 style={{ marginTop: 0, fontSize: '1.1rem' }}>Buscar alumno</h2>
            <div style={{ position: 'relative', marginBottom: 14 }}>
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
                placeholder="Escribí DNI, nombre o apellido..."
                value={busquedaAlumno}
                onChange={(e) => setBusquedaAlumno(e.target.value)}
              />
            </div>
            <div style={{ display: 'flex', flexDirection: 'column', gap: 8 }}>
              {resultadosHistorial.map((al) => (
                <button
                  key={al.alumnoId}
                  type="button"
                  className="btn btn-secondary"
                  style={{
                    justifyContent: 'space-between',
                    borderColor:
                      alumnoSeleccionado?.alumnoId === al.alumnoId
                        ? 'var(--primary)'
                        : 'var(--border)',
                  }}
                  onClick={() => setAlumnoSeleccionado(al)}
                >
                  <span>
                    {al.apellido}, {al.nombre} ({al.curso}° Año)
                  </span>
                  <span style={{ fontSize: '0.82rem', color: 'var(--text-light)' }}>
                    DNI {al.dni}
                  </span>
                </button>
              ))}
            </div>
          </div>

          <div className="card">
            {!alumnoSeleccionado ? (
              <div style={{ color: 'var(--text-muted)', padding: '24px 0', textAlign: 'center' }}>
                <UserCheck size={32} style={{ opacity: 0.5, marginBottom: 8 }} />
                <div>Seleccioná un alumno de la lista para ver su historial completo.</div>
              </div>
            ) : (
              <div>
                <h2 style={{ marginTop: 0, fontSize: '1.15rem' }}>
                  {alumnoSeleccionado.apellido}, {alumnoSeleccionado.nombre}
                </h2>
                <p style={{ color: 'var(--text-muted)', fontSize: '0.88rem', marginTop: 0 }}>
                  DNI {alumnoSeleccionado.dni} · {alumnoSeleccionado.curso}° Año
                </p>

                <div className="table-wrap">
                  <table>
                    <thead>
                      <tr>
                        <th>Fecha</th>
                        <th>Estado</th>
                        <th>Cargado por / Auditoría</th>
                        <th>Observación</th>
                      </tr>
                    </thead>
                    <tbody>
                      {historialDelSeleccionado.map((h) => (
                        <tr key={h.id}>
                          <td>
                            {h.fecha}
                            {h.horaIngreso || h.horaRetiro ? (
                              <div style={{ fontSize: '0.78rem', color: 'var(--text-light)' }}>
                                Suceso: {h.horaIngreso || h.horaRetiro}
                              </div>
                            ) : null}
                          </td>
                          <td>
                            <StatusBadge estado={h.estado} />
                          </td>
                          <td style={{ fontSize: '0.8rem', color: 'var(--text-muted)' }}>
                            <div>{h.cargadoPor || '—'}</div>
                            {h.creadoEn && (
                              <div style={{ color: 'var(--text-light)' }}>
                                Carga real: {h.creadoEn}
                              </div>
                            )}
                          </td>
                          <td style={{ fontSize: '0.84rem', color: 'var(--text-muted)' }}>
                            {h.observacion || h.motivoRetiro || '—'}
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              </div>
            )}
          </div>
        </div>
      )}
    </div>
  );
}
