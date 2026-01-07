import { useState, useEffect } from "react";
import { Link } from "react-router-dom"; // Removed useNavigate as it wasn't used
import api from '../api';

const UserList = () => {
    const [users, setUsers] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    useEffect(() => {
        const fetchUsers = async () => {
            try {
                const response = await api.get("/adminusers/getusers");
                setUsers(response.data);
            } catch (err) {
                setError("Failed to load list of accounts");
            } finally {
                setLoading(false);
            }
        };

        fetchUsers();
    }, []);

    if (loading) return <p>Loading users...</p>;
    if (error) return <p className="text-danger">{error}</p>;

    return (
        <div className="container mt-4">
            <h1>Users</h1>
            <ul className="list-group">
                {users.map((user) => (
                    <li key={user.id} className="list-group-item d-flex justify-content-between align-items-center">
                        <div>
                            <strong>{user.email}</strong>
                            <br />
                            <span className="text-muted">
                                {user.firstName} {user.lastName}
                            </span>
                        </div>
                        <Link to={`/users/edit/${user.id}`} className="btn btn-primary btn-sm">
                            Edit
                        </Link>
                    </li>
                ))}
            </ul>
        </div>
    );
};

export default UserList;