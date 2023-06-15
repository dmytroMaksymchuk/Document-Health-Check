import React from 'react';
import ShowFeedback from './ShowFeedback';
import parse from 'html-react-parser'

const ResultPage = (props) => {

    const res = props.getResult();

    return (
        <div className='d-flex flex-column justify-content-between mt-5 pb-5'>
            <div className="row">
                <div className='col d-flex justify-content-center'>
                    <ShowFeedback feedback={res['subModules']} />
                </div>
            </div>
            <div className='row primary-bg text-light'>
                <div className="col-6">
                    <h1 className='moduleName'>Final score</h1>
                </div>
                <div className="col-6 d-flex justify-content-end align-items-center">
                    <h3>
                        {JSON.stringify(res.score)}
                    </h3>
                </div>
                
            </div>
        </div>
    );
};

export default ResultPage;