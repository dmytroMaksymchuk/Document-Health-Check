import { Collapse } from 'antd';
import parse from 'html-react-parser'
import './ShowFeedback.css'

// props.getFeedback: List of elements, e = {moduleName, score, feedback}
const ShowFeedback = (props) => {
     
    let feedbackModules = []
    let i = 0;

    for (var moduleFeedback of props.feedback) {
        feedbackModules.push(
            {
                key: ++i,
                label: (
                    <div className='d-flex flex-row justify-content-between align-items-center'>
                        <span className='h5'>{moduleFeedback.name}</span>
                        <div className="h5">{moduleFeedback.score}</div>
                    </div>
                    ),
                children: <div className="box-contents">{moduleFeedback.response ? parse(moduleFeedback.response) : <div>No feedback</div>}</div>
            })
    }
    
    return (
          <div className='accordContainer'>
            <Collapse items={feedbackModules} defaultActiveKey={['1']} accordion="true"></Collapse>
          </div>
      );
}

export default ShowFeedback