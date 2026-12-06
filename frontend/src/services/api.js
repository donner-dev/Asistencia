const API_BASE = import.meta.env.VITE_API_URL || 'http://localhost:5000';

async function request(path, options = {}, token = null) {
  const headers = {
    'Content-Type': 'application/json',
    ...(options.headers || {}),
  };

  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }

  const response = await fetch(`${API_BASE}${path}`, {
    ...options,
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
    const msg =
      (data && (data.message || data.Message || data.title)) ||
      `Error ${response.status} al comunicarse con el servidor.`;
    throw new Error(msg);
  }

  return data;
}

export const api = {
  baseUrl: API_BASE,

  login: (email, password) =>
    request('/api/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    }),

  getAlumnos: (token, curso = null) =>
    request(curso ? `/api/alumnos?curso=${curso}` : '/api/alumnos', {}, token),

  createAlumno: (token, dto) =>
    request('/api/alumnos', { method: 'POST', body: JSON.stringify(dto) }, token),

  updateAlumno: (token, id, dto) =>
    request(`/api/alumnos/${id}`, { method: 'PUT', body: JSON.stringify(dto) }, token),

  deleteAlumno: (token, id) =>
    request(`/api/alumnos/${id}`, { method: 'DELETE' }, token),

  getMaterias: (token) => request('/api/materias', {}, token),

  registrarEntradaDiaria: (token, dto) =>
    request('/api/asistencia/entrada-diaria', { method: 'POST', body: JSON.stringify(dto) }, token),

  registrarAsistenciaClase: (token, dto) =>
    request('/api/asistencia/clase', { method: 'POST', body: JSON.stringify(dto) }, token),
};
