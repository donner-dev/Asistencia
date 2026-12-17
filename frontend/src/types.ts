export type Alumno = {
  alumnoId: number;
  dni: number | string;
  nombre: string;
  apellido: string;
  fechaNacimiento?: string;
  curso: number;
  activo?: boolean;
};

export type Docente = {
  id: number;
  docenteId?: number;
  nombre: string;
  apellido: string;
  email: string;
  activo?: boolean;
};

export type Usuario = {
  usuarioId: number;
  nombre: string;
  apellido: string;
  email: string;
  rol: string;
  isDemo?: boolean;
};

export type Clase = {
  id?: number | string;
  asignacionMateriaId?: number;
  curso: number;
  materiaId?: number;
  docenteId?: number;
  materiaNombre?: string;
  docenteNombre?: string;
  docenteApellido?: string;
  [key: string]: any;
};

export type Asistencia = {
  id?: number | string;
  alumnoId: number;
  fecha: string;
  estado?: string | null;
  horaIngreso?: string | null;
  horaRetiro?: string | null;
  motivoRetiro?: string | null;
  observacion?: string;
  cargadoPor?: string;
  [key: string]: any;
};
