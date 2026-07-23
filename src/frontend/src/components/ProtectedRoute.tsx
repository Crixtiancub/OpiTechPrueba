import { Navigate } from 'react-router-dom';
import type { AuthUser, RolUsuario } from '../types';
import type { ReactNode } from 'react';

interface ProtectedRouteProps {
  user: AuthUser | null;
  allowedRoles?: RolUsuario[];
  children: ReactNode;
}

const ProtectedRoute = ({ user, allowedRoles, children }: ProtectedRouteProps) => {
  if (!user) {
    return <Navigate to="/login" replace />;
  }

  if (allowedRoles && !allowedRoles.includes(user.rol)) {
    return <Navigate to="/" replace />;
  }

  return children;
};

export default ProtectedRoute;
