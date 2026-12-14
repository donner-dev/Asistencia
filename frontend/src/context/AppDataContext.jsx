import { createContext, useContext, useEffect, useMemo, useState } from 'react';
import { api } from '../services/api';
import {
  addPendingSync,
  getPendingSync,
  loadCache,
  removePendingSync,
  saveCache,
  updatePendingSync,
} from '../services/offlineDb';
import { useAuth } from './AuthContext';

const AppDataContext = createContext(null);
const newOperationId = () => crypto.randomUUID();
const nowUtc = () => new Date().toISOString();

function normalizeAlumno(value) {
  return {
    alumnoId: value.alumnoId ?? value.AlumnoId,
    dni: value.dni ?? value.Dni,
    nombre: value.nombre ?? value.Nombre,
    apellido: value.apellido ?? value.Apellido,
    fechaNacimiento: value.fechaNacimiento ?? value.FechaNacimiento,
    curso: value.curso ?? value.Curso,
    activo: value.activo ?? value.Activo ?? true,
  };
}

function normalizeAsignacion(value) {
  return {
    id: value.id ?? value.Id ?? value.asignacionMateriaId ?? value.AsignacionMateriaId,
    asignacionMateriaId: value.asignacionMateriaId ?? value.AsignacionMateriaId ?? value.id ?? value.Id,
    curso: value.curso ?? value.Curso,
    materiaId: value.materiaId ?? value.MateriaId,
    docenteId: value.docenteId ?? value.DocenteId,
    materiaNombre: value.materiaNombre ?? value.MateriaNombre,
    docenteNombre: value.docenteNombre ?? value.DocenteNombre,
    docenteApellido: value.docenteApellido ?? value.DocenteApellido,
  };
}

function normalizeAsistencia(value, fecha) {
  return {
    id: value.id ?? value.Id ?? `${value.alumnoId}-${fecha}`,
    alumnoId: value.alumnoId ?? value.AlumnoId,
    fecha,
    estado: value.estado ?? value.Estado ?? 'Pendiente',
    horaIngreso: value.horaIngreso ?? value.HoraIngreso ?? null,
    horaRetiro: value.horaRetiro ?? value.HoraRetiro ?? null,
    motivoRetiro: value.motivoRetiro ?? value.MotivoRetiro ?? null,
    observacion: value.observacion ?? value.Observacion ?? '',
    cargadoPor: value.cargadoPor ?? '',
  };
}

function normalizePlanilla(value, asignacionMateriaId, fecha) {
  return {
    id: `clase-${asignacionMateriaId}-${value.alumnoId}-${fecha}`,
    alumnoId: value.alumnoId ?? value.AlumnoId,
    asignacionMateriaId,
    fecha,
    estado: value.estado ?? value.Estado ?? 'Ausente',
    observacion: value.observacion ?? value.Observacion ?? '',
    inconsistencia: value.inconsistencia ?? value.Inconsistencia ?? null,
  };
}

function isRetryableStatus(status) {
  return status === 'Pendiente' || status === 'Error';
}

export function AppDataProvider({ children }) {
  const { user } = useAuth();
  const [alumnos, setAlumnos] = useState([]);
  const [docentes, setDocentes] = useState([]);
  const [materias, setMaterias] = useState([]);
  const [asignaciones, setAsignaciones] = useState([]);
  const [asistenciasDiarias, setAsistenciasDiarias] = useState([]);
  const [asistenciasClase, setAsistenciasClase] = useState([]);
  const [browserOnline, setBrowserOnline] = useState(() => navigator.onLine);
  const [simulatedOffline, setSimulatedOffline] = useState(false);
  const [pendingCount, setPendingCount] = useState(0);
  const [toast, setToast] = useState(null);
  const isOnline = browserOnline && !simulatedOffline;

  const showToast = (message, type = 'info') => {
    setToast({ message, type, id: Date.now() });
    window.setTimeout(() => setToast(null), 3600);
  };

  const refreshPendingCount = async () => {
    const items = await getPendingSync();
    setPendingCount(items.filter((item) => item.syncStatus !== 'Sincronizada').length);
  };

  useEffect(() => {
    loadCache()
      .then((cache) => {
        if (!cache) return;
        setAlumnos(cache.alumnos || []);
        setDocentes(cache.docentes || []);
        setMaterias(cache.materias || []);
        setAsignaciones(cache.asignaciones || []);
        setAsistenciasDiarias(cache.asistenciasDiarias || []);
        setAsistenciasClase(cache.asistenciasClase || []);
      })
      .catch(() => undefined);
  }, []);

  useEffect(() => {
    saveCache({ alumnos, docentes, materias, asignaciones, asistenciasDiarias, asistenciasClase }).catch(() => undefined);
  }, [alumnos, docentes, materias, asignaciones, asistenciasDiarias, asistenciasClase]);

  useEffect(() => {
    const onOnline = () => setBrowserOnline(true);
    const onOffline = () => setBrowserOnline(false);
    window.addEventListener('online', onOnline);
    window.addEventListener('offline', onOffline);
    refreshPendingCount().catch(() => undefined);
    return () => {
      window.removeEventListener('online', onOnline);
      window.removeEventListener('offline', onOffline);
    };
  }, []);

  useEffect(() => {
    if (!user || !isOnline) return;
    const loadBackendData = async () => {
      try {
        const materiasResponse = await api.getMaterias(user.token);
        setMaterias(materiasResponse.map((item) => ({ id: item.id, nombre: item.nombre })));

        if (user.rol === 'Admin' || user.rol === 'Preceptor') {
          const alumnosResponse = await api.getAlumnos(user.token);
          setAlumnos(alumnosResponse.map(normalizeAlumno));
        }
        if (user.rol === 'Admin') {
          const [docentesResponse, asignacionesResponse] = await Promise.all([
            api.getDocentes(user.token),
            api.getAsignaciones(user.token),
          ]);
          setDocentes(docentesResponse.map((item) => ({ ...item, id: item.id, activo: item.activo ?? true })));
          setAsignaciones(asignacionesResponse.map(normalizeAsignacion));
        }
        if (user.rol === 'Docente') {
          const clases = await api.getMisClases(user.token);
          setAsignaciones(clases.map(normalizeAsignacion));
          const fecha = new Date().toISOString().slice(0, 10);
          const planillas = await Promise.all(clases.map((clase) => api.getPlanillaClase(user.token, clase.asignacionMateriaId, fecha)));
          const rows = planillas.flatMap((planilla, index) => (planilla.filas || []).map((row) => normalizePlanilla(row, clases[index].asignacionMateriaId, fecha)));
          setAsistenciasClase(rows);
          setAlumnos(planillas.flatMap((planilla) => (planilla.filas || []).map(normalizeAlumno)).filter((item, index, list) => list.findIndex((other) => other.alumnoId === item.alumnoId) === index));
        }
      } catch (error) {
        showToast(`No se pudieron cargar los datos del backend: ${error.message}`, 'warn');
      }
    };
    loadBackendData();
  }, [user, isOnline]);

  const syncPending = async () => {
    if (!user || !isOnline) return;
    const pending = (await getPendingSync()).filter((item) => isRetryableStatus(item.syncStatus));
    const daily = pending.filter((item) => item.entidad === 'EntradaDiaria');
    const classes = pending.filter((item) => item.entidad === 'AsistenciaClase');
    const withdrawals = pending.filter((item) => item.entidad === 'Retiro');

    const processBatch = async (items, syncFunction) => {
      if (!items.length) return;
      try {
        items.forEach((item) => updatePendingSync(item.operacionId, { syncStatus: 'EnProceso' }).catch(() => undefined));
        const results = await syncFunction(user.token, items.map((item) => item.payload));
        for (const result of results) {
          if (result.resultado === 'aplicado' || result.resultado === 'yaaplicado') {
            await removePendingSync(result.operacionId);
          } else {
            await updatePendingSync(result.operacionId, {
              syncStatus: 'Error',
              intentos: (items.find((item) => item.operacionId === result.operacionId)?.intentos || 0) + 1,
              ultimoError: result.mensaje || result.resultado,
              serverModificadoEn: result.serverModificadoEn || null,
            });
          }
        }
      } catch (error) {
        await Promise.all(items.map((item) => updatePendingSync(item.operacionId, {
          syncStatus: 'Error',
          intentos: item.intentos + 1,
          ultimoError: error.message,
        })));
      }
    };

    await processBatch(daily, api.syncEntradasDiarias);
    await processBatch(classes, api.syncPlanillasClase);
    for (const item of withdrawals) {
      try {
        await api.registrarRetiro(user.token, item.payload);
        await removePendingSync(item.operacionId);
      } catch (error) {
        await updatePendingSync(item.operacionId, { syncStatus: 'Error', intentos: item.intentos + 1, ultimoError: error.message });
      }
    }
    await refreshPendingCount();
  };

  useEffect(() => {
    if (isOnline && user) syncPending().catch(() => undefined);
  }, [isOnline, user]);

  const saveOperation = async (entidad, payload, claveUnica) => {
    await addPendingSync({ operacionId: newOperationId(), entidad, claveUnica, payload, updatedAtUtc: payload.updatedAtUtc || nowUtc() });
    await refreshPendingCount();
  };

  const registrarEntrada = async ({ alumnoId, fecha, estado, observacion = '' }) => {
    const alumno = alumnos.find((item) => item.alumnoId === alumnoId);
    if (!alumno) return { ok: false, error: 'Alumno no encontrado.' };
    if (estado === 'Retirado') {
      return { ok: false, error: 'El retiro se registra con el formulario de retiro del Preceptor.' };
    }
    const horaIngreso = ['Tardanza', 'TardanzaJustificada'].includes(estado) ? new Date().toTimeString().slice(0, 8) : null;
    const payload = { operacionId: newOperationId(), alumnoId, fecha, estado, horaIngreso, observacion: observacion.trim() || null, updatedAtUtc: nowUtc() };
    setAsistenciasDiarias((previous) => [...previous.filter((item) => !(item.alumnoId === alumnoId && item.fecha === fecha)), normalizeAsistencia(payload, fecha)]);
    await saveOperation('EntradaDiaria', payload, `${alumnoId}-${fecha}`);
    if (isOnline && user) await syncPending();
    return { ok: true, estadoFinal: estado };
  };

  const registrarRetiro = async ({ alumnoId, fecha, horaRetiro, motivo }) => {
    const payload = { alumnoId, fecha, horaRetiro: horaRetiro || new Date().toTimeString().slice(0, 8), motivo: motivo.trim() };
    setAsistenciasDiarias((previous) => previous.map((item) => item.alumnoId === alumnoId && item.fecha === fecha ? { ...item, horaRetiro: payload.horaRetiro, motivoRetiro: payload.motivo } : item));
    await saveOperation('Retiro', payload, `${alumnoId}-${fecha}-retiro`);
    if (isOnline && user) await syncPending();
    return { ok: true };
  };

  const marcarCursoPresente = async (curso, fecha) => {
    const response = isOnline && user ? await api.marcarPresentes(user.token, { curso, fecha }) : null;
    if (response) {
      setAsistenciasDiarias((previous) => [...previous, ...response.map((item) => normalizeAsistencia(item, fecha))]);
      return { ok: true };
    }
    const courseStudents = alumnos.filter((item) => item.curso === curso && item.activo);
    for (const student of courseStudents) await registrarEntrada({ alumnoId: student.alumnoId, fecha, estado: 'Presente' });
    return { ok: true };
  };

  const registrarAsistenciaAula = async ({ alumnoId, asignacionMateriaId, fecha, estado, observacion = '' }) => {
    if (!['Presente', 'Ausente'].includes(estado)) return { ok: false, error: 'El aula solo admite Presente o Ausente.' };
    const payload = { operacionId: newOperationId(), alumnoId, asignacionMateriaId, fecha, estado, observacion: observacion.trim() || null, updatedAtUtc: nowUtc() };
    setAsistenciasClase((previous) => [...previous.filter((item) => !(item.alumnoId === alumnoId && item.asignacionMateriaId === asignacionMateriaId && item.fecha === fecha)), normalizePlanilla(payload, asignacionMateriaId, fecha)]);
    await saveOperation('AsistenciaClase', payload, `${alumnoId}-${asignacionMateriaId}-${fecha}`);
    if (isOnline && user) await syncPending();
    return { ok: true, estadoFinal: estado };
  };

  const guardarAlumno = async (form) => {
    const dto = { dni: Number(form.dni), nombre: form.nombre, apellido: form.apellido, fechaNacimiento: form.fechaNacimiento, curso: Number(form.curso) };
    const response = form.alumnoId ? await api.updateAlumno(user.token, form.alumnoId, dto) : await api.createAlumno(user.token, dto);
    const item = normalizeAlumno(response);
    setAlumnos((previous) => form.alumnoId ? previous.map((value) => value.alumnoId === item.alumnoId ? item : value) : [...previous, item]);
  };

  const darDeBajaAlumno = async (alumnoId) => { await api.deleteAlumno(user.token, alumnoId); setAlumnos((previous) => previous.filter((item) => item.alumnoId !== alumnoId)); };
  const agregarDocente = async (dto) => { const response = await api.createDocente(user.token, dto); setDocentes((previous) => [...previous, response]); };
  const darDeBajaDocente = async (id) => { await api.deleteDocente(user.token, id); setDocentes((previous) => previous.filter((item) => item.id !== id)); };
  const agregarAsignacion = async (dto) => { const response = await api.createAsignacion(user.token, dto); setAsignaciones((previous) => [...previous, normalizeAsignacion(response)]); return { ok: true }; };
  const resolverInconsistencia = () => showToast('La resolución debe registrarse desde los endpoints de asistencia definidos por el backend.');

  const inconsistencias = useMemo(() => asistenciasClase.filter((item) => item.inconsistencia), [asistenciasClase]);

  return (
    <AppDataContext.Provider value={{
      alumnos, docentes, materias, asignaciones, asistenciasDiarias, asistenciasClase, inconsistencias,
      isOnline, simulatedOffline, setSimulatedOffline, pendingCount, syncPending, registrarEntrada,
      registrarRetiro, marcarCursoPresente, registrarAsistenciaAula, resolverInconsistencia,
      guardarAlumno, darDeBajaAlumno, agregarDocente, darDeBajaDocente, agregarAsignacion,
       toast, showToast,
    }}>
      {children}
    </AppDataContext.Provider>
  );
}

export function useAppData() { return useContext(AppDataContext); }
