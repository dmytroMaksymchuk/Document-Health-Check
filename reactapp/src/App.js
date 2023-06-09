import React, { useState, useEffect } from 'react';
import parse from 'html-react-parser'
import DragDropFile from "./DragDropFile"
import Progress from "./Progress"
import StartPage from './StartPage/index';
import Navbar from './Navbar/index';

const App = () => {

    const [modules, setModules] = useState([])
    const [error, setError] = useState([])
    const [moduleResponse, setModuleResponse] = useState([])

    useEffect(() => {
        setError(null);
        setModuleResponse(null);
        fetch('/api/module', {
            method: 'GET'
        }).then(res => res.json())
          .then(data => {setModules(data)});
    }, [])

    const handleError = (res) => {
       let status = res.status
       if (status !== 200) {
        res.text().then((err) => setError(err))
       } else {
        setError(null);
        return res.json()
       }
    }

    const resetHooks = () => {
        setError(null);
        setModuleResponse(null);
    }
    const handleBody = (data) => {
        if (data === undefined) {
            return
        }
        let subModules = data['subModules']
        for (const a of subModules) {
            if (a['response'] !== null)
                setModuleResponse(parse(a['response']))
        }
    }

    const handleSubmit = (event) => {
        event.preventDefault();
        
        // Reset hook variables
        resetHooks();

        let body = new FormData()
        let file = event.target.file.files[0];
        
        let weight1 = event.target.weight1.value;
        let module1 = event.target.module1.value;

        let moduleWeights = {}
        moduleWeights[module1] = weight1;
        
        body.set('file', file);
        body.set('moduleWeights', JSON.stringify(moduleWeights));

        fetch('/api/document', {
            method: 'POST',
            body: body
        }).then((res) => handleError(res))
          .then((res) => handleBody(res));
    }


    return (
        <div className="h-100">
            <Navbar/>
            <StartPage/>
        </div>
    );
    
}

export default App