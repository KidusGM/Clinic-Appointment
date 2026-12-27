import { Link } from 'react-router-dom';

export default function ClinicianCard({
    clinician,
    isFavourite,
    onToggleFavourite,
}) {
    return (
        <article className="card clinician-card">
            <div className="clinician-card-header">
                <div>
                    <h2>{clinician.name}</h2>
                    <p className="clinician-speciality">{clinician.speciality}</p>
                </div>

                <button
                    type="button"
                    className="btn btn-light"
                    onClick={() => onToggleFavourite(clinician.id)}
                    aria-label={isFavourite ? 'Remove from favourites' : 'Add to favourites'}
                >
                    {isFavourite ? '♥' : '♡'}
                </button>
            </div>

            <p><strong>Clinic:</strong> {clinician.clinicName}</p>
            <p><strong>Area:</strong> {clinician.area}</p>

            <Link className="btn clinician-details-link" to={`/clinicians/${clinician.id}`}>
                View details
            </Link>
        </article>
    );
}