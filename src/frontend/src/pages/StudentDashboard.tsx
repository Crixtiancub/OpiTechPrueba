import { useEffect, useState, type FormEvent } from 'react';
import { createSolicitud, getEstudianteSolicitudes } from '../api/services';
import type { SolicitudApoyoDto } from '../types';

const StudentDashboard = () => {
  const [solicitudes, setSolicitudes] = useState<SolicitudApoyoDto[]>([]);
  const [tipoApoyo, setTipoApoyo] = useState('Beca');
  const [montoSolicitado, setMontoSolicitado] = useState(0);
  const [descripcion, setDescripcion] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  const fetchSolicitudes = async () => {
    try {
      const response = await getEstudianteSolicitudes();
      setSolicitudes(response.data);
    } catch (err) {
      setError('No se pudieron cargar las solicitudes. Intenta nuevamente.');
    }
  };

  useEffect(() => {
    void fetchSolicitudes();
  }, []);

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setError('');
    setSuccess('');
    setLoading(true);

    try {
      await createSolicitud({
        tipoApoyo,
        montoSolicitado,
        descripcion,
      });
      setSuccess('Solicitud creada correctamente.');
      setDescripcion('');
      setMontoSolicitado(0);
      setTipoApoyo('Beca');
      await fetchSolicitudes();
    } catch (err: any) {
      setError(err?.response?.data?.detail || 'No se pudo crear la solicitud.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <main className="page-card page-card--wide">
      <section className="dashboard-section">
        <div>
          <h1>Mis solicitudes</h1>
          <p className="text-muted">Visualiza tus solicitudes y el estado actual de cada una.</p>
        </div>
        <div className="table-wrapper">
          {solicitudes.length === 0 ? (
            <div className="empty-state">Aún no tienes solicitudes registradas.</div>
          ) : (
            <table className="table">
              <thead>
                <tr>
                  <th>Tipo</th>
                  <th>Monto</th>
                  <th>Estado</th>
                  <th>Última actualización</th>
                </tr>
              </thead>
              <tbody>
                {solicitudes.map((solicitud) => (
                  <tr key={solicitud.id}>
                    <td>{solicitud.tipoApoyo}</td>
                    <td>{solicitud.montoSolicitado.toLocaleString('es-CO')}</td>
                    <td>{solicitud.estado}</td>
                    <td>{new Date(solicitud.fechaActualizacion).toLocaleString()}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      </section>

      <section className="dashboard-section">
        <div>
          <h2>Crear nueva solicitud</h2>
          <p className="text-muted">Envía una nueva petición de apoyo económico.</p>
        </div>
        <form className="form" onSubmit={handleSubmit}>
          <label className="form__label">
            Tipo de apoyo
            <select value={tipoApoyo} onChange={(e) => setTipoApoyo(e.target.value)} className="form__input">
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
              value={montoSolicitado}
              onChange={(event) => setMontoSolicitado(Number(event.target.value))}
              className="form__input"
              required
            />
          </label>
          <label className="form__label">
            Descripción
            <textarea
              value={descripcion}
              onChange={(event) => setDescripcion(event.target.value)}
              rows={4}
              className="form__input"
              required
            />
          </label>
          {error && <div className="alert alert--error">{error}</div>}
          {success && <div className="alert alert--success">{success}</div>}
          <button type="submit" disabled={loading} className="button button--primary">
            {loading ? 'Creando...' : 'Crear solicitud'}
          </button>
        </form>
      </section>
    </main>
  );
};

export default StudentDashboard;
