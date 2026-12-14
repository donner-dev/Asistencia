import { createContext, useContext, useState } from 'react';
import { api } from '../services/api';

const AuthContext = createContext(null);
const STORAGE_KEY = 'lapalmira_auth_user';

export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => {
    try {
      return JSON.parse(sessionStorage.getItem(STORAGE_KEY) || 'null');
    } catch {
      return null;
    }
  });

  const loginWithBackend = async (email, password) => {
    const response = await api.login(email, password);
    const loggedUser = {
      usuarioId: response.usuarioId,
      nombre: response.nombre,
      apellido: response.apellido,
      email: response.email,
      rol: response.rol,
      token: response.token,
      isDemo: false,
    };
    setUser(loggedUser);
    sessionStorage.setItem(STORAGE_KEY, JSON.stringify(loggedUser));
    return loggedUser;
  };

  const logout = () => {
    setUser(null);
    sessionStorage.removeItem(STORAGE_KEY);
  };

  return <AuthContext.Provider value={{ user, loginWithBackend, logout }}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  return useContext(AuthContext);
}
