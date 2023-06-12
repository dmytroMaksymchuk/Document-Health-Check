import React, { useState, useEffect, useRef } from 'react';
import Button from './Button';
import SelectModules from './SelectModules';
import DocumentClient from '../Api/DocumentClient';
import { useMutation } from 'react-query';

const ConfigPage = (props) => {
    const mutation = useMutation({ mutationFn: DocumentClient.PostFileAndWeights })

    const handleSubmit = (event) => {
        event.preventDefault();
        const targetForm = document.getElementById("submitForm");

        let body = new FormData(targetForm)

        let formTuples = {}
        for (let [key, value] of body.entries()) {
            const name = key.split('-')[0];

            if (!key.includes('-value')) {
                const weight = parseFloat(targetForm[name + '-value'].value);
                formTuples[name] = weight
            }
        }
        if (Object.keys(formTuples).length > 0) {
            //do request
            mutation.mutate({ weights: formTuples, file: props.getFile() })
        }
    }

    if (mutation.isSuccess) {
        props.nextPage();
        return 
    }

    if (mutation.isError) {
        console.log(mutation.error.message)
    }


    return (
        <div className="">
            <SelectModules />
            <Button isEnabled={true} onClick={handleSubmit} loading={mutation.isLoading}></Button>
        </div>
    );
};

export default ConfigPage;