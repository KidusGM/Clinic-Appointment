import { Link, NavLink } from 'react-router-dom';
import { useAuth } from '../hooks/useAuth.js';

export default function Navbar() {
  const { user, logout } = useAuth();
  return (
    <nav className="navbar">
      <Link to="/" className="brand">Selam Clinic</Link>
      <div className="links">
        <NavLink to="/clinicians">Clinicians</NavLink>
        {user ? (
          <>
            <NavLink to="/appointments">Appointments</NavLink>
            <span className="who">{user.name}</span>
            <button className="btn btn-light" onClick={logout}>Log out</button>
          </>
        ) : (
          <>
            <NavLink to="/login">Log in</NavLink>
            <NavLink to="/register">Register</NavLink>
          </>
        )}
      </div>
    </nav>
  );
}
