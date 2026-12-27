export default function SearchBar({ value, onChange }) {
    return (
        <div className="clinician-search">
            <label htmlFor="clinician-search">Search clinician by name</label>
            <input
                id="clinician-search"
                type="search"
                placeholder="Enter clinician name..."
                value={value}
                onChange={(event) => onChange(event.target.value)}
            />
        </div>
    );
}