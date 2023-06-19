import React from 'react'
import { Button } from 'antd'
import { ArrowLeftOutlined } from '@ant-design/icons'

const BackButton = (props) => {
    return (
        <Button type="primary"
            icon={<ArrowLeftOutlined style={{ fontSize: '28px' }} />}
            onClick={props.onClick}
            className="d-flex justify-content-center align-items-center px-4"
        >
        </Button>
    );
}

export default BackButton;