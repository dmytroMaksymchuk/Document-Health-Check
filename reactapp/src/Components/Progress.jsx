import React from 'react';
import { Steps } from 'antd';
import { useState } from 'react';
import StartPage from './StartPage';
import ConfigPage from './ConfigPage';
import ResultPage from './ResultPage';
import Button from './Button';

const Progress = () => {

    const [current, setCurrent] = useState(0);
    const [file, setFile] = useState(null)
    const [result, setResult] = useState(null)

    const steps = [
        {
            title: 'Upload document',
            content: <StartPage nextPage={() => next()} saveFile={(uploaded_file) => setFile(uploaded_file)} getFile={() => file} />,
        },
        {
            title: 'Select criteria to evaluate on',
            content: <ConfigPage nextPage={() => next()} prevPage={() => prev()} getFile={() => file}
                saveResult={(calculated_result) => setResult(calculated_result)} />,
        },
        {
            title: 'Receive score',
            content: <ResultPage nextPage={() => next()} prevPage={() => prev()} getResult={() => result} />,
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
        <div className="container-lg d-flex flex-column" style={{ flexGrow: 1 }}>
            <div className="row mt-5">
                <Steps current={current} items={items} className="col"/>
            </div>
            <div className="row d-flex flex-column" style={{ flexGrow: 1 }}>
                <div className="my-5">
                    {current > 0 && (
                        <Button isEnabled={true} onClick={prev}>Back</Button>
                    )}
                </div>
                <div className="">
                    {steps[current].content}
                </div>
            </div>
        </div>
    );
};

export default Progress;