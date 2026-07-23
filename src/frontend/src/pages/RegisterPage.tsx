import { useState, type FormEvent } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { register } from '../api/services';
import type { RegisterRequest } from '../types';

const RegisterPage = () => {
  const navigate = useNavigate();
  const [nombreCompleto, setNombreCompleto] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [rol, setRol] = useState<'Asesor' | 'Estudiante'>('Estudiante');
  const [numeroDocumento, setNumeroDocumento] = useState('');
  const [tipoDocumento, setTipoDocumento] = useState('CC');
  const [programaAcademico, setProgramaAcademico] = useState('');
  const [semestre, setSemestre] = useState(1);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (_event: FormEvent<HTMLFormElement>) => {
    setError('');
    setSuccess('');
    setLoading(true);

    const payload: RegisterRequest = {
      nombreCompleto,
      email,
      password,
      rol,
      numeroDocumento: rol === 'Estudiante' ? numeroDocumento : undefined,
      tipoDocumento: rol === 'Estudiante' ? tipoDocumento : undefined,
      programaAcademico: rol === 'Estudiante' ? programaAcademico : undefined,
      semestre: rol === 'Estudiante' ? semestre : undefined,
    };

    try {
      await register(payload);
      setSuccess('Registro exitoso. Redirigiendo al inicio de sesión...');
      setTimeout(() => navigate('/login'), 1200);
    } catch (err: any) {
      setError(err?.response?.data?.detail || 'No se pudo registrar. Verifica los datos.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <main className="page-card page-card--wide">
      <h1>Registrarse</h1>
      <form className="form" onSubmit={handleSubmit}>
        <label className="form__label">
          Nombre completo
          <input
            value={nombreCompleto}
            onChange={(e) => setNombreCompleto(e.target.value)}
            required
            className="form__input"
          />
        </label>
        <label className="form__label">
          Correo electrónico
          <input
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
            className="form__input"
          />
        </label>
        <label className="form__label">
          Contraseña
          <input
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            required
            className="form__input"
          />
        </label>

        <label className="form__label">
          ¿Qué tipo de usuario eres?
          <select value={rol} onChange={(e) => setRol(e.target.value as 'Asesor' | 'Estudiante')} className="form__input">
            <option value="Estudiante">Estudiante</option>
            <option value="Asesor">Asesor</option>
          </select>
        </label>

        {rol === 'Estudiante' && (
          <div className="form__section">
            <h2>Datos académicos</h2>
            <label className="form__label">
              Número de documento
              <input
                value={numeroDocumento}
                onChange={(e) => setNumeroDocumento(e.target.value)}
                required
                className="form__input"
              />
            </label>
            <label className="form__label">
              Tipo de documento
              <select value={tipoDocumento} onChange={(e) => setTipoDocumento(e.target.value)} className="form__input">
                <option value="CC">Cédula de ciudadanía</option>
                <option value="TI">Tarjeta de identidad</option>
                <option value="CE">Cédula de extranjería</option>
              </select>
            </label>
            <label className="form__label">
              Programa académico
              <input
                value={programaAcademico}
                onChange={(e) => setProgramaAcademico(e.target.value)}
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
                value={semestre}
                onChange={(e) => setSemestre(Number(e.target.value))}
                required
                className="form__input"
              />
            </label>
          </div>
        )}

        {error && <div className="alert alert--error">{error}</div>}
        {success && <div className="alert alert--success">{success}</div>}

        <button type="submit" className="button button--primary" disabled={loading}>
          {loading ? 'Registrando...' : 'Crear cuenta'}
        </button>
      </form>
      <p className="form__hint">
        ¿Ya tienes cuenta? <Link to="/login">Inicia sesión</Link>
      </p>
    </main>
  );
};

export default RegisterPage;
