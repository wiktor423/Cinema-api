    import { useState, useEffect } from "react";
    import { useParams, useNavigate } from "react-router-dom";
    import api from "../api";


    const Reservation = () => {
        const { seatId, sessionId } = useParams();
        const navigate = useNavigate();

        const [details, SetDetails] = useState(null);
        const [error, setError] = useState(null);
        const [loading, setLoading] = useState(true);
        const [concurrencyError, setConcurrencyError] = useState(false);

        useEffect(() => {
            const fetchReservation = async () =>{
                try{
                        const response = await api.get(`reservations/${seatId}/${sessionId}`);
                        console.log("API Response:", response); 
                        SetDetails(response.data);
                    }
                    catch(err){
                        setError("Failed to load reservation details");
                        console.error(err);
                    }
                    finally{
                        setLoading(false);
                    }
                };
                
            fetchReservation();
        },[seatId,sessionId]);

        const handleSubmit = async (e) =>{
            e.preventDefault();
            
            try{
                const payload = {
                    sessionId: parseInt(details.sessionId), 
                    seatId: parseInt(details.seatId), 
                    userId: details.userId  
                };

                await api.post(`/reservations`, payload);
                alert("Reservation created successfully!");
                navigate(`/cinemas`)
            }
            catch(err){
                if (err.response && err.response.status === 409) {
                    setConcurrencyError(true);
                    setError(err.response.data.message || "Someone else has reserved this seat.");
                } 
                else {
                    setError("Failed to make a reservation.");
                }
            }
        };

        if (loading) return <div>Loading...</div>;

        return (
            <div>
                <h3>Do you want to confirm your reservation for this movie?</h3> 
                <h5>Reservation Summary:</h5>
                <p><strong>Movie:</strong> {details.session?.filmTitle}</p>
                <p><strong>Time:</strong> {details.session?.startTime ? new Date(details.session.startTime).toLocaleString() : 'N/A'}</p>
                <p><strong>Seat Coordinates:</strong> Row {details.seat?.xcoordinate}, Seat {details.seat?.ycoordinate}</p>
                <form onSubmit={handleSubmit}>
                    <button type="submit" className="btn btn-info">Confirm reservation</button>
                </form>
                {error && <p className="text-danger">{error}</p>}
            </div>
        );
    
    }; 

    export default Reservation;