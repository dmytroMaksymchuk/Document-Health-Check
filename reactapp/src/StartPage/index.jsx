import React from 'react';
import Button from '../Button/index';
import DragDropFile from '../DragDropFile/index';

const StartPage = (props) => {
    return (
        <section className="d-flex align-items-center">
            <div className="container-lg">
                <div className="row">
                    <div className="col d-flex justify-content-center mt-5">
                        <h2>
                            Upload your document
                            <span className="col d-flex justify-content-center mb-1">
                                <h5>
                                    to get a score
                                </h5>
                            </span>
                        </h2>
                    </div>                    
                </div>
                <div className="row my-5">
                    <div className="col d-flex justify-content-center align-items-center">  
                        <DragDropFile />
                    </div>
                </div>
                <div className="row">
                    <div className="col d-flex justify-content-center align-items-center">
                        <Button nextPage={props.nextPage} />
                    </div>
                </div>
            </div>            
        </section>
    );
};

export default StartPage;