import { useEffect, useMemo, useState } from 'react';
import { api } from '../api/client.js';
import ClinicianCard from '../components/clinicians/ClinicianCard.jsx';
import SearchBar from '../components/clinicians/SearchBar.jsx';
import Filters from '../components/clinicians/Filters.jsx';

const FAVOURITES_KEY = 'clinic.favouriteClinicians';

function readFavourites() {
    try {
        const saved = JSON.parse(localStorage.getItem(FAVOURITES_KEY) || '[]');
        return Array.isArray(saved) ? saved : [];
    } catch {
        return [];
    }
}

export default function Clinicians() {
    const [clinicians, setClinicians] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState('');

    const [search, setSearch] = useState('');
    const [speciality, setSpeciality] = useState('');
    const [area, setArea] = useState('');
    const [favouritesOnly, setFavouritesOnly] = useState(false);
    const [favourites, setFavourites] = useState(readFavourites);

    useEffect(() => {
        let active = true;

        async function loadClinicians() {
            try {
                setLoading(true);
                setError('');

                const firstPage = await api('/clinicians?page=1&limit=100');
                const totalPages = Math.ceil(firstPage.total / firstPage.limit);

                const remainingPages = await Promise.all(
                    Array.from(
                        { length: Math.max(0, totalPages - 1) },
                        (_, index) =>
                            api(`/clinicians?page=${index + 2}&limit=100`)
                    )
                );

                const allClinicians = [
                    ...(firstPage.items || []),
                    ...remainingPages.flatMap((page) => page.items || []),
                ];

                if (active) {
                    setClinicians(allClinicians);
                }
            } catch (err) {
                if (active) {
                    setError(err.message || 'Unable to load clinicians.');
                }
            } finally {
                if (active) {
                    setLoading(false);
                }
            }
        }

        loadClinicians();

        return () => {
            active = false;
        };
    }, []);

    function toggleFavourite(id) {
        setFavourites((current) => {
            const updated = current.includes(id)
                ? current.filter((item) => item !== id)
                : [...current, id];

            localStorage.setItem(FAVOURITES_KEY, JSON.stringify(updated));
            return updated;
        });
    }

    const specialities = useMemo(
        () => [...new Set(clinicians.map((c) => c.speciality).filter(Boolean))].sort(),
        [clinicians]
    );

    const areas = useMemo(
        () => [...new Set(clinicians.map((c) => c.area).filter(Boolean))].sort(),
        [clinicians]
    );

    const filteredClinicians = useMemo(() => {
        return clinicians.filter((clinician) => {
            const matchesName = (clinician.name || '')
                .toLowerCase()
                .includes(search.trim().toLowerCase());

            const matchesSpeciality =
                !speciality || clinician.speciality === speciality;

            const matchesArea = !area || clinician.area === area;

            const matchesFavourite =
                !favouritesOnly || favourites.includes(clinician.id);

            return (
                matchesName &&
                matchesSpeciality &&
                matchesArea &&
                matchesFavourite
            );
        });
    }, [clinicians, search, speciality, area, favouritesOnly, favourites]);

    return (
        <main className="container">
            <h1>Find a Clinician</h1>
            <p>Browse clinicians and find the right specialist for your visit.</p>

            <div className="clinician-controls">
                <SearchBar value={search} onChange={setSearch} />

                <Filters
                    specialities={specialities}
                    areas={areas}
                    selectedSpeciality={speciality}
                    selectedArea={area}
                    onSpecialityChange={setSpeciality}
                    onAreaChange={setArea}
                    favouritesOnly={favouritesOnly}
                    onFavouritesChange={setFavouritesOnly}
                />
            </div>

            {loading && <p>Loading clinicians...</p>}

            {error && <p className="error">{error}</p>}

            {!loading && !error && filteredClinicians.length === 0 && (
                <p>No clinicians found matching your search.</p>
            )}

            {!loading && !error && filteredClinicians.length > 0 && (
                <>
                    <p className="clinician-count">
                        Showing {filteredClinicians.length} clinician(s)
                    </p>

                    <div className="grid">
                        {filteredClinicians.map((clinician) => (
                            <ClinicianCard
                                key={clinician.id}
                                clinician={clinician}
                                isFavourite={favourites.includes(clinician.id)}
                                onToggleFavourite={toggleFavourite}
                            />
                        ))}
                    </div>
                </>
            )}
        </main>
    );
}