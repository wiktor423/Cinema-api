import { useState, useEffect, useContext } from "react";
import { AuthContext } from "../context/AuthContext";
import { useParams, Link } from "react-router-dom";
import RoleProtectedRoute from "../components/RoleProtectedRoute";
import api from "../api";

const {auditoriumId, sessionId} = useParams();
const {user} = useContext(AuthContext);

const [auditotrium, getAuditorium] = setState([]);
const [reservations, setReservation] = useState([]);
const [error, setError] = useState(null);


useEffect = () =>{
    const fetchAuditorium = async() =>{
        try
        {
            const response = await api.get(`/auditoriums/${auditorumId}/sessions/${sessionId}`); 
            setReservation = response.data; 
        }catch(err){
            console.error(err); 
            setError("Failed to load the auditorium"); 
        }
    }
}
    

//get the information about the auditotrium 
//get the infomration about the reservations
//create the grid 
//each seat leads to the reservation page 