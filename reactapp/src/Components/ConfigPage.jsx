import React, { useState, useEffect, useRef } from 'react';
import Button from './Button';
import SelectModules from './SelectModules';
import DocumentClient from '../Api/DocumentClient';
import { useMutation } from 'react-query';
import { message, Upload, Alert } from 'antd';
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
    const formRef = useRef();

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

    const getFormData = () => {
        return formRef.current.getForm()
    }

    const handleSubmit = (event) => {
        event.preventDefault();

        const form = getFormData()
        let requestObj = {}
        for (let key in form) {
            if (form[key].checked) {
                requestObj = { ...requestObj, [key]: form[key].value }
            }
        }

        console.log(requestObj)

        if (Object.keys(requestObj).length > 0) {
            //do request
            mutation.mutate({ weights: requestObj, file: props.getFile() })
        }
    }
    
    return (
        <section className="d-flex flex-wrap align-items-center">
            {contextHolder}
            <div className="col-8 d-flex flex-column align-items-start justify-content-center mt-4">
                <SelectModules getFile={props.getFile} ref={formRef} />
            </div>
            <div className="col-4 d-flex flex-column align-items-center justify-content-center">
                <Upload
                    listType="picture"
                    fileList={fileList}
                    disabled={true}
                    className="w-100 mb-5"
                >
                </Upload>
                <Button isEnabled={true} onClick={handleSubmit} loading={mutation.isLoading}>Check</Button>
            </div>
            
            <div className="d-flex justify-content-start mt-3" style={{flexGrow: 1}}>
                <Alert message="weights should add up to 100" type="warning" showIcon closable />
            </div>
        </section>
    );
};

export default ConfigPage;