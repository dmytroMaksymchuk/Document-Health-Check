import React from 'react';
import { Steps } from 'antd';
import { useState } from 'react';
import StartPage from './StartPage';
import ConfigPage from './ConfigPage';

const Progress = () => {

    const [current, setCurrent] = useState(0);
    const [file, setFile] = useState(null)

    const steps = [
        {
            title: 'Upload document',
            content: <StartPage nextPage={() => next()} saveFile={(uploaded_file) => setFile(uploaded_file)} getFile={() => file} />,
        },
        {
            title: 'Select criteria to evaluate on',
            content: <ConfigPage nextPage={() => next()} prevPage={() => prev()} getFile={() => file} />,
        },
        {
            title: 'Receive score',
            content: 'Last-content',
        },
    ];

    const next = () => {
        setCurrent(current + 1);
    };

    const prev = () => {
        setCurrent(current - 1);
    };

    const items = steps.map((item) => ({
        key: item.title,
        title: item.title,
    }));

    return (
        <div className="container-lg justify-content-center">
            <div className="row mt-5">
                <Steps current={current} items={items} className="col"/>
            </div>
            <div className="row pageContent">
                <div className="col">{steps[current].content}</div>
            </div>
        </div>
    );
};

export default Progress;