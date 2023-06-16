import React, { useState } from 'react';
import icon from '../Utils/netcompany_logo.svg';

const Navbar = () => {

    const navbarStyle = {
        backgroundColor: '#040038',
        padding: '8px 16px',
    };

    const textStyle = {
        color: '#F5F5F5',
    };

    return (
        <> 
            <nav className="navbar navbar-dark" style={navbarStyle}>
            <div className="col-3">
                <a className="navbar-brand" href="#" Document Health Evaluation>
                    <img src={icon} width="50%" height="30" alt="company logo"></img>
                    </a>
            </div>
            <div className="col-6 d-flex justify-content-center">
                <span style={textStyle} className="navbar-text text-center">
                    <h2>Document Health Evaluation</h2>
                    </span>
            </div>
            <div className="col-3"></div>
            </nav>
        </>
    );
};

export default Navbar;