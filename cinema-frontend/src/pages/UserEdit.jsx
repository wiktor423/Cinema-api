import { useState, useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import api from "../api";

const UserEdit = () => {
    const { id } = useParams();
    const navigate = useNavigate();

    const [formData, setFormData] = useState({
        id: "",
        firstName: "",
        lastName: "",
        email: "",
        phoneNumber: "",
        concurrencyStamp: "" 
    });

    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [concurrencyError, setConcurrencyError] = useState(false);

    useEffect(() => {
        const fetchUser = async () => {
            try {
                const response = await api.get(`/adminusers/${id}`);
                setFormData(response.data);
            } catch (err) {
                setError("Failed to load user data.");
            } finally {
                setLoading(false);
            }
        };
        fetchUser();
    }, [id]);

    const handleChange = (e) => {
        setFormData({ ...formData, [e.target.name]: e.target.value });
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError(null);
        setConcurrencyError(false);

        try {
            await api.put(`/adminusers/${id}`, formData);
            navigate("/users"); 
        } catch (err) {
            if (err.response && err.response.status === 409) {
                setConcurrencyError(true);
                setError(err.response.data.message || "Data has changed. Please reload.");
            } else {
                setError("Failed to update user.");
            }
        }
    };

    const handleReload = () => {
        window.location.reload();
    };

    if (loading) return <p>Loading user details...</p>;

    return (
        <div className="container mt-4">
            <h2>Edit User</h2>
            
            {error && <div className="alert alert-danger">{error}</div>}

            {concurrencyError && (
                <div className="alert alert-warning">
                    <p>
                        <strong>Conflict Detected:</strong> Someone else modified this user while you were editing. 
                        Your changes cannot be saved to prevent overwriting their work.
                    </p>
                    <button onClick={handleReload} className="btn btn-warning">
                        Reload Updated Data
                    </button>
                </div>
            )}

            {!concurrencyError && (
                <form onSubmit={handleSubmit}>
                    <div className="mb-3">
                        <label className="form-label">First Name</label>
                        <input
                            type="text"
                            className="form-control"
                            name="firstName"
                            value={formData.firstName}
                            onChange={handleChange}
                            required
                        />
                    </div>

                    <div className="mb-3">
                        <label className="form-label">Last Name</label>
                        <input
                            type="text"
                            className="form-control"
                            name="lastName"
                            value={formData.lastName}
                            onChange={handleChange}
                            required
                        />
                    </div>

                    <div className="mb-3">
                        <label className="form-label">Email</label>
                        <input
                            type="email"
                            className="form-control"
                            name="email"
                            value={formData.email}
                            onChange={handleChange}
                            required
                        />
                    </div>

                    <div className="mb-3">
                        <label className="form-label">Phone Number</label>
                        <input
                            type="text"
                            className="form-control"
                            name="phoneNumber"
                            value={formData.phoneNumber || ""}
                            onChange={handleChange}
                        />
                    </div>

                    <button type="submit" className="btn btn-success me-2">Save Changes</button>
                    <button type="button" className="btn btn-secondary" onClick={() => navigate("/users")}>Cancel</button>
                </form>
            )}
        </div>
    );
};

export default UserEdit;