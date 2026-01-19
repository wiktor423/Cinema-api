import { useState, useEffect, useContext } from "react";
import { AuthContext } from "../context/AuthContext";
import { useParams, Link } from "react-router-dom";
import RoleProtectedRoute from "../components/RoleProtectedRoute";
import api from "../api";

const Sessions = () => {
  const { id } = useParams(); 
  const { user } = useContext(AuthContext);

  const [sessions, setSessions] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const isAdmin = user && user.roles.includes("Admin");

  useEffect(() => {
    const fetchSessions = async () => {
      try {
        const response = await api.get(`/cinemas/${id}/sessions`);
        setSessions(response.data);
      } catch (err) {
        console.error(err);
        setError("Failed to load sessions");
      } finally {
        setLoading(false);
      }
    };

    fetchSessions();
  }, [id]);

  const handleDelete = async (sessionId) => {
  if (!window.confirm("Are you sure you want to delete this session?")) return;

  try {
    await api.delete(`/sessions/${sessionId}`);

    setSessions(prev =>
      prev.filter(session => session.id !== sessionId)
    );
  } catch (err) {
    alert("Failed to delete session");
    console.error(err);
  }
};


  if (loading) return <p>Loading sessions...</p>;
  if (error) return <p>{error}</p>;
  if (sessions.length === 0) return <p>No sessions found.</p>;

 return (
  <div>
    <h2>Sessions for Cinema #{id}</h2>

    <ul className="list-group">
      {sessions.map((session) => {

        return (
          <li
            key={session.id}
            className="list-group-item d-flex justify-content-between align-items-center"
          >
            <div>
              <strong>{session.filmTitle}</strong> —{" "}
              {new Date(session.startTime).toLocaleString()}
            </div>

            <div>
              <Link
                to={`/auditorium/${session.auditoriumId}/sessions/${session.id}`}
                className="btn btn-info"
              >
                Make a Reservation
              </Link>
            </div>

            {isAdmin && (
              <button
                className="btn btn-danger btn-sm"
                onClick={() => handleDelete(session.id)}
              >
                Delete
              </button>
            )}
          </li>
        );
      })}
    </ul>

    <br />

    {isAdmin && (
      <div className="col-12">
        <Link
          to={`/cinemas/${id}/create-session`}
          className="btn btn-primary"
        >
          Create a new Session
        </Link>
      </div>
    )}
  </div>
);

};

export default Sessions;
