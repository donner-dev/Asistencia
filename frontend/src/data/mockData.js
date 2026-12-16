export const CURSOS = [
  { id: 1, nombre: '1° Año', turno: 'Tarde' },
  { id: 2, nombre: '2° Año', turno: 'Tarde' },
  { id: 3, nombre: '3° Año', turno: 'Tarde' },
  { id: 4, nombre: '4° Año', turno: 'Tarde' },
  { id: 5, nombre: '5° Año', turno: 'Tarde' },
  { id: 6, nombre: '6° Año', turno: 'Tarde' },
];

export const ESTADOS_ENTRADA = ['Presente', 'Ausente', 'Tardanza', 'TardanzaJustificada', 'AusenteJustificado'];
export const ESTADOS_AULA = ['Presente', 'Ausente'];
export const ESTADO_LABELS = {
  Presente: 'Presente',
  Ausente: 'Ausente',
  Tardanza: 'Tardanza',
  TardanzaJustificada: 'Tardanza justificada',
  AusenteJustificado: 'Ausente justificado',
  AusenteJustificadoRetiro: 'Ausente por retiro',
  Pendiente: 'Sin registrar',
};

export function getTodayStr() {
  const parts = new Intl.DateTimeFormat('en-US', {
    timeZone: 'America/Argentina/Buenos_Aires',
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
  }).formatToParts(new Date());
  const values = Object.fromEntries(parts.filter((part) => part.type !== 'literal').map((part) => [part.type, part.value]));
  return `${values.year}-${values.month}-${values.day}`;
}
