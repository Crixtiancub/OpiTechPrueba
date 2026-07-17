import apiClient from './client';
import type { TokenDto, RegisterRequest, PagedList, EstudianteDto, CreateEstudianteRequest, SolicitudApoyoDto, SolicitudDetailDto, CreateSolicitudRequest, UpdateEstadoRequest } from '../types';

// AUTH
export const login = (email: string, password: string) =>
  apiClient.post<TokenDto>('/auth/login', { email, password });

export const register = (data: RegisterRequest) =>
  apiClient.post<{ userId: string }>('/auth/register', data);

// ESTUDIANTES
export const getEstudiantes = (pageNumber = 1, pageSize = 10) =>
  apiClient.get<PagedList<EstudianteDto>>('/estudiantes', { params: { pageNumber, pageSize } });

export const createEstudiante = (data: CreateEstudianteRequest) =>
  apiClient.post<EstudianteDto>('/estudiantes', data);

export const getEstudianteSolicitudes = (usuarioId: string) =>
  apiClient.get<SolicitudApoyoDto[]>(`/estudiantes/${usuarioId}/solicitudes`);

// SOLICITUDES
export const getSolicitudes = (pageNumber = 1, pageSize = 10, estado?: string, tipoApoyo?: string) =>
  apiClient.get<PagedList<SolicitudApoyoDto>>('/solicitudes', {
    params: { pageNumber, pageSize, ...(estado && { estado }), ...(tipoApoyo && { tipoApoyo }) }
  });

export const createSolicitud = (data: CreateSolicitudRequest) =>
  apiClient.post<SolicitudApoyoDto>('/solicitudes', data);

export const getSolicitudById = (id: string) =>
  apiClient.get<SolicitudDetailDto>(`/solicitudes/${id}`);

export const updateSolicitudEstado = (id: string, data: UpdateEstadoRequest) =>
  apiClient.patch<SolicitudApoyoDto>(`/solicitudes/${id}/estado`, data);
