import React from 'react';
import icon from '../Utils/plus-icon.svg';
import { message, Upload } from 'antd';
import './text.css';
import DocumentClient from '../Api/DocumentClient';

const { Dragger } = Upload;

const draggerStyle = {
    width: '600px',
    height: '200px',
    border: '2px dashed #040038',
    padding: '22px',
};

const DragDropFile = () => {

    const handleRequest = async ({ file, onSuccess, onError }) => {
        try {
            const formData = new FormData();
            formData.append('file', file);

            const response = await DocumentClient().getDocType(formData);

            if (response.status === 200) {
                message.success(`${file.name} file uploaded successfully.`);
                onSuccess(response.data);
            } else {
                message.error(`${file.name} file upload failed.`);
                onError(new Error('file upload failed'));
            }
        } catch (error) {
            message.error(`${file.name} file upload failed.`);
            onError(new Error(error));
        }
    };

    const props = {
        name: 'file',
        multiple: false,
        accept: ".doc,.docx,.xml,application/msword,application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        maxCount: 1,
        customRequest: handleRequest,
        onChange(info) {
            const { status } = info.file;
            if (status !== 'uploading') {
                console.log(info.file, info.fileList);
            }
        },
        onDrop(e) {
            console.log('Dropped files', e.dataTransfer.files);
        },
    };

    return (
        <Dragger {...props} style={draggerStyle}>
            <p className="plus-icon">
                <img src={icon} />
            </p>
            <p id="textStyle" className="ant-upload-text"> drag & drop or click to upload your file here </p>
            <p className="ant-upload-hint">
                Supported file types: .docx
            </p>
        </Dragger>
    );
}

export default DragDropFile;