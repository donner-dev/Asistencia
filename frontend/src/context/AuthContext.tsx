import { createContext, useCallback, useContext, useEffect, useState } from 'react';
import { api, setOnUnauthorized } from '../services/api';
import type { Usuario } from '../types';

const AuthContext = createContext<any>(null);
const STORAGE_KEY = 'auth_user';

function readStoredUser(): Usuario | null {
  try {
    return JSON.parse(localStorage.getItem(STORAGE_KEY) || 'null');
  } catch (error) {
    console.error('No se pudo leer el perfil guardado.', error);
    return null;
  }
}

export function AuthProvider({ children }: { children: any }) {
  const [user, setUser] = useState<Usuario | null>(readStoredUser);
  const [loading, setLoading] = useState(true);

  const clearUser = useCallback(() => {
    setUser(null);
    localStorage.removeItem(STORAGE_KEY);
  }, []);

  useEffect(() => {
    setOnUnauthorized(clearUser);
    let active = true;
    api.getMe()
      .then((profile) => {
        if (!active) return;
        setUser(profile);
        localStorage.setItem(STORAGE_KEY, JSON.stringify(profile));
      })
      .catch((error) => {
        if (error.status === 401) clearUser();
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
      setOnUnauthorized(null);
    };
  }, [clearUser]);

  const login = async (email, password) => {
    const profile = await api.login(email, password);
    setUser(profile);
    localStorage.setItem(STORAGE_KEY, JSON.stringify(profile));
    return profile;
  };

  const register = (profile) => api.register(profile);

  const logout = () => {
    clearUser();
    return api.logout();
  };

  return (
    <AuthContext.Provider value={{ user, loading, login, register, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  return useContext(AuthContext);
}
