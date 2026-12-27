import { useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { api } from '../api/client.js';
import { useAuth } from '../hooks/useAuth.js';

const errorMessages = {
  SLOT_TAKEN: 'This slot was just taken by another patient. Please choose another slot.',
  SLOT_IN_PAST: 'This slot is in the past. Please choose a future slot.',
  SLOT_NOT_FOUND: 'This slot no longer exists. Please choose another slot.',
  NOT_YOUR_APPOINTMENT: 'Only patients can book an appointment.',
};

export default function BookAppointment() {
  const { slotId } = useParams();
  const { user } = useAuth();
  const navigate = useNavigate();
  const [reason, setReason] = useState('');
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  const numericSlotId = Number(slotId);
  const validSlot = Number.isInteger(numericSlotId) && numericSlotId > 0;

  async function submit(event) {
    event.preventDefault();
    setError('');

    if (!validSlot) {
      setError('This booking link is not valid. Please choose a slot again.');
      return;
    }

    if (reason.length > 280) {
      setError('Reason must be 280 characters or less.');
      return;
    }

    try {
      setSubmitting(true);
      const appointment = await api('/appointments', {
        method: 'POST',
        body: {
          slotId: numericSlotId,
          reason: reason.trim() || null,
        },
      });

      navigate('/appointments', {
        replace: true,
        state: {
          message: `Appointment ${appointment.reference} requested. The clinician still needs to confirm it.`,
        },
      });
    } catch (err) {
      setError(errorMessages[err.code] || err.message || 'Unable to book this appointment.');
    } finally {
      setSubmitting(false);
    }
  }

  if (user?.role !== 'Patient') {
    return (
      <main className="container">
        <section className="card appointment-message-card">
          <h1>Patients only</h1>
          <p>Clinicians cannot book appointments from this page.</p>
          <Link className="btn" to="/appointments">View appointments</Link>
        </section>
      </main>
    );
  }

  return (
    <main className="container">
      <Link to="/clinicians">← Back to clinicians</Link>
      <h1>Book appointment</h1>
      <p>Confirm this slot and add an optional reason for your visit.</p>

      <form className="form card appointment-form" onSubmit={submit}>
        <p><strong>Selected slot:</strong> #{slotId}</p>

        <label>
          Reason for visit <span>(optional)</span>
          <textarea
            value={reason}
            maxLength={280}
            rows={5}
            onChange={(event) => setReason(event.target.value)}
            placeholder="Example: headache and fever for two days"
          />
        </label>
        <p className="character-count">{reason.length}/280 characters</p>

        {error && <p className="error" role="alert">{error}</p>}

        <button className="btn" type="submit" disabled={submitting || !validSlot}>
          {submitting ? 'Booking...' : 'Confirm booking'}
        </button>
      </form>
    </main>
  );
}
