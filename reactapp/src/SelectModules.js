import React, {useState, useEffect} from 'react';
import {useQuery} from 'react-query'
import './SelectModules.css'
import ModuleFormField from './ModuleFormField';
const SelectModules = () => {

    const modules = useQuery(
        'modules',
        async () => {
          const response = await fetch('/api/module', { method: 'GET' });
      
          if (!response.ok) {
            throw new Error('Failed to fetch modules');
          }
      
          const data = await response.json();
          return data;
        },
        {
          retry: false
        }
      );

    if (modules.isLoading) {
        return <div>Finding available modules</div>
    }

    if (modules.isError) {
        return <div>Error: {modules.error.message}</div>
    }

    // This function will extract [moduleName | if checked | weight] from the form
    const handleSubmit = (event) => {
        event.preventDefault();

        const formData = new FormData(event.target);
        const tuples = [];
        
        for (let [key, value] of formData.entries()) {
          const name = key.split('-')[0]; 
          
          if (!key.includes('-value')) {
            const checked = event.target[key].checked;
            const weight = parseFloat(event.target[name + '-value'].value);
            tuples.push({ name, checked, weight });
          }
        }
        console.log(tuples);
        return tuples;
      };
    
    return (
        <div> 
            <div className="heading">
                Available Criteria
            </div>
            <form id="submitForm" onSubmit={handleSubmit}>
          {modules.data.map((module) => (
            <ModuleFormField module={module}/>
          ))}
          </form>
        </div>
      );
}

export default SelectModules