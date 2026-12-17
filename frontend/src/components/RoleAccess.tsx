import type { ReactNode } from 'react';
import { Navigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

type RoleAccessProps = {
  roles: string[];
  children: ReactNode;
};

export function RoleAccess({ roles, children }: RoleAccessProps) {
  const { user } = useAuth();
  return roles.includes(user?.rol ?? '')
    ? children
    : <Navigate to="/" replace />;
}
