import { Collapse } from 'antd';
import { useEffect, useState } from 'react';
import parse from 'html-react-parser'
import './ShowFeedback.css'

// props.getFeedback: List of elements, e = {moduleName, score, feedback}
const ShowFeedback = (props) => {

    const [feedbackItems, setFeedbackItems] = useState();

    useEffect(() => {
        let feedbackModules = []

        for (var moduleFeedback of props.getFeedback) {
            feedbackModules.push(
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
        setFeedbackItems(feedbackModules)
    },
    [])

    return (
        <div className='container'>
          <div className='accordContainer'>
            <Collapse items={feedbackItems} defaultActiveKey={['1']}></Collapse>
          </div>
        </div>
      );
}

export default ShowFeedback