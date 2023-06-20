import React from 'react';
import './SelectModules.css'
import ModuleFormField from './ModuleFormField';
import DocumentClient from '../Api/DocumentClient';
import { useQuery } from 'react-query'
import { useState, useEffect } from 'react';
import { useImperativeHandle, forwardRef } from 'react';

const SelectModules = forwardRef((props, _ref) => {

    const { isLoading, isError, isSuccess, data, error } = useQuery('getAllModules', () => DocumentClient.GetAvailableModules(props.getFile()));
    const [form, setForm] = useState({})
    const [nrOfChecked, setNrOfChecked] = useState(0)

    useEffect(() => {

        let checkedCount = 0;
        for (var key in form)
            if (form[key].checked)
                checkedCount++;
        setNrOfChecked(checkedCount); 

    }, [form])

    useImperativeHandle(_ref, () => ({
        getForm: () => {
            return form;
        },
    }));

    useEffect(() => {
        if (isSuccess)
            setForm(data.reduce((a, v) => ({ ...a, [v]: { value: 0, checked: false } }), {}))
    }, [data])

    if (isLoading) {
        return <div>Finding available modules</div>
    }

    if (isError) {
        return <div>Error: {error.message}</div>
    }

    const toggle = (name) => {

        const newForm = ({
            ...form,
            [name]: {
                value: form[name].checked ? 100 / (nrOfChecked + 1) : 0,
                checked: !form[name].checked
            }
        })

        setForm(newForm);

        for (var key in newForm) {
            var newValue;
            if (newForm[key].checked && newForm[name].checked) 
               newValue = newForm[key].checked ? 100 / (nrOfChecked + 1) : 0
            else 
                newValue = newForm[key].checked ? 100 / (nrOfChecked - 1) : 0
            newForm[key].value = newValue;
        }

        setForm(newForm);

    }

    const updateWeight = (name, val) => {
        if (form[name].checked == false)
            return;
       
        setForm({
            ...form,
            [name]: {
                value: val,
                checked: form[name].checked
            }
        })
    }

    const generateFields = () => {
        const fields = []
        for (var key in form) {
            if (form.hasOwnProperty(key)) {
                fields.push(
                    <ModuleFormField onWeightChange={(name, value) => updateWeight(name, value)} onCheck={(name) => toggle(name)} module={{ name: key, value: form[key].value, checked: form[key].checked }} />
                )
            }
        }

        return fields
    }

    return (
        <div className="w-75 weight-form-background p-5">
            <div className="d-flex flex-column mb-5">
                <h3 id="textStyle" className="mb-5">
                    Available Criteria
                </h3>
                <div id="submitForm" className="align-self-end">
                    <div className="">
                        {generateFields()}
                    </div>
                </div>
            </div>
        </div>
    );
});

export default SelectModules;