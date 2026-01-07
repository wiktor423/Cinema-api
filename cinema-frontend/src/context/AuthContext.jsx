import { createContext, useState, useEffect } from "react";
import api from "../api";

export const AuthContext = createContext();

export const AuthProvider = ({ children }) => {
  const [user, setUser] = useState({
    isAuthenticated: false,
    userName: null,
    roles: []
  });
  
  const [loading, setLoading] = useState(true);

  const fetchUser = async () => {
    try {
      const res = await api.get("auth/me");
      setUser({
        isAuthenticated: true,
        userName: res.data.userName,
        roles: res.data.roles
      });
    } catch (err) {
      console.error("Auth check failed:", err);
      setUser({ isAuthenticated: false, userName: null, roles: [] });
    } finally {
      setLoading(false); 
    }
  };

  const logout = async () => {
    try {
      await api.post("/auth/logout");
    } catch (err) {
      console.error(err);
    } finally {
      setUser({ isAuthenticated: false, userName: null, roles: [] });
    }
  };

  useEffect(() => {
    fetchUser();
  }, []);

  return (
    <AuthContext.Provider value={{ user, fetchUser, logout, loading }}>
      {!loading && children} 
    </AuthContext.Provider>
  );
};