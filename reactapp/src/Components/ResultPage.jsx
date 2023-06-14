import React from 'react';
import ShowFeedback from './ShowFeedback';
import parse from 'html-react-parser'

const ResultPage = (props) => {

    const res = props.getResult();

    const GetFeedbackPerModule = () => {
        let subModules = res['subModules'];
        let feedback = [];

        for (const a of subModules) {
            if (a['response'] !== null)
                feedback.append(parse(a['response']));
        }

        return feedback;
    };

    return (
        <div>
            <ShowFeedback getFeedback={() => GetFeedbackPerModule} />
            <div className='final-score'>
                <h1 className='moduleName'>Final score</h1>
                <h3>
                    {JSON.stringify(res.score)}
                </h3>
            </div>
        </div>
    );
};

export default ResultPage;