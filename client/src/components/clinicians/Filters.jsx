export default function Filters({
    specialities,
    areas,
    selectedSpeciality,
    selectedArea,
    onSpecialityChange,
    onAreaChange,
    favouritesOnly,
    onFavouritesChange,
}) {
    return (
        <div className="clinician-filters">
            <label>
                Speciality
                <select
                    value={selectedSpeciality}
                    onChange={(event) => onSpecialityChange(event.target.value)}
                >
                    <option value="">All specialities</option>
                    {specialities.map((speciality) => (
                        <option key={speciality} value={speciality}>
                            {speciality}
                        </option>
                    ))}
                </select>
            </label>

            <label>
                Area
                <select
                    value={selectedArea}
                    onChange={(event) => onAreaChange(event.target.value)}
                >
                    <option value="">All areas</option>
                    {areas.map((area) => (
                        <option key={area} value={area}>
                            {area}
                        </option>
                    ))}
                </select>
            </label>

            <label className="favourites-filter">
                <input
                    type="checkbox"
                    checked={favouritesOnly}
                    onChange={(event) => onFavouritesChange(event.target.checked)}
                />
                Show favourites only
            </label>
        </div>
    );
}