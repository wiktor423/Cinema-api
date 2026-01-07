import 'bootstrap/dist/css/bootstrap.min.css'; 
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';

// Pages
import Home from './pages/Home';
import Login from './pages/Login';
import Register from './pages/Register';
import Cinemas from './pages/Cinemas';
import Sessions from './pages/Sessions';
import CreateSession from "./pages/CreateSession";
import UserList from "./pages/UserList";
import UserEdit from "./pages/UserEdit"; // IMPORT THE NEW PAGE

// Components & Context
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
            {/* Public Routes */}
            <Route path="/" element={<Home />} />
            <Route path="/login" element={<Login />} />
            <Route path="/register" element={<Register />} />
            <Route path="/cinemas" element={<Cinemas />} />
            <Route path="/cinemas/:id/sessions" element={<Sessions />} />
            
            {/* Protected Routes (Admin Only) */}
            
            {/* 1. User List */}
            <Route
              path="/users" 
              element={
                <RoleProtectedRoute roles={["Admin"]}>
                  <UserList />
                </RoleProtectedRoute>
              }
            />

            {/* 2. User Edit (New) */}
            <Route
              path="/users/edit/:id"
              element={
                <RoleProtectedRoute roles={["Admin"]}>
                  <UserEdit />
                </RoleProtectedRoute>
              }
            />

            {/* 3. Create Session */}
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