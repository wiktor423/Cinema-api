import 'bootstrap/dist/css/bootstrap.min.css'; 
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';

import Home from './pages/Home';
import Login from './pages/Login';
import Register from './pages/Register';
import Cinemas from './pages/Cinemas';
import Sessions from './pages/Sessions';
import Auditoriums from './pages/Auditorium';
import CreateSession from "./pages/CreateSession";
import UserList from "./pages/UserList";
import UserEdit from "./pages/UserEdit"; 
import Reservation from "./pages/Reservation"
import ReservationList from "./pages/ReservationList"


import { AuthProvider } from "./context/AuthContext";
import RoleProtectedRoute from "./components/RoleProtectedRoute";
import Navbar from "./components/Navbar";

function App() {
  return (
    <AuthProvider>
      <Router>
        <Navbar/>
        <div className="container mt-4">
          <Routes>
            <Route path="/" element={<Home />} />
            <Route path="/login" element={<Login />} />
            <Route path="/register" element={<Register />} />
            <Route path="/cinemas" element={<Cinemas />} />
            <Route path="/reservations/mine" element={<ReservationList />} />
            <Route path="/cinemas/:id/sessions" element={<Sessions />} />
            <Route path="/auditorium/:auditoriumId/sessions/:sessionId" element={<Auditoriums/>} />
            <Route path="/reserve/:sessionId/:seatId" element={<Reservation />} />
            
            <Route
              path="/users" 
              element={
                <RoleProtectedRoute roles={["Admin"]}>
                  <UserList />
                </RoleProtectedRoute>
              }
            />

            <Route
              path="/users/edit/:id"
              element={
                <RoleProtectedRoute roles={["Admin"]}>
                  <UserEdit />
                </RoleProtectedRoute>
              }
            />

            <Route 
              path="/cinemas/:id/create-session" 
              element={
                 <RoleProtectedRoute roles={["Admin"]}>
                    <CreateSession />
                 </RoleProtectedRoute>
              } 
            />
          </Routes>
        </div>
      </Router>
    </AuthProvider>
  );
}

export default App;