import React, { useState, useEffect } from 'react';
import { Button, Space } from 'antd';

const buttonStyle = {
    width: '200px',
    height: '50px',
    fontWeight: 'bold',
    color: '#F5F5F5',
    backgroundColor: '#E35F52',
    fontSize: '20px'
}

const PrimaryButton = (props) => {

    const [loadings, setLoadings] = useState([]);
    const enterLoading = (index) => {
        props.nextPage()

        setLoadings((prevLoadings) => {
            const newLoadings = [...prevLoadings];
            newLoadings[index] = true;
            return newLoadings;
        });

        setTimeout(() => {
            setLoadings((prevLoadings) => {
                const newLoadings = [...prevLoadings];
                newLoadings[index] = false;
                return newLoadings;
            });
        }, 6000);
    };

    return (
        <Space wrap>
            <Button type="primary" shape="round" size="large" loading={loadings[0]} onClick={() => enterLoading(0)} style={buttonStyle}>Continue</Button>
        </Space>
    );
};

export default PrimaryButton;