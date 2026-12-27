const BASE = import.meta.env.VITE_API_URL || 'http://localhost:5217/api/v1';
const KEY = 'clinic.tokens';

export const getTokens = () => JSON.parse(localStorage.getItem(KEY) || 'null');
export const setTokens = (tokens) => {
  if (tokens) localStorage.setItem(KEY, JSON.stringify(tokens));
  else localStorage.removeItem(KEY);
  window.dispatchEvent(new Event('tokens-changed'));
};

function send(path, { method = 'GET', body } = {}) {
  const headers = {};
  const tokens = getTokens();
  if (body) headers['Content-Type'] = 'application/json';
  if (tokens) headers.Authorization = `Bearer ${tokens.accessToken}`;
  return fetch(BASE + path, { method, headers, body: body && JSON.stringify(body) });
}

// A refresh token works once, so parallel requests must share one refresh.
let refreshing = null;
function refresh() {
  refreshing ??= (async () => {
    const res = await fetch(`${BASE}/auth/refresh`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ refreshToken: getTokens().refreshToken }),
    });
    setTokens(res.ok ? await res.json() : null);
    return res.ok;
  })().finally(() => (refreshing = null));
  return refreshing;
}

// Use this for every request: api('/clinicians') or api('/appointments', { method: 'POST', body })
export async function api(path, options) {
  let res = await send(path, options);
  if (res.status === 401 && !path.startsWith('/auth/') && getTokens() && (await refresh())) {
    res = await send(path, options);
  }
  const data = res.status === 204 ? null : await res.json().catch(() => null);
  if (!res.ok) {
    const fields = data?.errors && Object.values(data.errors).flat().join(' ');
    const error = new Error(fields || data?.title || 'Something went wrong.');
    error.code = data?.code;
    error.status = res.status;
    throw error;
  }
  return data;
}
