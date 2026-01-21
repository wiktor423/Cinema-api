import { useState, useEffect } from "react";
import { Link, ServerRouter } from "react-router-dom"; 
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

    const handleDelete = async (userId) =>{
        if (!window.confirm("Are you sure you want to delete this user?")) {
            return;
        }
        try{
            await api.delete(`adminusers/${userId}`);
            setUsers(currentUsers => currentUsers.filter(user => user.id !== userId));
        } catch(err){
            setError("An error occured while deleting the user");
        }
    };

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

                        <div className="d-flex gap-2"> 
                            <Link to={`/users/edit/${user.id}`} className="btn btn-primary btn-sm">
                                Edit
                            </Link>
                            <button 
                                className="btn btn-danger btn-sm"
                                onClick={() => handleDelete(user.id)}
                            >
                                Delete User
                            </button>
                        </div>
                    </li>
                ))}
            </ul>
        </div>
    );
};

export default UserList;