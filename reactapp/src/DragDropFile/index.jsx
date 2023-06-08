import React from 'react';
import icon from './plus-icon.png';
import { message, Upload } from 'antd';
import { textStyle } from '../Utils/text.js';

const { Dragger } = Upload;

const props = {
    name: 'file',
    multiple: false,
    accept: ".doc,.docx,.xml,application/msword,application/vnd.openxmlformats-officedocument.wordprocessingml.document",
    maxCount: 1,
    action: 'https://www.mocky.io/v2/5cc8019d300000980a055e76', //url to where the file is going to be stored; api which detects what type of doc it is
    onChange(info) {
        const { status } = info.file;
        if (status !== 'uploading') {
            console.log(info.file, info.fileList);
        }
        if (status === 'done') {
            message.success(`${info.file.name} file uploaded successfully.`);
        } else if (status === 'error') {
            message.error(`${info.file.name} file upload failed.`);
        }
    },
    onDrop(e) {
        console.log('Dropped files', e.dataTransfer.files);
    },
};

const draggerStyle = {
    width: '600px',
    height: '300px',
    border: '2px dashed #040038',
    padding: '22px',
};


const DragDropFile = () => (
    <Dragger {...props} style={draggerStyle}>
        <p className="plus-icon">
            <img src={icon} />
        </p>
        <p style={textStyle} className="ant-upload-text"> drag & drop or click to upload your file here </p>
    </Dragger>
);

export default DragDropFile;