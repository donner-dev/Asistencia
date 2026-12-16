const API_BASE = import.meta.env.VITE_API_URL || 'http://localhost:5000';

async function request(path, options = {}, token = null) {
  const headers = {
    'Content-Type': 'application/json',
    ...(options.headers || {}),
  };

  if (token) headers.Authorization = `Bearer ${token}`;

  const response = await fetch(`${API_BASE}${path}`, { ...options, headers });
  const text = await response.text();
  let data = null;
  try {
    data = text ? JSON.parse(text) : null;
  } catch {
    data = text;
  }

  if (!response.ok) {
    const message = data && (data.message || data.Message || data.title);
    const error = new Error(message || `Error ${response.status} al comunicarse con el servidor.`);
    error.status = response.status;
    throw error;
  }
  return data;
}

const post = (path, body, token) => request(path, { method: 'POST', body: JSON.stringify(body) }, token);
const put = (path, body, token) => request(path, { method: 'PUT', body: JSON.stringify(body) }, token);

export const api = {
  baseUrl: API_BASE,
  login: (email, password) => post('/api/auth/login', { email, password }),
  getPerfil: (token) => request('/api/auth/perfil', {}, token),
  getAlumnos: (token, curso = null) => request(curso ? `/api/alumnos?curso=${curso}` : '/api/alumnos', {}, token),
  getMaterias: (token) => request('/api/materias', {}, token),
  getDocentes: (token) => request('/api/docentes', {}, token),
  getAsignaciones: (token, curso = null) => request(curso ? `/api/asignaciones?curso=${curso}` : '/api/asignaciones', {}, token),
  getMisClases: (token) => request('/api/asistencia/mis-clases', {}, token),
  getEntradasCurso: (token, curso, fecha) => request(`/api/asistencia/entradas-curso?curso=${curso}&fecha=${fecha}`, {}, token),
  getPlanillaClase: (token, asignacionMateriaId, fecha) => request(`/api/asistencia/planilla-clase/${asignacionMateriaId}?fecha=${fecha}`, {}, token),
  registrarEntradaDiaria: (token, dto) => post('/api/asistencia/entrada-diaria', dto, token),
  registrarAsistenciaClase: (token, dto) => post('/api/asistencia/clase', dto, token),
  registrarRetiro: (token, dto) => post('/api/asistencia/retiro', dto, token),
  marcarPresentes: (token, dto) => post('/api/asistencia/marcar-presentes', dto, token),
  guardarPlanillaClase: (token, dto) => put('/api/asistencia/planilla-clase', dto, token),
  syncEntradasDiarias: (token, operaciones) => post('/api/asistencia/sync/entradas-diarias', operaciones, token),
  syncPlanillasClase: (token, operaciones) => post('/api/asistencia/sync/planillas-clase', operaciones, token),
  getReporteResumen: (token, desde, hasta) => request(`/api/reportes/resumen?desde=${desde || ''}&hasta=${hasta || ''}`, {}, token),
  createAlumno: (token, dto) => post('/api/alumnos', dto, token),
  updateAlumno: (token, id, dto) => put(`/api/alumnos/${id}`, dto, token),
  deleteAlumno: (token, id) => request(`/api/alumnos/${id}`, { method: 'DELETE' }, token),
  createDocente: (token, dto) => post('/api/docentes', dto, token),
  updateDocente: (token, id, dto) => put(`/api/docentes/${id}`, dto, token),
  deleteDocente: (token, id) => request(`/api/docentes/${id}`, { method: 'DELETE' }, token),
  createAsignacion: (token, dto) => post('/api/asignaciones', dto, token),
  deleteAsignacion: (token, id) => request(`/api/asignaciones/${id}`, { method: 'DELETE' }, token),
};
