import { useCallback, useEffect, useState } from 'react';
import { Link, useLocation } from 'react-router-dom';
import { api } from '../api/client.js';
import AppointmentCard from '../components/appointments/AppointmentCard.jsx';
import { useAuth } from '../hooks/useAuth.js';

async function loadAllAppointments() {
  const firstPage = await api('/appointments/mine?page=1&limit=100');
  const totalPages = Math.ceil(firstPage.total / firstPage.limit);
  const remainingPages = await Promise.all(
    Array.from({ length: Math.max(0, totalPages - 1) }, (_, index) =>
      api(`/appointments/mine?page=${index + 2}&limit=100`)
    )
  );

  return [
    ...(firstPage.items || []),
    ...remainingPages.flatMap((page) => page.items || []),
  ].sort((a, b) => new Date(a.startUtc) - new Date(b.startUtc));
}

export default function Appointments() {
  const { user } = useAuth();
  const location = useLocation();
  const [appointments, setAppointments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [message, setMessage] = useState(location.state?.message || '');
  const [busyAction, setBusyAction] = useState('');

  const load = useCallback(async () => {
    try {
      setLoading(true);
      setError('');
      setAppointments(await loadAllAppointments());
    } catch (err) {
      setError(err.message || 'Unable to load appointments.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    load();
  }, [load]);

  async function handleAction(appointment, action) {
    const actionKey = `${appointment.id}-${action}`;

    try {
      setBusyAction(actionKey);
      setError('');
      setMessage('');

      const updated = await api(`/appointments/${appointment.id}/${action}`, {
        method: 'POST',
      });

      setAppointments((current) =>
        current.map((item) =>
          item.id === appointment.id ? { ...item, status: updated.status } : item
        )
      );
      setMessage(`${appointment.reference} is now ${updated.status}.`);
    } catch (err) {
      setError(err.message || 'Unable to update this appointment.');
      await load();
    } finally {
      setBusyAction('');
    }
  }

  if (loading) {
    return <main className="container"><p>Loading appointments...</p></main>;
  }

  return (
    <main className="container">
      <h1>{user?.role === 'Clinician' ? 'Clinician appointments' : 'My appointments'}</h1>
      <p>
        {user?.role === 'Clinician'
          ? 'Confirm and manage visits for your slots.'
          : 'Follow your visit status or cancel before check-in.'}
      </p>

      {message && <p className="success appointment-feedback">{message}</p>}
      {error && (
        <div className="appointment-feedback">
          <p className="error" role="alert">{error}</p>
          <button className="btn btn-light" type="button" onClick={load}>Try again</button>
        </div>
      )}

      {appointments.length === 0 ? (
        <section className="card appointment-message-card">
          <h2>No appointments yet</h2>
          <p>
            {user?.role === 'Clinician'
              ? 'Patient bookings for your slots will appear here.'
              : 'Choose a clinician and an available slot to book your first visit.'}
          </p>
          {user?.role === 'Patient' && (
            <Link className="btn" to="/clinicians">Find a clinician</Link>
          )}
        </section>
      ) : (
        <div className="grid appointment-grid">
          {appointments.map((appointment) => (
            <AppointmentCard
              key={appointment.id}
              appointment={appointment}
              role={user?.role}
              onAction={handleAction}
              busyAction={busyAction}
            />
          ))}
        </div>
      )}
    </main>
  );
}
