export type RolUsuario = 'Asesor' | 'Estudiante';

export interface TokenDto {
  token: string;
  expiration: string;
  usuarioId: string;
  nombreCompleto: string;
  email: string;
  rol: RolUsuario;
  estudianteId?: string | null;
}

export interface RegisterRequest {
  nombreCompleto: string;
  email: string;
  password: string;
  rol: RolUsuario;
  numeroDocumento?: string;
  tipoDocumento?: string;
  programaAcademico?: string;
  semestre?: number;
}

export interface PagedList<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}

export interface EstudianteDto {
  id: string;
  usuarioId: string;
  nombreCompleto: string;
  email: string;
  numeroDocumento: string;
  tipoDocumento: string;
  programaAcademico: string;
  semestre: number;
}

export interface SolicitudApoyoDto {
  id: string;
  estudianteId: string;
  estudianteNombre: string;
  estudianteDocumento: string;
  tipoApoyo: string;
  montoSolicitado: number;
  descripcion: string;
  estado: string;
  fechaSolicitud: string;
  fechaActualizacion: string;
  asesorId?: string | null;
  asesorNombre?: string | null;
}

export interface HistorialEstadoDto {
  id: string;
  solicitudId: string;
  estadoAnterior: string;
  estadoNuevo: string;
  fechaCambio: string;
  usuarioId: string;
  usuarioNombre: string;
  observacion: string;
}

export interface SolicitudDetailDto {
  solicitud: SolicitudApoyoDto;
  historial: HistorialEstadoDto[];
}

export interface CreateEstudianteRequest {
  nombreCompleto: string;
  email: string;
  password: string;
  numeroDocumento: string;
  tipoDocumento: string;
  programaAcademico: string;
  semestre: number;
}

export interface CreateSolicitudRequest {
  tipoApoyo: string;
  montoSolicitado: number;
  descripcion: string;
  targetEstudianteId?: string | null;
}

export interface UpdateEstadoRequest {
  nuevoEstado: string;
  observacion: string;
}

export interface AuthUser {
  usuarioId: string;
  nombreCompleto: string;
  email: string;
  rol: RolUsuario;
  estudianteId?: string | null;
}
