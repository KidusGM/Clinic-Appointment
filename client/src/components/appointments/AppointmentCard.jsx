const clinicianActions = {
  Requested: [
    { label: 'Confirm', action: 'confirm' },
    { label: 'Cancel', action: 'cancel', danger: true },
  ],
  Confirmed: [
    { label: 'Check in', action: 'check-in' },
    { label: 'No-show', action: 'no-show' },
    { label: 'Cancel', action: 'cancel', danger: true },
  ],
  CheckedIn: [{ label: 'Complete', action: 'complete' }],
  Completed: [],
  Cancelled: [],
  NoShow: [],
};

function allowedActions(appointment, role) {
  if (role === 'Clinician') return clinicianActions[appointment.status] || [];

  if (role === 'Patient' && ['Requested', 'Confirmed'].includes(appointment.status)) {
    return [{ label: 'Cancel appointment', action: 'cancel', danger: true }];
  }

  return [];
}

export default function AppointmentCard({ appointment, role, onAction, busyAction }) {
  const actions = allowedActions(appointment, role);
  const time = new Intl.DateTimeFormat('en-ET', {
    dateStyle: 'full',
    timeStyle: 'short',
    timeZone: 'Africa/Addis_Ababa',
  }).format(new Date(appointment.startUtc));

  return (
    <article className="card appointment-card">
      <div className="appointment-card-header">
        <div>
          <p className="appointment-reference">{appointment.reference}</p>
          <h2>{appointment.clinicianName}</h2>
        </div>
        <span className={`status-badge status-${appointment.status.toLowerCase()}`}>
          {appointment.status}
        </span>
      </div>

      <p><strong>Area:</strong> {appointment.clinicArea}</p>
      <p><strong>Time:</strong> {time} (Addis Ababa)</p>

      {actions.length > 0 ? (
        <div className="appointment-actions">
          {actions.map(({ label, action, danger }) => (
            <button
              key={action}
              type="button"
              className={`btn${danger ? ' btn-danger' : ''}`}
              disabled={Boolean(busyAction)}
              onClick={() => onAction(appointment, action)}
            >
              {busyAction === `${appointment.id}-${action}` ? 'Working...' : label}
            </button>
          ))}
        </div>
      ) : (
        <p className="appointment-no-actions">No actions available for this status.</p>
      )}
    </article>
  );
}
