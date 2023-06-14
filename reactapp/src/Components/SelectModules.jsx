import React from 'react';
import './SelectModules.css'
import ModuleFormField from './ModuleFormField';
import DocumentClient from '../Api/DocumentClient';
import { useQuery } from 'react-query'

const SelectModules = () => {

    const { isLoading, isError, data, error } = useQuery('getAllModules', DocumentClient.GetAvailableModules)
    
    if (isLoading) {
        return <div>Finding available modules</div>
    }

    if (isError) {
        return <div>Error: {error.message}</div>
    }

    return (
        <div className="w-75 weight-form-background p-5">
            <div className="d-flex flex-column">
                <h3 id="textStyle" className="mb-5">
                    Available Criteria
                </h3>
            <form id="submitForm" className="align-self-end">
                <div className="">
                {  
                    data.map(
                        (module) => (
                            <ModuleFormField module={module} />
                        )
                    ) 
                    }
                </div>
            </form>
            </div>
            
        </div>
    );
}

export default SelectModules;