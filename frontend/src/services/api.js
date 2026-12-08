const API_BASE = import.meta.env.VITE_API_URL || 'http://localhost:5000';

// Mapeo exacto al enum EstadoAsistencia del backend (.NET)
const ESTADO_TO_INT = {
  Presente: 0,
  Ausente: 1,
  Tardanza: 2,
  TardanzaJustificada: 3,
  AusenteJustificado: 4,
  Retirado: 5,
  ClaseSinDocente: 6,
};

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

  getPerfil: (token) => request('/api/auth/perfil', {}, token),

  getAlumnos: (token, curso = null) =>
    request(curso ? `/api/alumnos?curso=${curso}` : '/api/alumnos', {}, token),

  getAlumnoByDni: (token, dni) => request(`/api/alumnos/dni/${dni}`, {}, token),

  createAlumno: (token, dto) =>
    request(
      '/api/alumnos',
      {
        method: 'POST',
        body: JSON.stringify({
          dni: Number(dto.dni),
          nombre: dto.nombre,
          apellido: dto.apellido,
          fechaNacimiento: dto.fechaNacimiento,
          curso: Number(dto.curso),
        }),
      },
      token
    ),

  updateAlumno: (token, id, dto) =>
    request(
      `/api/alumnos/${id}`,
      {
        method: 'PUT',
        body: JSON.stringify({
          dni: Number(dto.dni),
          nombre: dto.nombre,
          apellido: dto.apellido,
          fechaNacimiento: dto.fechaNacimiento,
          curso: Number(dto.curso),
        }),
      },
      token
    ),

  deleteAlumno: (token, id) =>
    request(`/api/alumnos/${id}`, { method: 'DELETE' }, token),

  getMaterias: (token) => request('/api/materias', {}, token),

  registrarEntradaDiaria: (token, dto) =>
    request(
      '/api/asistencia/entrada-diaria',
      {
        method: 'POST',
        body: JSON.stringify({
          ...dto,
          estado: typeof dto.estado === 'string' ? ESTADO_TO_INT[dto.estado] ?? 0 : dto.estado,
        }),
      },
      token
    ),

  registrarAsistenciaClase: (token, dto) =>
    request(
      '/api/asistencia/clase',
      {
        method: 'POST',
        body: JSON.stringify({
          ...dto,
          estado: typeof dto.estado === 'string' ? ESTADO_TO_INT[dto.estado] ?? 0 : dto.estado,
        }),
      },
      token
    ),
};
