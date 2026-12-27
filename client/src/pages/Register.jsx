import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { api } from '../api/client.js';

export default function Register() {
  const navigate = useNavigate();
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);

  async function submit(e) {
    e.preventDefault();
    const body = Object.fromEntries(new FormData(e.target));
    setBusy(true);
    setError('');
    try {
      await api('/auth/register', { method: 'POST', body });
      navigate('/login', { state: { registered: true } });
    } catch (err) {
      setError(err.message);
      setBusy(false);
    }
  }

  return (
    <form className="card form" onSubmit={submit}>
      <h1>Create account</h1>
      {error && <p className="error">{error}</p>}
      <label>Full name<input name="fullName" minLength="2" maxLength="80" required /></label>
      <label>Phone<input name="phone" pattern="09[0-9]{8}" placeholder="09xxxxxxxx" required /></label>
      <label>Password<input name="password" type="password" minLength="8" required /></label>
      <button className="btn" disabled={busy}>{busy ? 'Creating…' : 'Register'}</button>
      <p>Already registered? <Link to="/login">Log in</Link></p>
    </form>
  );
}
