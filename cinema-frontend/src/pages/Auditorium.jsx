import { useState, useEffect } from "react";
import { useParams } from "react-router-dom";
import api from "../api";

const Auditoriums = () => {
    const { auditoriumId, sessionId } = useParams();

    const [seatMap, setSeatMap] = useState(null); 
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    useEffect(() => {
        const fetchSeatData = async () => {
            setLoading(true);
            try {
                const response = await api.get(`/auditoriums/${auditoriumId}/sessions/${sessionId}`);
                setSeatMap(response.data); 
                setError(null);
            } catch (err) {
                console.error("Fetch error:", err);
                setError("Failed to load the seat map. Please try again.");
            } finally {
                setLoading(false);
            }
        };

        if (sessionId) {
            fetchSeatData();
        }
    }, [auditoriumId, sessionId]);

    if (loading) return <div className="container mt-5">Loading seat map...</div>;
    if (error) return <div className="container mt-5 alert alert-danger">{error}</div>;

    if (!seatMap || !seatMap.seats || seatMap.seats.length === 0) {
        return <div className="container mt-5">No layout found for this auditorium.</div>;
    }

    return (
        <div className="container mt-4">
            {/* Display the Auditorium Name from the API */}
            <h1>{seatMap.auditoriumName} - Seat Selection</h1>
            
            <div className="d-flex justify-content-center mt-4">
                <div 
                    style={{ 
                        display: "grid", 
                        gridTemplateColumns: `repeat(${seatMap.seatsPerRow}, 1fr)`, 
                        gap: "15px",
                        maxWidth: "100%"
                    }}
                >
                    {seatMap.seats.map((seat) => (
                        <div 
                            key={seat.id} 
                            className={`p-2 border rounded ${seat.isReserved ? 'bg-danger text-white' : 'bg-success text-white'}`}
                            style={{ 
                                cursor: seat.isReserved ? 'not-allowed' : 'pointer', 
                                textAlign: 'center',
                                minWidth: '60px' // Ensures seats don't get too squished
                            }}
                            title={`Row: ${seat.xcoordinate}, Seat: ${seat.ycoordinate}`}
                        >
                            <small>{seat.xcoordinate}-{seat.ycoordinate}</small>
                        </div>
                    ))}
                </div>
            </div>
        </div>
    );
};

export default Auditoriums;