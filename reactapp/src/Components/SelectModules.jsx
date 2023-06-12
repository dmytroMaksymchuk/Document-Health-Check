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
        <div>
            <h4>
                Available Criteria
            </h4>
            <form id="submitForm">
                {  
                    data.map(
                        (module) => (
                            <ModuleFormField module={module} />
                        )
                    ) 
                }
            </form>
        </div>
    );
}

export default SelectModules;