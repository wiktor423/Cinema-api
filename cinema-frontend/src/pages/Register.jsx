import { useState } from "react";
import { useNavigate } from "react-router-dom";

import api from '../api' 

const Register = () => {
    const navigate = useNavigate();
    const [user, setUser] = useState({
        email: '', password: '', firstName: '', lastName: '', phoneNumber: ''
    });

    const handleSubmit = async (e) => {
        e.preventDefault();
        try {
            await api.post('/Auth/register', user);
            
            alert("Registration successful!");
            navigate("/login");
        } catch (err) {
            alert("Error: " + JSON.stringify(err.response.data));
        }
    };

    return (
        <div className="container mt-5">
            <h2>Create Account</h2>
            <form onSubmit={handleSubmit} className="row g-3">
                <div className="col-md-6">
                    <input className="form-control" placeholder="First Name" onChange={e => setUser({...user, firstName: e.target.value})} />
                </div>
                <div className="col-md-6">
                    <input className="form-control" placeholder="Last Name" onChange={e => setUser({...user, lastName: e.target.value})} />
                </div>
                <div className="col-12">
                    <input className="form-control" type="email" placeholder="Email" onChange={e => setUser({...user, email: e.target.value})} />
                </div>
                <div className="col-12">
                    <input className="form-control" type="password" placeholder="Password" onChange={e => setUser({...user, password: e.target.value})} />
                </div>
                <div className="col-12">
                    <input className="form-control" type="tel" placeholder="Phone Number" onChange={e => setUser({...user, phoneNumber: e.target.value})} />
                </div>
                <div className="col-12">
                    <button type="submit" className="btn btn-primary">Register</button>
                </div>
            </form>
        </div>
    );
};

export default Register;

