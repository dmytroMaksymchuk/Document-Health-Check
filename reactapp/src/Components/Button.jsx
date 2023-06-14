import React, { useState, useEffect} from 'react';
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
   
    return (
        <Space wrap>
            <Button type="primary" shape="round" size="large" loading={props.loading} disabled={!props.isEnabled}
                onClick={(event) => {
                    if (props.onClick != undefined)
                        props.onClick(event)
                }}
                style={buttonStyle}>
                {props.children}
            </Button>
        </Space>
    );
};

export default PrimaryButton;