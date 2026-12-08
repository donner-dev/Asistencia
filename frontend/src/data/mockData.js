export const CURSOS = [
  { id: 1, nombre: '1° Año', turno: 'Tarde' },
  { id: 2, nombre: '2° Año', turno: 'Tarde' },
  { id: 3, nombre: '3° Año', turno: 'Tarde' },
  { id: 4, nombre: '4° Año', turno: 'Tarde' },
  { id: 5, nombre: '5° Año', turno: 'Tarde' },
  { id: 6, nombre: '6° Año', turno: 'Tarde' },
];

export const ESTADOS_ASISTENCIA = [
  'Presente',
  'Ausente',
  'Tardanza',
  'TardanzaJustificada',
  'AusenteJustificado',
  'Retirado',
  'ClaseSinDocente',
];

export const ESTADO_LABELS = {
  Presente: 'Presente',
  Ausente: 'Ausente',
  Tardanza: 'Tardanza',
  TardanzaJustificada: 'Tardanza Justificada (Combi)',
  AusenteJustificado: 'Ausente Justificado',
  Retirado: 'Retirado',
  ClaseSinDocente: 'Clase sin Docente',
  Pendiente: 'Sin registrar',
};

export const DEMO_USERS = {
  Preceptor: {
    usuarioId: 2,
    nombre: 'Carlos',
    apellido: 'Benítez',
    email: 'preceptor@lapalmira.edu.ar',
    rol: 'Preceptor',
    token: 'demo-token-preceptor',
    isDemo: true,
  },
  Docente: {
    usuarioId: 3,
    nombre: 'Laura',
    apellido: 'Martínez',
    email: 'lmartinez@lapalmira.edu.ar',
    rol: 'Docente',
    docenteId: 1,
    token: 'demo-token-docente',
    isDemo: true,
  },
  Admin: {
    usuarioId: 1,
    nombre: 'María',
    apellido: 'Fernández (Dirección)',
    email: 'direccion@lapalmira.edu.ar',
    rol: 'Admin',
    token: 'demo-token-admin',
    isDemo: true,
  },
  Suplente: {
    usuarioId: 4,
    nombre: 'Jorge',
    apellido: 'Ramírez',
    email: 'suplente@lapalmira.edu.ar',
    rol: 'Suplente',
    token: 'demo-token-suplente',
    isDemo: true,
  },
};

export const INITIAL_MATERIAS = [
  { id: 1, nombre: 'Matemática' },
  { id: 2, nombre: 'Lengua y Literatura' },
  { id: 3, nombre: 'Biología' },
  { id: 4, nombre: 'Historia' },
  { id: 5, nombre: 'Geografía' },
  { id: 6, nombre: 'Inglés' },
  { id: 7, nombre: 'Tecnologías de la Energía' },
  { id: 8, nombre: 'Educación Física' },
];

export const INITIAL_DOCENTES = [
  { id: 1, usuarioId: 3, nombre: 'Laura', apellido: 'Martínez', email: 'lmartinez@lapalmira.edu.ar', activo: true },
  { id: 2, usuarioId: 5, nombre: 'Roberto', apellido: 'Gómez', email: 'rgomez@lapalmira.edu.ar', activo: true },
  { id: 3, usuarioId: 6, nombre: 'Silvia', apellido: 'Paredes', email: 'sparedes@lapalmira.edu.ar', activo: true },
  { id: 4, usuarioId: 7, nombre: 'Diego', apellido: 'Acosta', email: 'dacosta@lapalmira.edu.ar', activo: true },
];

export const INITIAL_ASIGNACIONES = [
  { id: 1, cursoId: 1, materiaId: 1, docenteId: 1, horario: '13:15 - 14:35' },
  { id: 2, cursoId: 3, materiaId: 1, docenteId: 1, horario: '14:45 - 16:05' },
  { id: 3, cursoId: 5, materiaId: 1, docenteId: 1, horario: '16:15 - 17:35' },
  { id: 4, cursoId: 1, materiaId: 2, docenteId: 2, horario: '14:45 - 16:05' },
  { id: 5, cursoId: 2, materiaId: 3, docenteId: 3, horario: '13:15 - 14:35' },
  { id: 6, cursoId: 4, materiaId: 4, docenteId: 4, horario: '13:15 - 14:35' },
  { id: 7, cursoId: 6, materiaId: 7, docenteId: 3, horario: '13:15 - 14:35' },
];

export const INITIAL_ALUMNOS = [
  // 1° Año
  { alumnoId: 101, dni: 48111222, nombre: 'Mateo', apellido: 'Almirón', fechaNacimiento: '2013-04-12', curso: 1, modalidadTraslado: 'Caminando', activo: true },
  { alumnoId: 102, dni: 48222333, nombre: 'Sofía', apellido: 'Báez', fechaNacimiento: '2013-07-20', curso: 1, modalidadTraslado: 'Combi', activo: true },
  { alumnoId: 103, dni: 48333444, nombre: 'Thiago', apellido: 'Cáceres', fechaNacimiento: '2013-02-05', curso: 1, modalidadTraslado: 'Combi', activo: true },
  { alumnoId: 104, dni: 48444555, nombre: 'Valentina', apellido: 'Duarte', fechaNacimiento: '2013-11-18', curso: 1, modalidadTraslado: 'Particular', activo: true },
  { alumnoId: 105, dni: 48555666, nombre: 'Lucas', apellido: 'Encina', fechaNacimiento: '2013-09-09', curso: 1, modalidadTraslado: 'Caminando', activo: true },
  // 2° Año
  { alumnoId: 201, dni: 47111222, nombre: 'Camila', apellido: 'Ferreira', fechaNacimiento: '2012-03-14', curso: 2, modalidadTraslado: 'Caminando', activo: true },
  { alumnoId: 202, dni: 47222333, nombre: 'Joaquín', apellido: 'Galeano', fechaNacimiento: '2012-06-28', curso: 2, modalidadTraslado: 'Combi', activo: true },
  { alumnoId: 203, dni: 47333444, nombre: 'Mía', apellido: 'Hernández', fechaNacimiento: '2012-08-03', curso: 2, modalidadTraslado: 'Particular', activo: true },
  { alumnoId: 204, dni: 47444555, nombre: 'Santino', apellido: 'Insaurralde', fechaNacimiento: '2012-01-22', curso: 2, modalidadTraslado: 'Caminando', activo: true },
  // 3° Año
  { alumnoId: 301, dni: 46111222, nombre: 'Abril', apellido: 'Jara', fechaNacimiento: '2011-05-10', curso: 3, modalidadTraslado: 'Combi', activo: true },
  { alumnoId: 302, dni: 46222333, nombre: 'Benjamín', apellido: 'Ledesma', fechaNacimiento: '2011-10-15', curso: 3, modalidadTraslado: 'Caminando', activo: true },
  { alumnoId: 303, dni: 46333444, nombre: 'Delfina', apellido: 'Maidana', fechaNacimiento: '2011-12-01', curso: 3, modalidadTraslado: 'Particular', activo: true },
  { alumnoId: 304, dni: 46444555, nombre: 'Facundo', apellido: 'Núñez', fechaNacimiento: '2011-04-30', curso: 3, modalidadTraslado: 'Combi', activo: true },
  // 4° Año
  { alumnoId: 401, dni: 45111222, nombre: 'Morena', apellido: 'Ojeda', fechaNacimiento: '2010-07-07', curso: 4, modalidadTraslado: 'Caminando', activo: true },
  { alumnoId: 402, dni: 45222333, nombre: 'Nicolás', apellido: 'Pintos', fechaNacimiento: '2010-09-19', curso: 4, modalidadTraslado: 'Combi', activo: true },
  { alumnoId: 403, dni: 45333444, nombre: 'Renata', apellido: 'Quiroz', fechaNacimiento: '2010-02-25', curso: 4, modalidadTraslado: 'Particular', activo: true },
  // 5° Año
  { alumnoId: 501, dni: 44111222, nombre: 'Agustín', apellido: 'Ríos', fechaNacimiento: '2009-06-11', curso: 5, modalidadTraslado: 'Caminando', activo: true },
  { alumnoId: 502, dni: 44222333, nombre: 'Bianca', apellido: 'Sosa', fechaNacimiento: '2009-08-29', curso: 5, modalidadTraslado: 'Combi', activo: true },
  { alumnoId: 503, dni: 44333444, nombre: 'Tomás', apellido: 'Toledo', fechaNacimiento: '2009-11-04', curso: 5, modalidadTraslado: 'Caminando', activo: true },
  // 6° Año
  { alumnoId: 601, dni: 43111222, nombre: 'Luciano', apellido: 'Cano', fechaNacimiento: '2008-03-16', curso: 6, modalidadTraslado: 'Particular', activo: true },
  { alumnoId: 602, dni: 43222333, nombre: 'Paulina', apellido: 'Martínez', fechaNacimiento: '2008-05-23', curso: 6, modalidadTraslado: 'Combi', activo: true },
  { alumnoId: 603, dni: 43333444, nombre: 'Ezequiel', apellido: 'Vera', fechaNacimiento: '2008-10-08', curso: 6, modalidadTraslado: 'Caminando', activo: true },
];

export function getTodayStr() {
  const d = new Date();
  return d.toISOString().slice(0, 10);
}

function daysAgoStr(days) {
  const d = new Date();
  d.setDate(d.getDate() - days);
  return d.toISOString().slice(0, 10);
}

// Registros históricos iniciales para que Reportes y Análisis de Riesgo funcionen de inmediato
export function buildInitialAsistencias() {
  const records = [];
  const fechas = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10].map(daysAgoStr);

  INITIAL_ALUMNOS.forEach((al) => {
    fechas.forEach((fecha, idx) => {
      let estado = 'Presente';
      // Simulamos alumnos en riesgo (>15% faltas) para el análisis de datos
      if (al.alumnoId === 105 && idx % 3 === 0) estado = 'Ausente'; // 40% faltas
      else if (al.alumnoId === 204 && idx < 3) estado = 'Ausente'; // 30% faltas
      else if (al.alumnoId === 304 && idx % 4 === 0) estado = 'Ausente'; // 30% faltas
      else if (al.alumnoId === 601 && idx < 2) estado = 'Ausente'; // 20% faltas
      else if (al.modalidadTraslado === 'Combi' && idx === 1) estado = 'TardanzaJustificada';

      records.push({
        id: `${al.alumnoId}-${fecha}`,
        alumnoId: al.alumnoId,
        fecha,
        estado,
        hora: estado === 'TardanzaJustificada' ? '13:22' : '13:05',
        observacion: estado === 'TardanzaJustificada' ? 'Llegada en combi escolar' : '',
        cargadoPor: 'Carlos Benítez (Preceptor)',
      });
    });
  });

  // Agregamos una entrada de hoy para 1° Año y una inconsistencia de ejemplo para mostrar la alerta
  const hoy = getTodayStr();
  records.push({
    id: `101-${hoy}`,
    alumnoId: 101,
    fecha: hoy,
    estado: 'Presente',
    hora: '13:05',
    observacion: '',
    cargadoPor: 'Carlos Benítez (Preceptor)',
  });
  records.push({
    id: `102-${hoy}`,
    alumnoId: 102,
    fecha: hoy,
    estado: 'TardanzaJustificada',
    hora: '13:20',
    observacion: 'Combi escolar',
    cargadoPor: 'Carlos Benítez (Preceptor)',
  });
  records.push({
    id: `103-${hoy}`,
    alumnoId: 103,
    fecha: hoy,
    estado: 'Presente',
    hora: '13:05',
    observacion: '',
    cargadoPor: 'Carlos Benítez (Preceptor)',
  });

  return records;
}

export function buildInitialAsistenciasClase() {
  const hoy = getTodayStr();
  return [
    {
      id: `clase-1-103-${hoy}`,
      alumnoId: 103,
      asignacionMateriaId: 1,
      fecha: hoy,
      estado: 'Ausente',
      observacion: 'No se presentó en el aula de Matemática',
      cargadoPor: 'Laura Martínez (Docente)',
      resuelta: false,
    },
  ];
}
