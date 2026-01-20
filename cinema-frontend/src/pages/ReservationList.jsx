import { useState, useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import api from "../api";

const ReservationList = () =>{
    const [reservations, setReservations] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    useEffect(() => {
        const getReservations = async () => {
            try {
                const response = await api.get("reservations/mine");
                setReservations(response.data);
            } catch (err) {
                console.error(err);
                setError("Failed to retrieve the list of reservations");
            } finally {
                setLoading(false);
            }
        };
        getReservations();
    }, []);

    if (loading) return <div className="text-center mt-5">Loading...</div>;
    if (error) return <div className="alert alert-danger mt-5">{error}</div>;

    return(
        <div className="container mt-4">
            <h1 className="mb-4">List of your reservations</h1>
            
            {reservations && reservations.length > 0 ? (
                <div className="row">
                    {reservations.map((res) => (
                        <div key={res.reservationId} className="col-md-6 mb-3">
                            <div className="card shadow-sm">
                                <div className="card-body">
                                    <h5 className="card-title">{res.filmTitle}</h5>
                                    <h6 className="card-subtitle mb-2 text-muted">
                                        {new Date(res.startTime).toLocaleString()}
                                    </h6>
                                    <p className="card-text">
                                        <strong>Row:</strong> {res.xCoordinate} <br />
                                        <strong>Seat:</strong> {res.yCoordinate}
                                    </p>
                                </div>
                            </div>
                        </div>
                    ))}
                </div>
            ) : (
                <div className="alert alert-info">
                    You have no active reservations.
                </div>
            )}
        </div>
    );
};

export default ReservationList;
