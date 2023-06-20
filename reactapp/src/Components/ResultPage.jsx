import React from 'react';
import ShowFeedback from './ShowFeedback';
import parse from 'html-react-parser'

const ResultPage = (props) => {

    const res = props.getResult();

    return (
        <div className='d-flex flex-column justify-content-between'>
            <div className='row primary-bg text-light mb-5'>
                <div className="col-6">
                    <h1 className='moduleName'>Final score</h1>
                </div>
                <div className="col-6 d-flex justify-content-end align-items-center">
                    <h3>
                        {res.score.toFixed(2)} / 100
                    </h3>
                </div>
            </div>
            <div className="row">
                <div className='col d-flex justify-content-center'>
                    <ShowFeedback feedback={res['subModules']} />
                </div>
            </div>
        </div>
    );
};

export default ResultPage;