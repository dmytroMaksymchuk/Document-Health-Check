import React from 'react';
import { Button, message, Steps, theme } from 'antd';
import { useState } from 'react';
import StartPage from '../StartPage/index';

const Progress = () => {

    const { token } = theme.useToken();
    const [current, setCurrent] = useState(0);

    const steps = [
        {
            title: 'Upload document',
            content: <StartPage nextPage={() => next()} />,
        },
        {
            title: 'Select criteria to evaluate on',
            content: 'Second-content',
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
                <Steps current={current} items={items} className="col" />
            </div>
            <div className="row pageContent">
                <div className="col">{steps[current].content}</div>
            </div>
        </div>
    );
};

export default Progress;