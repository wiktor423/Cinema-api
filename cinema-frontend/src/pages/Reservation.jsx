import { useState, useEffect } from "react";
import { useParams } from "react-router-dom";
import api from "../api";


const Reservation = () => {
    const { seatId, sessionId } = useParams();

    const [details, SetDetails] = useState([]);
    const [error, setError] = useState(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
      const fetchReservation = async () =>{
         try{
                const response = await api.get(`reservations/${seatId}/${sessionId}`);
                SetDetails(response);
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

    };

   return(
    <div>
        <h3>Do you want to confirm your reservation for this movie?</h3>
    </div>
   ); 
}; 

export default Reservation;