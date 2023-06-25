import React from 'react';
import icon from '../Utils/plus-icon.svg';
import { message, Upload, Modal } from 'antd';
import './text.css';
import DocumentClient from '../Api/DocumentClient';

const { Dragger } = Upload;

const draggerStyle = {
    width: '100%',
    height: '200px',
    border: '2px dashed #040038',
    padding: '22px',
};

const DragDropFile = ({saveFile}) => {

    const handleRequest = async ({ file, onSuccess, onError }) => {
        try {
            const formData = new FormData();
            formData.append('file', file);
            const response = await DocumentClient.IsValidFile(formData)

            if (response.ok) {
                message.success(`${file.name} file uploaded successfully.`);
                onSuccess(response.json());
                saveFile(file)
            } else {
                message.error(`${file.name} file upload failed: unsupported file extension.`);
                onError(new Error('file upload failed'));
                saveFile(null)
            }
        } catch (error) {
            message.error(`${file.name} file upload failed: unsupported file extension.`);
            onError(new Error(error));
        }
    };

    const props = {
        name: 'file',
        multiple: false,
        maxCount: 1,
        customRequest: handleRequest,
        onChange(info) {
            const { status } = info.file;
            if (status !== 'uploading') {
                //console.log(info.file, info.fileList);
            }
        },
        onDrop(e) {
            //console.log('Dropped files', e.dataTransfer.files);
        }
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