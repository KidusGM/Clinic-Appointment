import { Link } from 'react-router-dom';

export default function Home() {
  return (
    <section className="hero">
      <h1>Book your clinic visit</h1>
      <p>Find a clinician in Addis Ababa and reserve a time that suits you.</p>
      <Link to="/clinicians" className="btn">Find a clinician</Link>
    </section>
  );
}
