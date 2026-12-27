
import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { api } from '../api/client.js';

export default function ClinicianDetails() {
    const { id } = useParams();

    const [clinician, setClinician] = useState(null);
    const [slots, setSlots] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState('');

    useEffect(() => {
        let active = true;

        async function loadDetails() {
            try {
                setLoading(true);
                setError('');

                const [clinicianData, firstPage] = await Promise.all([
                    api(`/clinicians/${id}`),
                    api(`/slots?clinicianId=${id}&page=1&limit=100`)
                ]);

                const totalPages = Math.ceil(firstPage.total / firstPage.limit);

                const remainingPages = await Promise.all(
                    Array.from(
                        { length: Math.max(0, totalPages - 1) },
                        (_, index) =>
                            api(`/slots?clinicianId=${id}&page=${index + 2}&limit=100`)
                    )
                );

                const allSlots = [
                    ...(firstPage.items || []),
                    ...remainingPages.flatMap(page => page.items || [])
                ].sort(
                    (a, b) => new Date(a.startUtc) - new Date(b.startUtc)
                );

                if (active) {
                    setClinician(clinicianData);
                    setSlots(allSlots);
                }
            } catch (err) {
                if (active) {
                    setError(err.message || 'Unable to load clinician details.');
                }
            } finally {
                if (active) setLoading(false);
            }
        }

        loadDetails();

        return () => {
            active = false;
        };
    }, [id]);

    const formatDate = (date) =>
        new Intl.DateTimeFormat('en-ET', {
            dateStyle: 'full',
            timeStyle: 'short',
            timeZone: 'Africa/Addis_Ababa'
        }).format(new Date(date));

    if (loading) {
        return <main className="container"><p>Loading clinician details...</p></main>;
    }

    if (error) {
        return (
            <main className="container">
                <p className="error">{error}</p>
                <Link to="/clinicians">Back to clinicians</Link>
            </main>
        );
    }

    if (!clinician) {
        return <main className="container"><p>Clinician not found.</p></main>;
    }

    return (
        <main className="container">
            <Link to="/clinicians">← Back to clinicians</Link>

            <section className="card clinician-details">
                <h1>{clinician.name}</h1>
                <p><strong>Speciality:</strong> {clinician.speciality}</p>
                <p><strong>Clinic:</strong> {clinician.clinicName}</p>
                <p><strong>Area:</strong> {clinician.area}</p>
            </section>

            <section className="available-slots">
                <h2>Available Appointment Slots</h2>
                <p>All appointment times are shown in Addis Ababa time.</p>

                {slots.length === 0 ? (
                    <p>No appointment slots are currently available.</p>
                ) : (
                    <div className="grid">
                        {slots.map(slot => (
                            <article className="card" key={slot.id}>
                                <h3>{formatDate(slot.startUtc)}</h3>
                                <p>Duration: {slot.durationMin} minutes</p>

                                <Link
                                    className="btn"
                                    to={`/book/${slot.id}`}
                                >
                                    Book this slot
                                </Link>
                            </article>
                        ))}
                    </div>
                )}
            </section>
        </main>
    );
}
