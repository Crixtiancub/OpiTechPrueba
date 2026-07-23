import { useState, type FormEvent } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { login } from '../api/services';
import type { AuthUser } from '../types';

const LoginPage = ({ onLogin }: { onLogin: (user: AuthUser) => void }) => {
  const navigate = useNavigate();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setError('');
    setLoading(true);

    try {
      const response = await login(email, password);
      const result = response.data;
      const user: AuthUser = {
        usuarioId: result.usuarioId,
        nombreCompleto: result.nombreCompleto,
        email: result.email,
        rol: result.rol as 'Asesor' | 'Estudiante',
        estudianteId: result.estudianteId ?? null,
      };

      localStorage.setItem('token', result.token);
      localStorage.setItem('user', JSON.stringify(user));
      onLogin(user);
      navigate(user.rol === 'Asesor' ? '/advisor' : '/student');
    } catch (err: any) {
      setError(err?.response?.data?.detail || 'Error al iniciar sesión. Verifica tus credenciales.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <main className="page-card">
      <h1>Iniciar sesión</h1>
      <form className="form" onSubmit={handleSubmit}>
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
        {error && <div className="alert alert--error">{error}</div>}
        <button type="submit" className="button button--primary" disabled={loading}>
          {loading ? 'Validando...' : 'Ingresar'}
        </button>
      </form>
      <p className="form__hint">
        ¿No tienes cuenta? <Link to="/register">Regístrate aquí</Link>
      </p>
    </main>
  );
};

export default LoginPage;
