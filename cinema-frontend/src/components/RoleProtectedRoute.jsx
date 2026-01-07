import { useContext } from "react";
import { Navigate } from "react-router-dom";
import { AuthContext } from "../context/AuthContext";

const RoleProtectedRoute = ({ roles, children }) => {
  const { user } = useContext(AuthContext);

  if (!user.isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  if (!roles.some(r => user.roles.includes(r))) {
    return <Navigate to="/" replace />;
  }

  return children; // allowed → render page
};

export default RoleProtectedRoute;
