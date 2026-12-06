import { createContext, useContext, useEffect, useMemo, useState } from 'react';
import {
  INITIAL_ALUMNOS,
  INITIAL_ASIGNACIONES,
  INITIAL_DOCENTES,
  INITIAL_MATERIAS,
  buildInitialAsistencias,
  buildInitialAsistenciasClase,
  getTodayStr,
} from '../data/mockData';
import { api } from '../services/api';
import { addPendingSync, getPendingSync, removePendingSync } from '../services/offlineDb';
import { useAuth } from './AuthContext';

const AppDataContext = createContext(null);
const CACHE_KEY = 'lapalmira_local_data_v1';

export function AppDataProvider({ children }) {
  const { user } = useAuth();

  const [alumnos, setAlumnos] = useState(() => {
    try {
      const cached = localStorage.getItem(CACHE_KEY);
      return cached ? JSON.parse(cached).alumnos || INITIAL_ALUMNOS : INITIAL_ALUMNOS;
    } catch {
      return INITIAL_ALUMNOS;
    }
  });

  const [docentes, setDocentes] = useState(() => {
    try {
      const cached = localStorage.getItem(CACHE_KEY);
      return cached ? JSON.parse(cached).docentes || INITIAL_DOCENTES : INITIAL_DOCENTES;
    } catch {
      return INITIAL_DOCENTES;
    }
  });

  const [materias, setMaterias] = useState(INITIAL_MATERIAS);

  const [asignaciones, setAsignaciones] = useState(() => {
    try {
      const cached = localStorage.getItem(CACHE_KEY);
      return cached ? JSON.parse(cached).asignaciones || INITIAL_ASIGNACIONES : INITIAL_ASIGNACIONES;
    } catch {
      return INITIAL_ASIGNACIONES;
    }
  });

  const [asistenciasDiarias, setAsistenciasDiarias] = useState(() => {
    try {
      const cached = localStorage.getItem(CACHE_KEY);
      return cached
        ? JSON.parse(cached).asistenciasDiarias || buildInitialAsistencias()
        : buildInitialAsistencias();
    } catch {
      return buildInitialAsistencias();
    }
  });

  const [asistenciasClase, setAsistenciasClase] = useState(() => {
    try {
      const cached = localStorage.getItem(CACHE_KEY);
      return cached
        ? JSON.parse(cached).asistenciasClase || buildInitialAsistenciasClase()
        : buildInitialAsistenciasClase();
    } catch {
      return buildInitialAsistenciasClase();
    }
  });

  const [browserOnline, setBrowserOnline] = useState(navigator.onLine);
  const [simulatedOffline, setSimulatedOffline] = useState(false);
  const isOnline = browserOnline && !simulatedOffline;

  const [pendingCount, setPendingCount] = useState(0);
  const [toast, setToast] = useState(null);

  const showToast = (message, type = 'info') => {
    setToast({ message, type, id: Date.now() });
    setTimeout(() => {
      setToast((prev) => (prev && Date.now() - prev.id >= 3400 ? null : prev));
    }, 3600);
  };

  // Persistir en localStorage para que no se pierda nada al recargar
  useEffect(() => {
    try {
      localStorage.setItem(
        CACHE_KEY,
        JSON.stringify({
          alumnos,
          docentes,
          asignaciones,
          asistenciasDiarias,
          asistenciasClase,
        })
      );
    } catch {
      // Ignorar errores de cuota
    }
  }, [alumnos, docentes, asignaciones, asistenciasDiarias, asistenciasClase]);

  const refreshPendingCount = async () => {
    try {
      const items = await getPendingSync();
      setPendingCount(items.length);
    } catch {
      setPendingCount(0);
    }
  };

  useEffect(() => {
    refreshPendingCount();
    const onOnline = () => setBrowserOnline(true);
    const onOffline = () => setBrowserOnline(false);
    window.addEventListener('online', onOnline);
    window.addEventListener('offline', onOffline);
    return () => {
      window.removeEventListener('online', onOnline);
      window.removeEventListener('offline', onOffline);
    };
  }, []);

  // Si está conectado con backend real, traer alumnos y materias reales
  useEffect(() => {
    if (!user || user.isDemo || !isOnline) return;
    api
      .getAlumnos(user.token)
      .then((lista) => {
        if (Array.isArray(lista) && lista.length > 0) {
          setAlumnos(
            lista.map((a) => ({
              ...a,
              modalidadTraslado: a.modalidadTraslado || 'Caminando',
              activo: a.activo ?? true,
            }))
          );
        }
      })
      .catch(() => {
        // Si el backend no responde, mantenemos caché local
      });

    api
      .getMaterias(user.token)
      .then((lista) => {
        if (Array.isArray(lista) && lista.length > 0) {
          setMaterias(lista);
        }
      })
      .catch(() => {});
  }, [user, isOnline]);

  // Sincronización automática cuando vuelve la conexión
  const syncPending = async () => {
    const items = await getPendingSync();
    if (items.length === 0) {
      showToast('Todo está sincronizado.');
      return;
    }

    if (!isOnline) {
      showToast('Seguís sin conexión. Los datos siguen seguros localmente.', 'warn');
      return;
    }

    if (!user || user.isDemo) {
      // En modo demo simulamos la sincronización exitosa
      for (const item of items) {
        await removePendingSync(item.localId);
      }
      await refreshPendingCount();
      showToast(`✅ ${items.length} registro(s) sincronizado(s) correctamente.`);
      return;
    }

    let synced = 0;
    for (const item of items) {
      try {
        if (item.tipo === 'entrada-diaria') {
          await api.registrarEntradaDiaria(user.token, item.payload);
        } else if (item.tipo === 'clase') {
          await api.registrarAsistenciaClase(user.token, item.payload);
        }
        await removePendingSync(item.localId);
        synced++;
      } catch {
        // Si falla un envío, se conserva en IndexedDB para el próximo intento
      }
    }
    await refreshPendingCount();
    if (synced > 0) {
      showToast(`✅ ${synced} registro(s) enviado(s) al servidor.`);
    } else {
      showToast('No se pudo conectar con el servidor. Se reintentará luego.', 'warn');
    }
  };

  useEffect(() => {
    if (isOnline && pendingCount > 0) {
      syncPending();
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [isOnline]);

  // Registrar entrada diaria (Capa 1 - Preceptor/Admin)
  const registrarEntrada = async ({ alumnoId, fecha, estado, observacion = '' }) => {
    const alumno = alumnos.find((a) => a.alumnoId === alumnoId);
    if (!alumno) return { ok: false, error: 'Alumno no encontrado.' };

    const hoy = getTodayStr();
    const esRetroactiva = fecha < hoy;
    if (esRetroactiva && !observacion.trim()) {
      return {
        ok: false,
        error: 'Para fechas anteriores debés escribir una observación (ej: Corte de luz).',
      };
    }

    if (estado === 'Retirado' && !observacion.trim()) {
      return { ok: false, error: 'Debés indicar el motivo del retiro.' };
    }

    // Regla de Combi: tardanza se vuelve TardanzaJustificada automáticamente
    let estadoFinal = estado;
    if (alumno.modalidadTraslado === 'Combi' && estado === 'Tardanza') {
      estadoFinal = 'TardanzaJustificada';
    }

    const ahora = new Date();
    const hora = ahora.toTimeString().slice(0, 5);
    const creadoEn = ahora.toLocaleString('es-AR', {
      dateStyle: 'short',
      timeStyle: 'short',
    });
    const cargadoPor = user ? `${user.nombre} ${user.apellido} (${user.rol})` : 'Preceptor';

    const nuevo = {
      id: `${alumnoId}-${fecha}`,
      alumnoId,
      fecha,
      anioLectivo: Number(fecha.slice(0, 4)),
      estado: estadoFinal,
      hora,
      horaIngreso: estadoFinal === 'Tardanza' || estadoFinal === 'TardanzaJustificada' ? hora : null,
      horaRetiro: estadoFinal === 'Retirado' ? hora : null,
      motivoRetiro: estadoFinal === 'Retirado' ? observacion.trim() : null,
      observacion: observacion.trim(),
      cargadoPor,
      creadoEn,
      esRetroactiva,
    };

    setAsistenciasDiarias((prev) => {
      const filtrado = prev.filter((r) => !(r.alumnoId === alumnoId && r.fecha === fecha));
      return [...filtrado, nuevo];
    });

    const payload = {
      alumnoId,
      asignacionMateriaId: 0,
      fecha,
      anioLectivo: Number(fecha.slice(0, 4)),
      estado: estadoFinal,
      observacion: observacion.trim() || null,
    };

    if (!isOnline || !user || user.isDemo) {
      await addPendingSync({ tipo: 'entrada-diaria', payload });
      await refreshPendingCount();
      if (!isOnline) {
        showToast('💾 Guardado localmente (sin conexión)');
      }
      return { ok: true, estadoFinal };
    }

    try {
      await api.registrarEntradaDiaria(user.token, payload);
      return { ok: true, estadoFinal };
    } catch {
      await addPendingSync({ tipo: 'entrada-diaria', payload });
      await refreshPendingCount();
      showToast('💾 Guardado localmente. Se sincronizará cuando el servidor responda.');
      return { ok: true, estadoFinal };
    }
  };

  // Marcar todo un curso Presente de un clic
  const marcarCursoPresente = async (cursoId, fecha, observacion = '') => {
    const activos = alumnos.filter((a) => a.activo && a.curso === cursoId);
    const hoy = getTodayStr();
    if (fecha < hoy && !observacion.trim()) {
      return {
        ok: false,
        error: 'Para carga retroactiva debés ingresar una observación antes de guardar.',
      };
    }

    for (const al of activos) {
      await registrarEntrada({
        alumnoId: al.alumnoId,
        fecha,
        estado: 'Presente',
        observacion,
      });
    }
    showToast(`✅ ${activos.length} alumnos de ${cursoId}° Año marcados como Presentes.`);
    return { ok: true };
  };

  // Registrar asistencia en aula (Capa 2 - Docente/Suplente)
  const registrarAsistenciaAula = async ({
    alumnoId,
    asignacionMateriaId,
    fecha,
    estado,
    observacion = '',
  }) => {
    const alumno = alumnos.find((a) => a.alumnoId === alumnoId);
    if (!alumno) return { ok: false, error: 'Alumno no encontrado.' };

    if (estado === 'Retirado' && !observacion.trim()) {
      return { ok: false, error: 'Debés escribir el motivo del retiro.' };
    }

    let estadoFinal = estado;
    if (alumno.modalidadTraslado === 'Combi' && estado === 'Tardanza') {
      estadoFinal = 'TardanzaJustificada';
    }

    const cargadoPor = user ? `${user.nombre} ${user.apellido} (${user.rol})` : 'Docente';

    const nuevo = {
      id: `clase-${asignacionMateriaId}-${alumnoId}-${fecha}`,
      alumnoId,
      asignacionMateriaId,
      fecha,
      estado: estadoFinal,
      observacion: observacion.trim(),
      cargadoPor,
      resuelta: false,
    };

    setAsistenciasClase((prev) => {
      const filtrado = prev.filter(
        (r) =>
          !(
            r.alumnoId === alumnoId &&
            r.asignacionMateriaId === asignacionMateriaId &&
            r.fecha === fecha
          )
      );
      return [...filtrado, nuevo];
    });

    const payload = {
      alumnoId,
      asignacionMateriaId,
      fecha,
      anioLectivo: Number(fecha.slice(0, 4)),
      estado: estadoFinal,
      observacion: observacion.trim() || null,
    };

    if (!isOnline || !user || user.isDemo) {
      await addPendingSync({ tipo: 'clase', payload });
      await refreshPendingCount();
      if (!isOnline) {
        showToast('💾 Guardado localmente (sin conexión)');
      }
      return { ok: true, estadoFinal };
    }

    try {
      await api.registrarAsistenciaClase(user.token, payload);
      return { ok: true, estadoFinal };
    } catch {
      await addPendingSync({ tipo: 'clase', payload });
      await refreshPendingCount();
      showToast('💾 Guardado localmente. Se sincronizará luego.');
      return { ok: true, estadoFinal };
    }
  };

  // Inconsistencias: entró al colegio (Presente / TardanzaJustificada) pero figura Ausente en clase
  const inconsistencias = useMemo(() => {
    return asistenciasClase
      .filter((c) => c.estado === 'Ausente' && !c.resuelta)
      .map((c) => {
        const entrada = asistenciasDiarias.find(
          (d) => d.alumnoId === c.alumnoId && d.fecha === c.fecha
        );
        if (!entrada || !['Presente', 'Tardanza', 'TardanzaJustificada'].includes(entrada.estado)) {
          return null;
        }
        const alumno = alumnos.find((a) => a.alumnoId === c.alumnoId);
        const asig = asignaciones.find((a) => a.id === c.asignacionMateriaId);
        const mat = asig ? materias.find((m) => m.id === asig.materiaId) : null;
        return {
          ...c,
          alumno,
          materiaNombre: mat ? mat.nombre : 'Materia',
          horaEntrada: entrada.hora,
        };
      })
      .filter(Boolean);
  }, [asistenciasClase, asistenciasDiarias, alumnos, asignaciones, materias]);

  const resolverInconsistencia = (id, nuevoEstado, observacion) => {
    const item = asistenciasClase.find((c) => c.id === id);
    if (!item) return;

    setAsistenciasClase((prev) =>
      prev.map((c) =>
        c.id === id
          ? { ...c, estado: nuevoEstado, observacion: observacion || c.observacion, resuelta: true }
          : c
      )
    );

    if (nuevoEstado === 'Retirado' || nuevoEstado === 'AusenteJustificado') {
      setAsistenciasDiarias((prev) =>
        prev.map((d) =>
          d.alumnoId === item.alumnoId && d.fecha === item.fecha
            ? { ...d, estado: nuevoEstado, observacion: observacion || d.observacion }
            : d
        )
      );
    }

    showToast('✅ Inconsistencia resuelta.');
  };

  // CRUD Alumnos
  const guardarAlumno = async (form) => {
    if (form.alumnoId) {
      setAlumnos((prev) =>
        prev.map((a) => (a.alumnoId === form.alumnoId ? { ...a, ...form } : a))
      );
      if (user && !user.isDemo && isOnline) {
        try {
          await api.updateAlumno(user.token, form.alumnoId, form);
        } catch {
          // Mantiene cambio local
        }
      }
      showToast('✅ Datos del alumno actualizados.');
    } else {
      const nuevoId = Math.max(0, ...alumnos.map((a) => a.alumnoId)) + 1;
      const nuevo = { ...form, alumnoId: nuevoId, activo: true };
      setAlumnos((prev) => [...prev, nuevo]);
      if (user && !user.isDemo && isOnline) {
        try {
          await api.createAlumno(user.token, form);
        } catch {
          // Mantiene cambio local
        }
      }
      showToast('✅ Alumno agregado.');
    }
  };

  const darDeBajaAlumno = async (alumnoId) => {
    setAlumnos((prev) =>
      prev.map((a) => (a.alumnoId === alumnoId ? { ...a, activo: false } : a))
    );
    if (user && !user.isDemo && isOnline) {
      try {
        await api.deleteAlumno(user.token, alumnoId);
      } catch {
        // Mantiene cambio local
      }
    }
    showToast('Alumno dado de baja (su historial se conserva).');
  };

  // CRUD Docentes & Asignaciones
  const agregarDocente = (doc) => {
    const id = Math.max(0, ...docentes.map((d) => d.id)) + 1;
    setDocentes((prev) => [...prev, { ...doc, id, usuarioId: id + 10, activo: true }]);
    showToast('✅ Docente registrado.');
  };

  const darDeBajaDocente = (id) => {
    setDocentes((prev) => prev.map((d) => (d.id === id ? { ...d, activo: false } : d)));
    showToast('Docente dado de baja.');
  };

  const agregarAsignacion = (asig) => {
    const existe = asignaciones.some(
      (a) =>
        a.cursoId === asig.cursoId &&
        a.materiaId === asig.materiaId &&
        a.docenteId === asig.docenteId
    );
    if (existe) {
      return { ok: false, error: 'Esa asignación de curso, materia y docente ya existe.' };
    }
    const id = Math.max(0, ...asignaciones.map((a) => a.id)) + 1;
    setAsignaciones((prev) => [...prev, { ...asig, id }]);
    showToast('✅ Materia asignada al docente.');
    return { ok: true };
  };

  // Escenario B (PDF p.25): Marcar clase sin docente o asignar suplente temporal
  const marcarClaseSinDocente = async (asignacionMateriaId, fecha, observacion = 'Docente ausente') => {
    const asig = asignaciones.find((a) => a.id === asignacionMateriaId);
    if (!asig) return;
    const delCurso = alumnos.filter((a) => a.activo && a.curso === asig.cursoId);
    for (const al of delCurso) {
      await registrarAsistenciaAula({
        alumnoId: al.alumnoId,
        asignacionMateriaId,
        fecha,
        estado: 'ClaseSinDocente',
        observacion,
      });
    }
    showToast(`Clase marcada como "Sin Docente" (${delCurso.length} alumnos).`);
  };

  const asignarSuplenteTemporal = (asignacionId, suplenteNombre) => {
    setAsignaciones((prev) =>
      prev.map((a) => (a.id === asignacionId ? { ...a, suplenteTemporal: suplenteNombre } : a))
    );
    showToast(`✅ Suplente "${suplenteNombre}" asignado para cubrir la clase.`);
  };

  return (
    <AppDataContext.Provider
      value={{
        alumnos,
        docentes,
        materias,
        asignaciones,
        asistenciasDiarias,
        asistenciasClase,
        inconsistencias,
        isOnline,
        simulatedOffline,
        setSimulatedOffline,
        pendingCount,
        syncPending,
        registrarEntrada,
        marcarCursoPresente,
        registrarAsistenciaAula,
        resolverInconsistencia,
        guardarAlumno,
        darDeBajaAlumno,
        agregarDocente,
        darDeBajaDocente,
        agregarAsignacion,
        marcarClaseSinDocente,
        asignarSuplenteTemporal,
        toast,
        showToast,
      }}
    >
      {children}
    </AppDataContext.Provider>
  );
}

export function useAppData() {
  return useContext(AppDataContext);
}
