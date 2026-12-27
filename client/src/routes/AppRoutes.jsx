
import { Route, Routes } from 'react-router-dom';
import ProtectedRoute from '../components/ProtectedRoute.jsx';
import Home from '../pages/Home.jsx';
import Login from '../pages/Login.jsx';
import Register from '../pages/Register.jsx';
import Clinicians from '../pages/Clinicians.jsx';
import ClinicianDetails from '../pages/ClinicianDetails.jsx';
import Appointments from '../pages/Appointments.jsx';
import BookAppointment from '../pages/BookAppointment.jsx';
import NotFound from '../pages/NotFound.jsx';

export default function AppRoutes() {
    return (
        <Routes>
            <Route path="/" element={<Home />} />
            <Route path="/login" element={<Login />} />
            <Route path="/register" element={<Register />} />
            <Route path="/clinicians" element={<Clinicians />} />
            <Route path="/clinicians/:id" element={<ClinicianDetails />} />
            <Route
                path="/appointments"
                element={
                    <ProtectedRoute>
                        <Appointments />
                    </ProtectedRoute>
                }
            />
            <Route
                path="/book/:slotId"
                element={
                    <ProtectedRoute>
                        <BookAppointment />
                    </ProtectedRoute>
                }
            />
            <Route path="*" element={<NotFound />} />
        </Routes>
    );
}
