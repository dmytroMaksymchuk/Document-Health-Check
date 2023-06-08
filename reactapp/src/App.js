import React, { useState, useEffect } from 'react';
import parse from 'html-react-parser'
import DragDropFile from "./DragDropFile"
import Progress from "./Progress"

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
        <div>
            <div>
                <h1>Available Modules</h1>
                <h4>{error}</h4>
                <ul>
                    {modules.map((module) => <li>{module.name}</li>)}
                </ul>
            </div>
            <div id = "divRead">
                <form onSubmit={handleSubmit}>
                    <input type="file" name="file" required/>
                    <input type="text" name="module1" placeholder="Module name" required/>
                    <input type="number" name="weight1" placeholder="Module weight" required/>
                    <button type="Submit" className="btn btn-primary">Send</button>
                </form>
            </div>
            <div>
                {moduleResponse}
            </div>
            <br/>
            <DragDropFile />
            
        </div>
    );
    
}

export default App