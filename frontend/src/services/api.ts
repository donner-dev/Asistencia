import type { Usuario } from '../types';

const API_BASE = import.meta.env.VITE_API_URL ?? 'http://localhost:5000';
let onUnauthorized: (() => void) | null = null;

type ApiError = Error & { status?: number; errors?: Record<string, string | string[]> };

export function setOnUnauthorized(callback: (() => void) | null) {
  onUnauthorized = callback;
}

function normalizeProfile(profile: any): Usuario {
  return {
    usuarioId: profile.usuarioId ?? profile.UsuarioId,
    nombre: profile.nombre ?? profile.Nombre,
    apellido: profile.apellido ?? profile.Apellido,
    email: profile.email ?? profile.Email,
    rol: profile.rol ?? profile.Rol,
    isDemo: false,
  };
}

async function request(path: string, options: any = {}) {
  const headers = {
    'Content-Type': 'application/json',
    ...(options.headers || {}),
  };

  const response = await fetch(`${API_BASE}${path}`, {
    ...options,
    credentials: 'include',
    headers,
  });
  const text = await response.text();
  let data = null;
  try {
    data = text ? JSON.parse(text) : null;
  } catch {
    data = text;
  }

  if (!response.ok) {
    if (response.status === 401 && !/^\/api\/auth\/(login|register|logout)$/.test(path)) {
      onUnauthorized?.();
    }
    const message = data && (data.message || data.Message || data.title);
    const error = new Error(message || `Error ${response.status} al comunicarse con el servidor.`) as ApiError;
    error.status = response.status;
    const responseErrors = data && (data.errors || data.Errors);
    error.errors = responseErrors && typeof responseErrors === 'object' && !Array.isArray(responseErrors)
      ? responseErrors
      : {};
    throw error;
  }
  return data;
}

const post = (path, body) => request(path, { method: 'POST', body: JSON.stringify(body) });
const put = (path, body) => request(path, { method: 'PUT', body: JSON.stringify(body) });

export const api = {
  baseUrl: API_BASE,
  login: async (email, password) => normalizeProfile(await post('/api/auth/login', { email, password })),
  register: (profile) => post('/api/auth/register', profile),
  getMe: async () => normalizeProfile(await request('/api/auth/me')),
  logout: () => post('/api/auth/logout', {}),
  getAlumnos: (curso = null) => request(curso ? `/api/alumnos?curso=${curso}` : '/api/alumnos'),
  getAlumno: (id) => request(`/api/alumnos/${id}`),
  getMaterias: () => request('/api/materias'),
  getDocentes: () => request('/api/docentes'),
  getAsignaciones: (curso = null) => request(curso ? `/api/asignaciones?curso=${curso}` : '/api/asignaciones'),
  getMisClases: () => request('/api/asistencia/mis-clases'),
  getEntradasCurso: (curso, fecha) => request(`/api/asistencia/entradas-curso?curso=${curso}&fecha=${fecha}`),
  getPlanillaClase: (asignacionMateriaId, fecha) => request(`/api/asistencia/planilla-clase/${asignacionMateriaId}?fecha=${fecha}`),
  registrarEntradaDiaria: (dto) => post('/api/asistencia/entrada-diaria', dto),
  registrarAsistenciaClase: (dto) => post('/api/asistencia/clase', dto),
  registrarRetiro: (dto) => post('/api/asistencia/retiro', dto),
  resolverInconsistencia: (asistenciaClaseId, dto) => post(`/api/asistencia/inconsistencias/${asistenciaClaseId}/resolver`, dto),
  eliminarInconsistencia: (asistenciaClaseId, dto) => post(`/api/asistencia/inconsistencias/${asistenciaClaseId}/eliminar`, dto),
  marcarPresentes: (dto) => post('/api/asistencia/marcar-presentes', dto),
  guardarPlanillaClase: (dto) => put('/api/asistencia/planilla-clase', dto),
  syncEntradasDiarias: (operaciones) => post('/api/asistencia/sync/entradas-diarias', operaciones),
  syncPlanillasClase: (operaciones) => post('/api/asistencia/sync/planillas-clase', operaciones),
  getReporteResumen: (desde, hasta, legacyHasta) => {
    const desdeFinal = legacyHasta === undefined ? desde : hasta;
    const hastaFinal = legacyHasta === undefined ? hasta : legacyHasta;
    return request(`/api/reportes/resumen?desde=${desdeFinal || ''}&hasta=${hastaFinal || ''}`);
  },
  createAlumno: (dto) => post('/api/alumnos', dto),
  updateAlumno: (id, dto) => put(`/api/alumnos/${id}`, dto),
  deleteAlumno: (id) => request(`/api/alumnos/${id}`, { method: 'DELETE' }),
  createDocente: (dto) => post('/api/docentes', dto),
  updateDocente: (id, dto) => put(`/api/docentes/${id}`, dto),
  deleteDocente: (id) => request(`/api/docentes/${id}`, { method: 'DELETE' }),
  createAsignacion: (dto) => post('/api/asignaciones', dto),
  deleteAsignacion: (id) => request(`/api/asignaciones/${id}`, { method: 'DELETE' }),
};
