import React from 'react';
import Button from './Button';
import DragDropFile from './DragDropFile';

const StartPage = (props) => {
    return (
        <section className="d-flex align-items-center">
            <div className="w-100">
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
                    <div className="col d-flex justify-content-center align-items-center" style={{width: "100%"}}>
                        <DragDropFile saveFile={props.saveFile} />
                    </div>
                </div>
                <div className="row">
                    <div className="col d-flex justify-content-center align-items-center">
                        <Button onClick={(e) => props.nextPage()} isEnabled={props.getFile() != null}>Continue</Button>
                    </div>
                </div>
            </div>            
        </section>
    );
};

export default StartPage;