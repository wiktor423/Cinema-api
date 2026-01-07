import { useState, useEffect } from "react";
import { useNavigate, Link } from "react-router-dom";

import api from '../api' 

const Cinemas = () => {
    const [cinemas, setCinemas] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    useEffect(() => {
        const fetchCinemas = async () => {
            try{
                const response = await api.get("/cinemas/getcinemas"); 
                setCinemas(response.data);
            }
            catch(err){
                setError("Failed to load cinemas");
            }
            finally{
                setLoading(false);
            }
        };

        fetchCinemas();
    }, []);

    if(loading) return <p>Loading cinemas...</p>;
    if(error) return <p>{error}</p>;

    return (
        <div>
            <h1>Cinemas</h1>
            <ul className="list-group">
                {cinemas.map(cinema => (
                    <Link
                        key={cinema.id}
                        to={`/cinemas/${cinema.id}/sessions`}
                        className="list-group-item list-group-item-action"
                    >
                        <strong>{cinema.name}</strong>

                    </Link>
                ))}
            </ul>
        </div>
    );
};

export default Cinemas;

