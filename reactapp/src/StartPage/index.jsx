import React from 'react';
import Button from '../Button/index';
import DragDropFile from '../DragDropFile/index';

const StartPage = () => {
    return (
        <section className="d-flex align-items-center h-100">
            <div className="container-lg">
                <div className="row">
                    <div className="col d-flex justify-content-center mb-5">
                        <h2>
                            Upload your document
                            <div className="col d-flex justify-content-center mb-5">
                                <h5>
                                    to get a score
                                </h5>
                            </div>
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
                        <Button/>
                    </div>
                </div>
            </div>            
        </section>
    );
};

export default StartPage;