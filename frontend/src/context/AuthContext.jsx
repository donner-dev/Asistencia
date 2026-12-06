import { createContext, useContext, useState } from 'react';
import { api } from '../services/api';
import { DEMO_USERS } from '../data/mockData';

const AuthContext = createContext(null);
const STORAGE_KEY = 'lapalmira_auth_user';

export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => {
    try {
      const saved = localStorage.getItem(STORAGE_KEY);
      return saved ? JSON.parse(saved) : null;
    } catch {
      return null;
    }
  });

  const persistUser = (u) => {
    setUser(u);
    if (u) {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(u));
    } else {
      localStorage.removeItem(STORAGE_KEY);
    }
  };

  const loginWithBackend = async (email, password) => {
    const res = await api.login(email, password);
    const loggedUser = {
      usuarioId: res.usuarioId,
      nombre: res.nombre,
      apellido: res.apellido,
      email: res.email,
      rol: res.rol,
      token: res.token,
      isDemo: false,
    };
    persistUser(loggedUser);
    return loggedUser;
  };

  const loginDemo = (rol) => {
    const demo = DEMO_USERS[rol];
    if (!demo) return null;
    persistUser(demo);
    return demo;
  };

  const logout = () => {
    persistUser(null);
  };

  return (
    <AuthContext.Provider value={{ user, loginWithBackend, loginDemo, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  return useContext(AuthContext);
}
