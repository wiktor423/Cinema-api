import { useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import api from "../api";

const CreateSession = () => {
  const { id: cinemaId } = useParams(); 
  const [filmTitle, setFilmTitle] = useState("");
  const [startDate, setStartDate] = useState("");

  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (!filmTitle || !startDate) {
      alert("Please fill all fields");
      return;
    }

    try {
      const session = {
        FilmTitle: filmTitle,
        StartTime: new Date(startDate) 
      };

      await api.post(`/sessions/create?cinemaId=${cinemaId}`, session);
      alert("Session created successfully!");
      setFilmTitle("");
      setStartDate("");
      navigate(`/cinemas/${cinemaId}/sessions`)
      
    } catch (err) {
      console.error(err);
      alert("Error creating session: " + (err.response?.data || err.message));
    }
  };

  return (
    <div className="container mt-5">
      <h2>Create Session</h2>
      <form onSubmit={handleSubmit} className="row g-3">
        <div className="col-md-6">
          <input
            type="text"
            className="form-control"
            placeholder="Film Title"
            value={filmTitle}
            onChange={(e) => setFilmTitle(e.target.value)}
          />
        </div>
        <div className="col-md-6">
          <input
            type="datetime-local"
            className="form-control"
            placeholder="Start Time"
            value={startDate}
            onChange={(e) => setStartDate(e.target.value)}
          />
        </div>
        <div className="col-12">
          <button type="submit" className="btn btn-primary">
            Create Session
          </button>
        </div>
      </form>
    </div>
  );
};

export default CreateSession;
