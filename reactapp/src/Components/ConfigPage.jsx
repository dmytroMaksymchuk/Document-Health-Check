import React, { useState, useEffect, useRef } from 'react';
import Button from './Button';
import SelectModules from './SelectModules';
import DocumentClient from '../Api/DocumentClient';
import { useMutation } from 'react-query';
import { message, Upload } from 'antd';
import './text.css'

const getBase64 = (file) =>
    new Promise((resolve, reject) => {
        const reader = new FileReader();
        reader.readAsDataURL(file);
        reader.onload = () => resolve(reader.result);
        reader.onerror = (error) => reject(error);
    });

const ConfigPage = (props) => {

    const mutation = useMutation({ mutationFn: DocumentClient.PostFileAndWeights })
    const [messageApi, contextHolder] = message.useMessage();
    const [fileList, setFileList] = useState([]);

    useEffect(() => {
        const fetchThumbnail = async () => {
            const preview = await getBase64(props.getFile())
            setFileList([{
                uid: '-1',
                name: props.getFile().name,
                status: 'done',
                url: preview,
            }])
        }
        fetchThumbnail().catch(err => console.log(err))
    }, [])

    const bad_request = (err) => {
        messageApi.open({
            type: 'error',
            content: err.message,
        });
    };

    useEffect(() => {
        if (mutation.status === 'success') {
            props.saveResult(mutation.data)
            props.nextPage()
        }
        if (mutation.status === 'error') {
            bad_request(mutation.error)
        }
    }, [mutation.status])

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
    
    return (
        <div className="row pt-5 justify-content-between">
            {contextHolder}
            <div className="col-4 d-flex flex-column align-items-center justify-content-center">
                <div className="d-flex flex-column align-items-center">
                    <Upload
                        listType="picture-card"
                        fileList={fileList}
                        disabled={true}
                        className="custom-upload"
                    >
                    </Upload>
                </div>
                <Button isEnabled={true} onClick={handleSubmit} loading={mutation.isLoading}>Check</Button>
            </div>
            <div className="col-8 d-flex flex-column align-items-center justify-content-start mt-4">
                 <SelectModules />
                <p id="textStyle">
                    weights should add up to 100
                </p>
            </div>
        </div>
    );
};

export default ConfigPage;