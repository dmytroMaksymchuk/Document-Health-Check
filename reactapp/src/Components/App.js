import React from 'react';
import Progress from "./Progress"
import Navbar from './Navbar';

const App = () => {

    return (
        <div className="d-flex h-100 flex-column">
            <Navbar />
            <Progress/>
        </div>
    );
    
}

export default App