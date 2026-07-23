import { Link } from 'react-router-dom';
import type { AuthUser } from '../types';

interface NavBarProps {
  user: AuthUser | null;
  onLogout: () => void;
}

const NavBar = ({ user, onLogout }: NavBarProps) => {
  return (
    <header className="navbar">
      <div className="navbar__brand">
        <Link to="/" className="navbar__logo">
          EduApoyos
        </Link>
      </div>
      <nav className="navbar__links">
        {user ? (
          <>
            <span className="navbar__welcome">Hola, {user.nombreCompleto}</span>
            {user.rol === 'Asesor' ? (
              <Link to="/advisor">Panel Asesor</Link>
            ) : (
              <Link to="/student">Panel Estudiante</Link>
            )}
            <button type="button" className="button button--ghost" onClick={onLogout}>
              Cerrar sesión
            </button>
          </>
        ) : (
          <>
            <Link to="/login">Ingresar</Link>
            <Link to="/register">Registrarse</Link>
          </>
        )}
      </nav>
    </header>
  );
};

export default NavBar;
