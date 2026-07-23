import { useEffect, useState, type FormEvent } from 'react';
import { createEstudiante, createSolicitud, getEstudiantes, getSolicitudes, updateSolicitudEstado } from '../api/services';
import type { EstudianteDto, SolicitudApoyoDto, UpdateEstadoRequest } from '../types';

const AdvisorDashboard = () => {
  const [solicitudes, setSolicitudes] = useState<SolicitudApoyoDto[]>([]);
  const [estudiantes, setEstudiantes] = useState<EstudianteDto[]>([]);
  const [pageNumber] = useState(1);
  const [pageSize] = useState(10);
  const [searchEstado, setSearchEstado] = useState('');
  const [searchTipo, setSearchTipo] = useState('');
  const [newStudent, setNewStudent] = useState({
    nombreCompleto: '',
    email: '',
    password: '',
    numeroDocumento: '',
    tipoDocumento: 'CC',
    programaAcademico: '',
    semestre: 1,
  });
  const [newSolicitud, setNewSolicitud] = useState({
    estudianteId: '',
    tipoApoyo: 'Beca',
    montoSolicitado: 0,
    descripcion: '',
  });
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [loading, setLoading] = useState(false);

  const loadSolicitudes = async () => {
    try {
      const response = await getSolicitudes(pageNumber, pageSize, searchEstado || undefined, searchTipo || undefined);
      setSolicitudes(response.data.items);
    } catch (err) {
      setError('No se pudieron cargar las solicitudes.');
    }
  };

  const loadEstudiantes = async () => {
    try {
      const response = await getEstudiantes(1, 50);
      setEstudiantes(response.data.items);
    } catch (err) {
      setError('No se pudieron cargar los estudiantes.');
    }
  };

  useEffect(() => {
    void loadSolicitudes();
  }, [pageNumber, searchEstado, searchTipo]);

  useEffect(() => {
    void loadEstudiantes();
  }, []);

  const handleStudentSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setError('');
    setSuccess('');
    setLoading(true);

    try {
      await createEstudiante({
        nombreCompleto: newStudent.nombreCompleto,
        email: newStudent.email,
        password: newStudent.password,
        numeroDocumento: newStudent.numeroDocumento,
        tipoDocumento: newStudent.tipoDocumento,
        programaAcademico: newStudent.programaAcademico,
        semestre: newStudent.semestre,
      });
      setSuccess('Estudiante creado correctamente.');
      setNewStudent({
        nombreCompleto: '',
        email: '',
        password: '',
        numeroDocumento: '',
        tipoDocumento: 'CC',
        programaAcademico: '',
        semestre: 1,
      });
      await loadEstudiantes();
    } catch (err: any) {
      setError(err?.response?.data?.detail || 'No se pudo crear el estudiante.');
    } finally {
      setLoading(false);
    }
  };

  const handleSolicitudSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setError('');
    setSuccess('');
    setLoading(true);

    try {
      await createSolicitud({
        tipoApoyo: newSolicitud.tipoApoyo,
        montoSolicitado: newSolicitud.montoSolicitado,
        descripcion: newSolicitud.descripcion,
        targetEstudianteId: newSolicitud.estudianteId || undefined,
      });
      setSuccess('Solicitud creada correctamente.');
      setNewSolicitud({
        estudianteId: '',
        tipoApoyo: 'Beca',
        montoSolicitado: 0,
        descripcion: '',
      });
      await loadSolicitudes();
    } catch (err: any) {
      setError(err?.response?.data?.detail || 'No se pudo crear la solicitud.');
    } finally {
      setLoading(false);
    }
  };

  const handleEstadoChange = async (id: string, nuevoEstado: string) => {
    setError('');
    setSuccess('');

    const payload: UpdateEstadoRequest = {
      nuevoEstado,
      observacion: `Estado actualizado a ${nuevoEstado}`,
    };

    try {
      await updateSolicitudEstado(id, payload);
      setSuccess('Estado actualizado correctamente.');
      await loadSolicitudes();
    } catch (err: any) {
      setError(err?.response?.data?.detail || 'Error al actualizar estado.');
    }
  };

  return (
    <main className="page-card page-card--wide">
      <section className="dashboard-section">
        <div>
          <h1>Panel de Asesor</h1>
          <p className="text-muted">Administra estudiantes y revisa solicitudes pendientes.</p>
        </div>
        <div className="panel-grid">
          <div className="panel-card">
            <h2>Crear estudiante</h2>
            <form className="form" onSubmit={handleStudentSubmit}>
              <label className="form__label">
                Nombre completo
                <input
                  value={newStudent.nombreCompleto}
                  onChange={(e) => setNewStudent({ ...newStudent, nombreCompleto: e.target.value })}
                  required
                  className="form__input"
                />
              </label>
              <label className="form__label">
                Email
                <input
                  type="email"
                  value={newStudent.email}
                  onChange={(e) => setNewStudent({ ...newStudent, email: e.target.value })}
                  required
                  className="form__input"
                />
              </label>
              <label className="form__label">
                Contraseña
                <input
                  type="password"
                  value={newStudent.password}
                  onChange={(e) => setNewStudent({ ...newStudent, password: e.target.value })}
                  required
                  className="form__input"
                />
              </label>
              <label className="form__label">
                Documento
                <input
                  value={newStudent.numeroDocumento}
                  onChange={(e) => setNewStudent({ ...newStudent, numeroDocumento: e.target.value })}
                  required
                  className="form__input"
                />
              </label>
              <label className="form__label">
                Tipo de documento
                <select
                  value={newStudent.tipoDocumento}
                  onChange={(e) => setNewStudent({ ...newStudent, tipoDocumento: e.target.value })}
                  className="form__input"
                >
                  <option value="CC">Cédula de ciudadanía</option>
                  <option value="TI">Tarjeta de identidad</option>
                  <option value="CE">Cédula de extranjería</option>
                </select>
              </label>
              <label className="form__label">
                Programa académico
                <input
                  value={newStudent.programaAcademico}
                  onChange={(e) => setNewStudent({ ...newStudent, programaAcademico: e.target.value })}
                  required
                  className="form__input"
                />
              </label>
              <label className="form__label">
                Semestre
                <input
                  type="number"
                  min={1}
                  max={16}
                  value={newStudent.semestre}
                  onChange={(e) => setNewStudent({ ...newStudent, semestre: Number(e.target.value) })}
                  required
                  className="form__input"
                />
              </label>
              <button type="submit" disabled={loading} className="button button--primary">
                {loading ? 'Guardando...' : 'Crear estudiante'}
              </button>
            </form>
          </div>

          <div className="panel-card">
            <h2>Buscar solicitudes</h2>
            <div className="form__label">
              Estado
              <select value={searchEstado} onChange={(e) => setSearchEstado(e.target.value)} className="form__input">
                <option value="">Todos</option>
                <option value="Pendiente">Pendiente</option>
                <option value="EnRevision">En revisión</option>
                <option value="Aprobada">Aprobada</option>
                <option value="Rechazada">Rechazada</option>
              </select>
            </div>
            <div className="form__label">
              Tipo de apoyo
              <select value={searchTipo} onChange={(e) => setSearchTipo(e.target.value)} className="form__input">
                <option value="">Todos</option>
                <option value="Beca">Beca</option>
                <option value="Credito">Crédito</option>
                <option value="Subsidio">Subsidio</option>
              </select>
            </div>
          </div>

          <div className="panel-card">
            <h2>Estudiantes creados</h2>
            <p className="text-muted">Total de estudiantes: {estudiantes.length}</p>
            {estudiantes.length === 0 ? (
              <div className="empty-state">No se han cargado estudiantes todavía.</div>
            ) : (
              <ul className="list-reset">
                {estudiantes.map((estudiante) => (
                  <li key={estudiante.id}>
                    {estudiante.nombreCompleto} — {estudiante.email}
                  </li>
                ))}
              </ul>
            )}
          </div>
        </div>
      </section>

      <section className="dashboard-section">
        <div>
          <h2>Crear solicitud</h2>
          <p className="text-muted">Crea una solicitud para un estudiante.</p>
        </div>
        <form className="form" onSubmit={handleSolicitudSubmit}>
          <label className="form__label">
            Estudiante
            <select
              value={newSolicitud.estudianteId}
              onChange={(e) => setNewSolicitud({ ...newSolicitud, estudianteId: e.target.value })}
              className="form__input"
              required
            >
              <option value="">Selecciona un estudiante</option>
              {estudiantes.map((estudiante) => (
                <option key={estudiante.id} value={estudiante.id}>
                  {estudiante.nombreCompleto} — {estudiante.email}
                </option>
              ))}
            </select>
          </label>
          <label className="form__label">
            Tipo de apoyo
            <select
              value={newSolicitud.tipoApoyo}
              onChange={(e) => setNewSolicitud({ ...newSolicitud, tipoApoyo: e.target.value })}
              className="form__input"
            >
              <option value="Beca">Beca</option>
              <option value="Credito">Crédito</option>
              <option value="Subsidio">Subsidio</option>
            </select>
          </label>
          <label className="form__label">
            Monto solicitado
            <input
              type="number"
              min={10000}
              value={newSolicitud.montoSolicitado}
              onChange={(e) => setNewSolicitud({ ...newSolicitud, montoSolicitado: Number(e.target.value) })}
              className="form__input"
              required
            />
          </label>
          <label className="form__label">
            Descripción
            <textarea
              value={newSolicitud.descripcion}
              onChange={(e) => setNewSolicitud({ ...newSolicitud, descripcion: e.target.value })}
              rows={4}
              className="form__input"
              required
            />
          </label>
          <button type="submit" disabled={loading} className="button button--primary">
            {loading ? 'Creando...' : 'Crear solicitud'}
          </button>
        </form>
      </section>

      <section className="dashboard-section">
        {error && <div className="alert alert--error">{error}</div>}
        {success && <div className="alert alert--success">{success}</div>}
        <h2>Solicitudes</h2>
        <div className="table-wrapper">
          {solicitudes.length === 0 ? (
            <div className="empty-state">No hay solicitudes para mostrar.</div>
          ) : (
            <table className="table">
              <thead>
                <tr>
                  <th>Estudiante</th>
                  <th>Tipo</th>
                  <th>Estado</th>
                  <th>Monto</th>
                  <th>Acción</th>
                </tr>
              </thead>
              <tbody>
                {solicitudes.map((solicitud) => (
                  <tr key={solicitud.id}>
                    <td>{solicitud.estudianteNombre}</td>
                    <td>{solicitud.tipoApoyo}</td>
                    <td>{solicitud.estado}</td>
                    <td>{solicitud.montoSolicitado.toLocaleString('es-CO')}</td>
                    <td>
                      {solicitud.estado === 'Pendiente' && (
                        <button type="button" className="button button--ghost" onClick={() => void handleEstadoChange(solicitud.id, 'EnRevision')}>
                          En revisión
                        </button>
                      )}
                      {solicitud.estado === 'EnRevision' && (
                        <>
                          <button type="button" className="button button--ghost" onClick={() => void handleEstadoChange(solicitud.id, 'Aprobada')}>
                            Aprobar
                          </button>
                          <button type="button" className="button button--ghost" onClick={() => void handleEstadoChange(solicitud.id, 'Rechazada')}>
                            Rechazar
                          </button>
                        </>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      </section>
    </main>
  );
};

export default AdvisorDashboard;
