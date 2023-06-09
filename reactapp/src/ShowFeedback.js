import { Collapse } from 'antd';
import { Panel } from 'rc-dialog';
import { useEffect, useState } from 'react';
import parse from 'html-react-parser'
import './ShowFeedback.css'

// Props.feedback should be a List of elemnts e such that e = {moduleName, score, feedback}
// Props.finalScore should be a number
const ShowFeedback = (props) => {

    const [feedback, setFeedback] = useState([])
    const  [finalScore, setFinalScore] = useState([])
    
    // Update when props changes
    useEffect(() => {
        let feedbackItems = []

        for (var moduleFeedback of props.feedback) {
            feedbackItems.push(
                {
                    label: (
                        <div className='header'>
                          <span className='moduleName'>{moduleFeedback.moduleName}</span>
                          <div className="score">{moduleFeedback.score}</div>
                        </div>
                      ),
                    children: <div className="box-contents">{parse(moduleFeedback.feedback)}</div>
                })
        }
        setFeedback(feedbackItems)
        setFinalScore(props.finalScore)
    },
    [props])


    return (
        <div className='container'>
          <div className='accordContainer'>
            <Collapse items={feedback} defaultActiveKey={['1']}></Collapse>
            <div className='final-score'>
                <span className='moduleName'>Final score</span>
                <div className="f-score-pos">{finalScore}</div>
            </div>
          </div>
        </div>
      );
}

export default ShowFeedback