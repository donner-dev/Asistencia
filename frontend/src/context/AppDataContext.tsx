import { createContext, useCallback, useContext, useEffect, useMemo, useRef, useState } from 'react';
import { api } from '../services/api';
import { getTodayStr } from '../data/mockData';
import {
  addPendingSync,
  getPendingSync,
  loadCache,
  removePendingSync,
  saveCache,
  updatePendingSync,
} from '../services/offlineDb';
import { useAuth } from './AuthContext';
import type { Alumno, Asistencia, Clase, Docente } from '../types';

const AppDataContext = createContext<any>(null);
const newOperationId = () => crypto.randomUUID();
const nowUtc = () => new Date().toISOString();

function normalizeAlumno(value: any): Alumno {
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

function normalizeAsignacion(value: any): Clase {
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

function normalizeAsistencia(value: any, fecha: string): Asistencia {
  return {
    id: value.id ?? value.Id ?? `${value.alumnoId ?? value.AlumnoId}-${fecha}`,
    alumnoId: value.alumnoId ?? value.AlumnoId,
    fecha,
    estado: value.estado ?? value.Estado ?? value.estadoFinal ?? value.EstadoFinal ?? 'Pendiente',
    horaIngreso: value.horaIngreso ?? value.HoraIngreso ?? null,
    horaRetiro: value.horaRetiro ?? value.HoraRetiro ?? null,
    motivoRetiro: value.motivoRetiro ?? value.MotivoRetiro ?? null,
    observacion: value.observacion ?? value.Observacion ?? '',
    cargadoPor: value.cargadoPor ?? '',
  };
}

function normalizeEntradaCurso(value, fecha) {
  return {
    alumnoId: value.alumnoId ?? value.AlumnoId,
    fecha,
    estado: value.estado ?? value.Estado ?? null,
    horaIngreso: value.horaIngreso ?? value.HoraIngreso ?? null,
    horaRetiro: value.horaRetiro ?? value.HoraRetiro ?? null,
    motivoRetiro: value.motivoRetiro ?? value.MotivoRetiro ?? null,
    detallesInconsistencia: value.detallesInconsistencia ?? value.DetallesInconsistencia ?? [],
  };
}

function normalizePlanilla(value, asignacionMateriaId, fecha) {
  return {
    id: `clase-${asignacionMateriaId}-${value.alumnoId}-${fecha}`,
    alumnoId: value.alumnoId ?? value.AlumnoId,
    dni: value.dni ?? value.Dni,
    nombre: value.nombre ?? value.Nombre,
    apellido: value.apellido ?? value.Apellido,
    asignacionMateriaId,
    fecha,
    estado: value.estado ?? value.Estado ?? 'Ausente',
    observacion: value.observacion ?? value.Observacion ?? '',
    inconsistencia: value.inconsistencia ?? value.Inconsistencia ?? null,
  };
}

function isRetryableStatus(status) {
  return status === 'Pendiente' || status === 'Error' || status === 'EnProceso';
}

function retryDelayMs(intentos) {
  return [5000, 15000, 30000, 60000][Math.min(intentos, 3)];
}

export function AppDataProvider({ children }: { children: any }) {
  const { user, loading } = useAuth();
  const [alumnos, setAlumnos] = useState<Alumno[]>([]);
  const [docentes, setDocentes] = useState<Docente[]>([]);
  const [materias, setMaterias] = useState<any[]>([]);
  const [asignaciones, setAsignaciones] = useState<Clase[]>([]);
  const [asistenciasDiarias, setAsistenciasDiarias] = useState<Asistencia[]>([]);
  const [asistenciasClase, setAsistenciasClase] = useState<Asistencia[]>([]);
  const [browserOnline, setBrowserOnline] = useState(() => navigator.onLine);
  const [simulatedOffline, setSimulatedOffline] = useState(false);
  const [pendingCount, setPendingCount] = useState(0);
  const [isSyncing, setIsSyncing] = useState(false);
  const [cacheLoaded, setCacheLoaded] = useState(false);
  const [toast, setToast] = useState(null);
  const syncingRef = useRef(false);
  const syncPendingRef = useRef(null);
  const isOnline = browserOnline && !simulatedOffline;
  const [conflictos, setConflictos] = useState([]);

  const showToast = useCallback((message, type = 'info') => {
    setToast({ message, type, id: Date.now() });
    window.setTimeout(() => setToast(null), 3600);
  }, []);

  const refreshPendingCount = useCallback(async () => {
    const items = await getPendingSync();
    const role = user?.rol;
    const applicable = items.filter((item) =>
      (role === 'Preceptor' && (item.entidad === 'EntradaDiaria' || item.entidad === 'Retiro'))
      || ((role === 'Docente' || role === 'Suplente') && item.entidad === 'AsistenciaClase')
      || (role === 'Admin' && (item.entidad === 'EntradaDiaria' || item.entidad === 'AsistenciaClase'))
    );
    setPendingCount(applicable.filter((item) => item.syncStatus !== 'Sincronizada').length);
    setConflictos(applicable.filter((item) => item.syncStatus === 'Conflicto'));
  }, [user]);

  useEffect(() => {
    let active = true;
    loadCache()
      .then((cache) => {
        if (!active || !cache) return;
        setAlumnos(cache.alumnos || []);
        setDocentes(cache.docentes || []);
        setMaterias(cache.materias || []);
        setAsignaciones(cache.asignaciones || []);
        setAsistenciasDiarias(cache.asistenciasDiarias || []);
        setAsistenciasClase(cache.asistenciasClase || []);
      })
      .catch((error) => {
        if (active) showToast(`No se pudo leer la caché local: ${error.message}`, 'warn');
      })
      .finally(() => {
        if (active) setCacheLoaded(true);
      });
    return () => { active = false; };
  }, [showToast]);

  useEffect(() => {
    if (!cacheLoaded) return;
    saveCache({ alumnos, docentes, materias, asignaciones, asistenciasDiarias, asistenciasClase })
      .catch((error) => showToast(`No se pudo guardar la caché local: ${error.message}`, 'warn'));
  }, [cacheLoaded, alumnos, docentes, materias, asignaciones, asistenciasDiarias, asistenciasClase, showToast]);

  useEffect(() => {
    const onOnline = () => setBrowserOnline(true);
    const onOffline = () => setBrowserOnline(false);
    window.addEventListener('online', onOnline);
    window.addEventListener('offline', onOffline);
    const timeoutId = window.setTimeout(() => {
      refreshPendingCount().catch((error) => showToast(`No se pudo leer la cola de sincronización: ${error.message}`, 'warn'));
    }, 0);
    return () => {
      window.clearTimeout(timeoutId);
      window.removeEventListener('online', onOnline);
      window.removeEventListener('offline', onOffline);
    };
  }, [refreshPendingCount, showToast]);

  useEffect(() => {
    if (loading || !cacheLoaded || !user || !isOnline) return;
    let active = true;
    const loadBackendData = async () => {
      try {
        const isAdmin = user.rol === 'Admin';
        const canLoadStudents = isAdmin || user.rol === 'Preceptor';
        const [materiasResult, alumnosResult, docentesResult, asignacionesResult] = await Promise.allSettled([
          api.getMaterias(),
          canLoadStudents ? api.getAlumnos() : Promise.resolve(null),
          isAdmin ? api.getDocentes() : Promise.resolve(null),
          (isAdmin || user.rol === 'Preceptor') ? api.getAsignaciones() : Promise.resolve(null),
        ]);
        if (!active) return;

        const loadErrors = [];
        if (materiasResult.status === 'fulfilled') {
          setMaterias(materiasResult.value.map((item) => ({ id: item.id ?? item.Id, nombre: item.nombre ?? item.Nombre })));
        } else {
          loadErrors.push(`materias: ${materiasResult.reason.message}`);
        }
        if (alumnosResult.status === 'fulfilled' && alumnosResult.value) {
          setAlumnos(alumnosResult.value.map(normalizeAlumno));
        } else if (alumnosResult.status === 'rejected') {
          loadErrors.push(`alumnos: ${alumnosResult.reason.message}`);
        }
        if (docentesResult.status === 'fulfilled' && docentesResult.value) {
          setDocentes(docentesResult.value.map((item) => ({
            ...item,
            id: item.id ?? item.Id,
            activo: item.activo ?? item.Activo ?? true,
          })));
        } else if (docentesResult.status === 'rejected') {
          loadErrors.push(`docentes: ${docentesResult.reason.message}`);
        }
        if (asignacionesResult.status === 'fulfilled' && asignacionesResult.value) {
          setAsignaciones(asignacionesResult.value.map(normalizeAsignacion));
        } else if (asignacionesResult.status === 'rejected') {
          loadErrors.push(`asignaciones: ${asignacionesResult.reason.message}`);
        }
        if (loadErrors.length) {
          showToast(`No se pudieron cargar algunos datos del backend: ${loadErrors.join('; ')}`, 'warn');
        }

        if (user.rol === 'Docente') {
          const clases = await api.getMisClases();
          const normalizedClases = clases.map(normalizeAsignacion);
          const fecha = getTodayStr();
          const planillas = await Promise.all(normalizedClases.map((clase) => api.getPlanillaClase(clase.asignacionMateriaId, fecha)));
          const rows = planillas.flatMap((planilla, index) => (planilla.filas || []).map((row) => normalizePlanilla(row, normalizedClases[index].asignacionMateriaId, fecha)));
          const alumnosPlanilla = planillas.flatMap((planilla, index) =>
            (planilla.filas || []).map((row) => ({
              ...normalizeAlumno(row),
              curso: normalizedClases[index].curso,
            }))
          );
          if (!active) return;
          setAsignaciones(normalizedClases);
          setAsistenciasClase(rows);
          setAlumnos(alumnosPlanilla.filter((item, index, list) => list.findIndex((other) => other.alumnoId === item.alumnoId) === index));
        }
      } catch (error) {
        if (active) showToast(`No se pudieron cargar los datos del backend: ${error.message}`, 'warn');
      }
    };
    loadBackendData();
    return () => { active = false; };
  }, [loading, cacheLoaded, user, isOnline, showToast]);

  const syncPending = useCallback(async () => {
    if (!user || !isOnline) return { synced: 0, failed: 0, errors: [], skipped: true };
    if (syncingRef.current) return { synced: 0, failed: 0, errors: [], skipped: true };

    syncingRef.current = true;
    setIsSyncing(true);
    let synced = 0;
    const errors = [];
    const failedOperationIds = [];

    const markFailed = async (items, error) => {
      const message = error.message || String(error);
      errors.push(message);
      failedOperationIds.push(...items.map((item) => item.operacionId));
      await Promise.all(items.map((item) => updatePendingSync(item.operacionId, {
        syncStatus: error.status === 401 || error.status === 403 ? 'Conflicto' : 'Error',
        intentos: (item.intentos || 0) + 1,
        ultimoError: message,
        nextAttemptAt: error.status === 401 || error.status === 403
          ? null
          : new Date(Date.now() + retryDelayMs(item.intentos || 0)).toISOString(),
      })));
      if (error.status !== 401 && error.status !== 403) {
        const delay = Math.min(...items.map((item) => retryDelayMs(item.intentos || 0)));
        window.setTimeout(() => {
          syncPendingRef.current?.().catch(() => undefined);
        }, delay);
      }
    };

    const processBatch = async (items, syncFunction) => {
      if (!items.length) return;
      try {
        await Promise.all(items.map((item) => updatePendingSync(item.operacionId, { syncStatus: 'EnProceso' })));
        const results = await syncFunction(items.map((item) => item.payload));
        if (!Array.isArray(results)) throw new Error('El servidor devolvió una respuesta de sincronización inválida.');

        const resultsById = new Map(results.map((result) => [String(result.operacionId || '').toLowerCase(), result]));
        for (const item of items) {
          const operationId = String(item.payload.operacionId || item.operacionId).toLowerCase();
          const result = resultsById.get(operationId);
          if (!result) {
            await markFailed([item], new Error('El servidor no informó el resultado de esta operación.'));
           } else if (result.resultado === 'aplicado' || result.resultado === 'yaaplicado') {
            await removePendingSync(item.operacionId);
            synced += 1;
           } else if (result.resultado === 'ignoradoservidormasnuevo') {
             await removePendingSync(item.operacionId);
             synced += 1;
          } else {
            const message = result.mensaje || `Operación rechazada: ${result.resultado || 'sin detalle'}.`;
            await updatePendingSync(item.operacionId, {
              syncStatus: 'Error',
              intentos: (item.intentos || 0) + 1,
              ultimoError: message,
              serverModificadoEn: result.serverModificadoEn || null,
            });
            errors.push(message);
            failedOperationIds.push(item.operacionId);
          }
        }
      } catch (error) {
        await markFailed(items, error);
      }
    };

    try {
      const now = Date.now();
      const pending = (await getPendingSync()).filter((item) =>
        isRetryableStatus(item.syncStatus)
        && (!item.nextAttemptAt || new Date(item.nextAttemptAt).getTime() <= now));
      const daily = (user.rol === 'Preceptor' || user.rol === 'Admin')
        ? pending.filter((item) => item.entidad === 'EntradaDiaria')
        : [];
      const classes = (user.rol === 'Docente' || user.rol === 'Admin' || user.rol === 'Suplente')
        ? pending.filter((item) => item.entidad === 'AsistenciaClase')
        : [];
      const withdrawals = user.rol === 'Preceptor'
        ? pending.filter((item) => item.entidad === 'Retiro')
        : [];

      await processBatch(daily, api.syncEntradasDiarias);
      await processBatch(classes, api.syncPlanillasClase);
      for (const item of withdrawals) {
        try {
          await updatePendingSync(item.operacionId, { syncStatus: 'EnProceso' });
          await api.registrarRetiro(item.payload);
          await removePendingSync(item.operacionId);
          synced += 1;
        } catch (error) {
          await markFailed([item], error);
        }
      }
    } catch (error) {
      errors.push(error.message || String(error));
    } finally {
      try {
        await refreshPendingCount();
      } catch (error) {
        errors.push(`No se pudo actualizar el contador de cambios pendientes: ${error.message}`);
      }
      syncingRef.current = false;
      setIsSyncing(false);
    }

    return { synced, failed: Math.max(failedOperationIds.length, errors.length ? 1 : 0), errors, failedOperationIds };
  }, [isOnline, refreshPendingCount, user]);

  useEffect(() => {
    syncPendingRef.current = syncPending;
    return () => { syncPendingRef.current = null; };
  }, [syncPending]);

  useEffect(() => {
    if (loading || !isOnline || !user || !cacheLoaded) return;
    const timeoutId = window.setTimeout(() => {
      syncPending().catch((error) => showToast(`No se pudo iniciar la sincronización: ${error.message}`, 'warn'));
    }, 0);
    return () => window.clearTimeout(timeoutId);
  }, [loading, isOnline, user, cacheLoaded, showToast, syncPending]);

  const cargarEntradasCurso = useCallback(async (curso, fecha) => {
    if (!user || !isOnline) return;
    const response = await api.getEntradasCurso(curso, fecha);
    const courseStudentIds = new Set(alumnos.filter((alumno) => alumno.curso === curso).map((alumno) => alumno.alumnoId));
    const rows = response
      .map((item) => normalizeEntradaCurso(item, fecha))
      .filter((item) => courseStudentIds.has(item.alumnoId) && (item.estado || item.horaRetiro));

    const inconsistencyRows = response.flatMap((item) => {
      const normalized = normalizeEntradaCurso(item, fecha);
      const alumno = alumnos.find((candidate) => candidate.alumnoId === normalized.alumnoId);
      const detalles = normalized.detallesInconsistencia?.length
        ? normalized.detallesInconsistencia
        : (item.inconsistencias ?? item.Inconsistencias ?? []).map((mensaje) => ({
            asignacionMateriaId: asignaciones.find((asig) => asig.curso === curso)?.asignacionMateriaId,
            materiaNombre: asignaciones.find((asig) => asig.curso === curso)?.materiaNombre,
            mensaje,
          }));
      return detalles.map((detalle) => {
        const asignacionId = detalle.asignacionMateriaId ?? detalle.AsignacionMateriaId;
        const materiaNombre = detalle.materiaNombre ?? detalle.MateriaNombre;
        const mensaje = detalle.mensaje ?? detalle.Mensaje;
        return {
          ...normalizePlanilla({
            alumnoId: normalized.alumnoId,
            dni: alumno?.dni,
            nombre: alumno?.nombre,
            apellido: alumno?.apellido,
            estado: 'Ausente',
            inconsistencia: mensaje,
          }, asignacionId || 0, fecha),
          materiaNombre,
        };
      });
    });

    setAsistenciasDiarias((previous) => [
      ...previous.filter((item) => item.fecha !== fecha || !courseStudentIds.has(item.alumnoId)),
      ...rows,
    ]);
    setAsistenciasClase((previous) => [
      ...previous.filter((item) => item.fecha !== fecha),
      ...inconsistencyRows,
    ]);
  }, [alumnos, asignaciones, isOnline, user]);

  const saveOperation = async (entidad, payload, claveUnica) => {
    const operacionId = payload.operacionId || newOperationId();
    const operationPayload = payload.operacionId ? payload : { ...payload, operacionId };
    await addPendingSync({ operacionId, entidad, claveUnica, payload: operationPayload, updatedAtUtc: operationPayload.updatedAtUtc || nowUtc() });
    await refreshPendingCount();
    return operacionId;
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
    const operationId = await saveOperation('EntradaDiaria', payload, `${alumnoId}-${fecha}`);
    if (isOnline && user) {
      const result = await syncPending();
      if (result.failedOperationIds?.includes(operationId)) return { ok: false, error: result.errors[0] || 'La asistencia quedó pendiente de sincronización.' };
    }
    return { ok: true, estadoFinal: estado };
  };

  const registrarRetiro = async ({ alumnoId, fecha, horaRetiro, motivo }) => {
    if (user?.rol !== 'Preceptor') {
      return { ok: false, error: 'Solo el rol Preceptor puede registrar retiros.' };
    }
    const payload = {
      operacionId: newOperationId(),
      alumnoId,
      fecha,
      horaRetiro: horaRetiro || new Date().toTimeString().slice(0, 8),
      motivo: motivo.trim(),
    };
    setAsistenciasDiarias((previous) => {
      const existente = previous.find((item) => item.alumnoId === alumnoId && item.fecha === fecha);
      const registro = {
        ...(existente || { alumnoId, fecha, estado: 'Pendiente' }),
        horaRetiro: payload.horaRetiro,
        motivoRetiro: payload.motivo,
      };
      return [...previous.filter((item) => !(item.alumnoId === alumnoId && item.fecha === fecha)), registro];
    });
    const operationId = await saveOperation('Retiro', payload, `${alumnoId}-${fecha}-retiro`);
    if (isOnline && user) {
      const result = await syncPending();
      if (result.failedOperationIds?.includes(operationId)) return { ok: false, error: result.errors[0] || 'El retiro quedó pendiente de sincronización.' };
    }
    return { ok: true };
  };

  const marcarCursoPresente = async (curso, fecha, observacion = '') => {
    const response = isOnline && user ? await api.marcarPresentes({ curso, fecha, observacion: observacion.trim() || null }) : null;
    if (response) {
      await cargarEntradasCurso(curso, fecha);
      return { ok: true };
    }
    const courseStudents = alumnos.filter((item) => item.curso === curso && item.activo);
    for (const student of courseStudents) await registrarEntrada({ alumnoId: student.alumnoId, fecha, estado: 'Presente', observacion });
    return { ok: true };  };

  const registrarAsistenciaAula = async ({ alumnoId, asignacionMateriaId, fecha, estado, observacion = '' }) => {
    if (!['Presente', 'Ausente'].includes(estado)) return { ok: false, error: 'El aula solo admite Presente o Ausente.' };
    const payload = { operacionId: newOperationId(), alumnoId, asignacionMateriaId, fecha, estado, observacion: observacion.trim() || null, updatedAtUtc: nowUtc() };
    setAsistenciasClase((previous) => [...previous.filter((item) => !(item.alumnoId === alumnoId && item.asignacionMateriaId === asignacionMateriaId && item.fecha === fecha)), normalizePlanilla(payload, asignacionMateriaId, fecha)]);
    const operationId = await saveOperation('AsistenciaClase', payload, `${alumnoId}-${asignacionMateriaId}-${fecha}`);
    if (isOnline && user) {
      const result = await syncPending();
      if (result.failedOperationIds?.includes(operationId)) return { ok: false, error: result.errors[0] || 'La asistencia quedó pendiente de sincronización.' };
    }
    return { ok: true, estadoFinal: estado };
  };

  const guardarAlumno = async (form) => {
    const dto = { dni: Number(form.dni), nombre: form.nombre, apellido: form.apellido, fechaNacimiento: form.fechaNacimiento, curso: Number(form.curso) };
    const response = form.alumnoId ? await api.updateAlumno(form.alumnoId, dto) : await api.createAlumno(dto);
    const item = normalizeAlumno(response);
    setAlumnos((previous) => form.alumnoId ? previous.map((value) => value.alumnoId === item.alumnoId ? item : value) : [...previous, item]);
  };

  const darDeBajaAlumno = async (alumnoId) => { await api.deleteAlumno(alumnoId); setAlumnos((previous) => previous.filter((item) => item.alumnoId !== alumnoId)); };
  const agregarDocente = async (dto) => {
    const response = await api.createDocente(dto);
    const docente = { ...response, id: response.id ?? response.Id, activo: true };
    setDocentes((previous) => [...previous, docente]);
  };
  const actualizarDocente = async (id, dto) => {
    const response = await api.updateDocente(id, dto);
    const docente = { ...response, id: response.id ?? response.Id ?? id, activo: true };
    setDocentes((previous) => previous.map((item) => item.id === id ? docente : item));
  };
  const darDeBajaDocente = async (id) => { await api.deleteDocente(id); setDocentes((previous) => previous.filter((item) => item.id !== id)); };
  const agregarAsignacion = async (dto) => { const response = await api.createAsignacion(dto); setAsignaciones((previous) => [...previous, normalizeAsignacion(response)]); return { ok: true }; };
  const resolverInconsistencia = async (inconsistencia, estado, observacion) => {
    if (!inconsistencia) return;
    if (estado === 'Retirado') {
      const result = await registrarRetiro({
        alumnoId: inconsistencia.alumnoId,
        fecha: inconsistencia.fecha,
        horaRetiro: new Date().toTimeString().slice(0, 8),
        motivo: observacion,
      });
      if (!result.ok) {
        showToast(result.error, 'warn');
        return;
      }
    } else {
      const result = await registrarEntrada({
        alumnoId: inconsistencia.alumnoId,
        fecha: inconsistencia.fecha,
        estado,
        observacion,
      });
      if (!result.ok) {
        showToast(result.error, 'warn');
        return;
      }
    }
    setAsistenciasClase((previous) => previous.filter((item) => item.id !== inconsistencia.id));
    showToast('Inconsistencia resuelta y registrada.');
  };

  const descartarConflicto = async (operacionId) => {
    await removePendingSync(operacionId);
    await refreshPendingCount();
  };

  const inconsistencias = useMemo(() => asistenciasClase.filter((item) => item.inconsistencia), [asistenciasClase]);

  return (
    <AppDataContext.Provider value={{
      alumnos, docentes, materias, asignaciones, asistenciasDiarias, asistenciasClase, inconsistencias,
      isOnline, simulatedOffline, setSimulatedOffline, pendingCount, isSyncing, syncPending, conflictos,
      cargarEntradasCurso, registrarEntrada, registrarRetiro, marcarCursoPresente,
      registrarAsistenciaAula, resolverInconsistencia, guardarAlumno, darDeBajaAlumno,
      agregarDocente, actualizarDocente, darDeBajaDocente, agregarAsignacion, descartarConflicto, toast, showToast,
    }}>
      {children}
    </AppDataContext.Provider>
  );
}

export function useAppData(): any { return useContext(AppDataContext); }
