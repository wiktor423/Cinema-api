import { useContext } from "react";
import { Link, useNavigate } from "react-router-dom";
import { AuthContext } from "../context/AuthContext";


const Navbar = () => {
  const { user, logout } = useContext(AuthContext);
  const navigate = useNavigate();

  const handleLogout = async () => {
    await logout();
    navigate("/login");
  };

  return (
    <nav className="navbar navbar-expand-lg navbar-dark bg-dark">
      <div className="container">
        <Link className="navbar-brand" to="/">CinemaApp</Link>
        <div className="navbar-nav">
          <Link className="nav-link" to="/">Home</Link>

          {!user.isAuthenticated && (
            <>
              <Link className="nav-link" to="/login">Login</Link>
              <Link className="nav-link" to="/register">Register</Link>
            </>
          )}

          {user.isAuthenticated && (
            <>
              <Link className="nav-link" to="/cinemas">Cinemas</Link>
              <Link className="nav-link" to="/reservations/mine">My Reservations</Link>
              {user.roles.includes("Admin") && (
                <Link className="nav-link" to="/users">Users</Link>
              )}
              <button
                className="btn btn-outline-light ms-2"
                onClick={handleLogout}
              >
                Logout
              </button>
            </>
          )}
        </div>
      </div>
    </nav>
  );
};

export default Navbar;
