import { useEffect, useState } from 'react';
import { api, getTokens, setTokens } from '../api/client.js';
import { AuthContext } from './AuthContext.js';

const CLAIMS = {
  name: 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name',
  role: 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role',
};

function readUser() {
  try {
    const part = getTokens().accessToken.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
    const bytes = Uint8Array.from(atob(part), (c) => c.charCodeAt(0));
    const claims = JSON.parse(new TextDecoder().decode(bytes));
    return { id: Number(claims.sub), name: claims[CLAIMS.name], role: claims[CLAIMS.role] };
  } catch {
    return null;
  }
}

export default function AuthProvider({ children }) {
  const [user, setUser] = useState(readUser);

  useEffect(() => {
    const sync = () => setUser(readUser());
    window.addEventListener('tokens-changed', sync);
    window.addEventListener('storage', sync);
    return () => {
      window.removeEventListener('tokens-changed', sync);
      window.removeEventListener('storage', sync);
    };
  }, []);

  const login = async (phone, password) =>
    setTokens(await api('/auth/login', { method: 'POST', body: { phone, password } }));

  const logout = async () => {
    try {
      await api('/auth/logout', { method: 'POST', body: { refreshToken: getTokens().refreshToken } });
    } catch {
      // Sign out locally even if the server cannot be reached.
    }
    setTokens(null);
  };

  return <AuthContext.Provider value={{ user, login, logout }}>{children}</AuthContext.Provider>;
}
